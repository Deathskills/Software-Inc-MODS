// Computer Manufacturing - Software Inc. code mod (prototype, build step 1).
// Adds four hardware add-ons to Computer operating systems: Computer, Tower server, Server rack
// and Big server rack. They are designed with the vanilla add-on window and built on the vanilla
// assembly lines. Only players can make them.
//
// This step does not yet contain: the own-use window, fixed selling prices, the 80% sales rule,
// OS licences, AI server orders or the multiplayer hardware market.
// Design: docs/reference/computer-manufacturing-design.md
//
// Requires 0HarmonyLoader (Harmony 2.3.3). Without it the mod stays off.
using System;
using System.Collections.Generic;
using System.Text;
using Tyd;
using UnityEngine;
using UnityEngine.UI;

namespace ComputerManufacturing
{
    public static class Info
    {
        public const string Version = "0.1.1";
        public const string Tag = "[Computer Manufacturing] ";
    }

    public class CmMeta : ModMeta
    {
        public override string Name => "Computer Manufacturing";

        public override void ConstructOptionsScreen(RectTransform parent, bool inGame)
        {
            Text label = WindowManager.SpawnLabel();
            label.text = CmBehaviour.Patched
                ? "Computer Manufacturing " + Info.Version + " (prototype) is active.\n" +
                  "Open a Computer operating system and use the add-on button to design a Computer, Tower server, Server rack or Big server rack.\n" +
                  "Saves made with this mod are not expected to load without it."
                : "0HarmonyLoader was not found, so Computer Manufacturing is off. Install 0HarmonyLoader and restart the game.";
            WindowManager.AddElementToElement(label.gameObject, parent.gameObject, new Rect(0f, 0f, 460f, 96f), new Rect(0f, 0f, 1f, 0f));
        }
    }

    public class CmBehaviour : ModBehaviour
    {
        public static bool Patched;

        private bool _active;
        private GameSettings _seenGame;
        private int _tries;

        public override void OnActivate()
        {
            _active = true;
            _seenGame = null;
            if (!Patched && HarmonyBridge.HarmonyAvailable())
            {
                try
                {
                    HarmonyBridge.Patch();
                    Patched = true;
                }
                catch (Exception e)
                {
                    Debug.LogError(Info.Tag + "Harmony patch failed, the mod stays off: " + e);
                }
            }
            if (!Patched) Debug.LogWarning(Info.Tag + "0HarmonyLoader not found. The mod stays off.");
            Hooks.Enabled = Patched;
        }

        public override void OnDeactivate()
        {
            _active = false;
            Hooks.Enabled = false;
            if (Patched)
            {
                try { HarmonyBridge.Unpatch(); } catch (Exception e) { Debug.LogError(Info.Tag + "Unpatch failed: " + e); }
                Patched = false;
            }
        }

        private void Update()
        {
            if (!_active || !Patched) return;
            GameSettings gs = GameSettings.Instance;
            if (gs == null) { _seenGame = null; Launcher.Forget(); return; }
            Launcher.EnsureButton();
            if (_seenGame == gs) return;
            MarketSimulation sim = MarketSimulation.Active;
            if (sim == null || sim.SoftwareTypes == null || TimeOfDay.Instance == null) return;
            // New game or loaded save: set up once. Retry a few frames if the game is still loading.
            try
            {
                bool added = Setup.AddAddOns(sim);
                _seenGame = gs;
                _tries = 0;
                Setup.LogVanillaFurniture();
                WindowManager.SpawnDialog(
                    "Computer Manufacturing " + Info.Version + " (prototype) is active in this game.\n" +
                    "A save made from here on is not expected to load without the mod. Keep a separate save if you want to go back.",
                    false, DialogWindow.DialogType.Warning);
                Debug.Log(Info.Tag + (added ? "Add-ons were added to this game." : "Add-ons were already in this game."));
            }
            catch (Exception e)
            {
                _tries++;
                if (_tries >= 300)
                {
                    _seenGame = gs;
                    _tries = 0;
                    Debug.LogError(Info.Tag + "Could not set up this game, the add-ons are not available: " + e);
                }
            }
        }
    }

    public static class Setup
    {
        /// <summary>Adds the four add-ons to the Operating System type of this game. Returns false when they were already there (loaded save).</summary>
        public static bool AddAddOns(MarketSimulation sim)
        {
            SoftwareType os;
            if (!sim.SoftwareTypes.TryGetValue(Catalog.OsType, out os) || os == null)
                throw new Exception("No software type named " + Catalog.OsType);
            if (os.Categories == null || !os.Categories.ContainsKey(Catalog.OsCategory))
                throw new Exception("Operating System has no category named " + Catalog.OsCategory);

            string spec = PickSpec(os);
            var skipped = new List<string>();
            var fresh = new List<SoftwareAddOn>();
            foreach (AddOnDef def in Catalog.All)
            {
                if (os.AddOns != null && os.AddOns.ContainsKey(def.Name)) continue;
                string text = Catalog.ToTyd(def, os, spec, PickDesign(def), skipped);
                TydTable table = TydFromText.ParseOne(text) as TydTable;
                if (table == null) throw new Exception("Could not parse the definition of " + def.Name);
                var addon = new SoftwareAddOn(os, table, "", Catalog.OsType);
                // The game only treats an add-on as hardware when its OS category is hardware.
                // Computer is not, so this is set here, and the manufacturing data is loaded if the game skipped it.
                SetField(addon, "Hardware", true);
                if (addon.Manufacturing == null)
                {
                    TydTable man = table.GetChild("Manufacturing", false) as TydTable;
                    if (man == null) throw new Exception("No manufacturing data for " + def.Name);
                    SetField(addon, "Manufacturing", new Manufacturing(man, os, addon, ""));
                }
                fresh.Add(addon);
            }
            if (fresh.Count == 0) return false;

            // Swap in a new dictionary in one step: the market simulation runs on another thread
            // and may be reading the old one.
            var next = os.AddOns != null
                ? new Dictionary<string, SoftwareAddOn>(os.AddOns)
                : new Dictionary<string, SoftwareAddOn>();
            foreach (SoftwareAddOn a in fresh) next[a.Name] = a;
            SetField(os, "AddOns", next);
            // Gives the new add-ons and their features their IDs. Existing ones keep theirs: they come first.
            os.UpdateID(os.ID);
            // Have the game rebuild its manufacturing icon atlas with the new components.
            sim.DestroyAtlas();
            sim.ManufacturingIconsInitialized = false;

            foreach (string s in skipped) Debug.Log(Info.Tag + "Left out: " + s);
            var sb = new StringBuilder();
            foreach (SoftwareAddOn a in fresh)
                sb.Append(a.Name).Append(" (id ").Append(a.ID).Append(", ")
                  .Append(a.Manufacturing.Components.Length).Append(" components); ");
            Debug.Log(Info.Tag + "Added: " + sb);
            return true;
        }

        // These game fields are read-only in code. Harmony sets them, so this DLL never references System.Reflection.
        private static void SetField(object target, string field, object value)
        {
            HarmonyLib.Traverse t = HarmonyLib.Traverse.Create(target).Field(field);
            if (!t.FieldExists()) throw new Exception("The game no longer has the field " + field);
            t.SetValue(value);
        }

        // The add-on features need a specialization that exists in this game's Operating System type.
        private static string PickSpec(SoftwareType os)
        {
            if (os.Features != null)
            {
                foreach (string want in new[] { "Hardware", "System" })
                    foreach (FeatureBase f in os.Features.Values)
                        if (f != null && f.Spec == want) return want;
                foreach (FeatureBase f in os.Features.Values)
                    if (f != null && !string.IsNullOrEmpty(f.Spec)) return f.Spec;
            }
            return "System";
        }

        // Case design shown for the product. No new art: uses a design the game (or MegaMod Data) already has.
        private static string PickDesign(AddOnDef def)
        {
            try
            {
                var designs = ObjectDatabase.Instance.HardwareDesigns;
                if (designs == null || designs.Count == 0) return null;
                string[] wanted = def.Name == Catalog.Computer
                    ? new[] { "Tower", "OldConsole", "Console" }
                    : new[] { "Rack Cabinet", "Tower", "OldConsole", "Console" };
                foreach (string w in wanted)
                    foreach (HardwareDesign d in designs.Values)
                        if (d != null && (d.Name == w || d.ID == w)) return d.ID;
                foreach (HardwareDesign d in designs.Values)
                    if (d != null && !string.IsNullOrEmpty(d.ID)) return d.ID;
            }
            catch (Exception e)
            {
                Debug.LogWarning(Info.Tag + "Could not pick a case design: " + e.Message);
            }
            return null;
        }

        /// <summary>Writes the vanilla store data of every computer and server to the log. Needed to finish the design.</summary>
        public static void LogVanillaFurniture()
        {
            try
            {
                var sb = new StringBuilder();
                sb.Append(Info.Tag).Append("Vanilla computers and servers (name | type | base cost | store price now | unlock year | upgrades to | power modifier):\n");
                foreach (Furniture f in ObjectDatabase.Instance.GetAllFurnitureComponents())
                {
                    if (f == null || f.Type == null) continue;
                    if (f.Type != "Computer" && f.Type != "Server") continue;
                    sb.Append("  ").Append(f.name).Append(" | ").Append(f.Type)
                      .Append(" | ").Append(f.Cost.ToString("0"))
                      .Append(" | ").Append(f.GetCost().ToString("0"))
                      .Append(" | ").Append(f.UnlockYear)
                      .Append(" | ").Append(string.IsNullOrEmpty(f.UpgradeTo) ? "-" : f.UpgradeTo)
                      .Append(" | ").Append(f.ComputerPowerModifier.ToString("0.###"))
                      .Append('\n');
                }
                Debug.Log(sb.ToString());
            }
            catch (Exception e)
            {
                Debug.LogWarning(Info.Tag + "Could not list the vanilla furniture: " + e);
            }
        }
    }
}
