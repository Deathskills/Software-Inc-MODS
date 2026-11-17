// Computer Manufacturing - Harmony patches. Postfix/prefix only, attribute-declared so this DLL never
// references System.Reflection (blocked by the game's mod security check).
//
// Patched methods (none is patched by ISP Business or Server Hosting Business):
//  - SimulatedCompany.CreateAddonPrototype (private): prefix stops AI companies from developing
//    this mod's add-ons. Only players can make them.
//  - SoftwareType.GetAddon(uint): postfix finds this mod's add-ons when the game's private
//    lookup cache was built before they were added.
using System;
using UnityEngine;

namespace ComputerManufacturing
{
    public static class Hooks
    {
        public static bool Enabled;
    }

    [HarmonyLib.HarmonyPatch(typeof(SimulatedCompany), "CreateAddonPrototype")]
    public static class NoAiAddOnPatch
    {
        [HarmonyLib.HarmonyPriority(HarmonyLib.Priority.Low)]
        public static bool Prefix(SoftwareAddOn type, ref SimulatedCompany.AddonPrototype __result)
        {
            if (!Hooks.Enabled) return true;
            try
            {
                if (Catalog.IsOurs(type))
                {
                    __result = null;
                    return false;
                }
            }
            catch (Exception e)
            {
                Debug.LogError(Info.Tag + "AI add-on check: " + e.Message);
            }
            return true;
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(SoftwareType), "GetAddon", new Type[] { typeof(uint) })]
    public static class AddOnLookupPatch
    {
        [HarmonyLib.HarmonyPriority(HarmonyLib.Priority.Low)]
        public static void Postfix(SoftwareType __instance, uint id, ref SoftwareAddOn __result)
        {
            if (__result != null || __instance == null || __instance.AddOns == null) return;
            try
            {
                foreach (SoftwareAddOn a in __instance.AddOns.Values)
                {
                    if (a != null && a.ID == id) { __result = a; return; }
                }
            }
            catch (Exception)
            {
                // The dictionary was swapped while reading. The next call finds it.
            }
        }
    }

    /// <summary>Only this class calls Harmony directly. Calls into it are wrapped in try/catch.</summary>
    public static class HarmonyBridge
    {
        public const string Id = "deathskills.softwareinc.computermanufacturing";
        private static object _harmony;

        public static bool HarmonyAvailable()
        {
            try { return Type.GetType("HarmonyLib.Harmony, 0Harmony", false) != null; }
            catch (Exception) { return false; }
        }

        public static void Patch()
        {
            if (_harmony != null) return;
            PatchCore();
        }

        public static void Unpatch()
        {
            if (_harmony == null) return;
            UnpatchCore();
        }

        private static void PatchCore()
        {
            var h = new HarmonyLib.Harmony(Id);
            h.PatchAll();
            _harmony = h;
        }

        private static void UnpatchCore()
        {
            ((HarmonyLib.Harmony)_harmony).UnpatchAll(Id);
            _harmony = null;
        }
    }
}
