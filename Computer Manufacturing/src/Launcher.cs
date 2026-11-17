// Computer Manufacturing - bottom-bar button that starts a computer or server design for any
// Computer operating system on the market.
// The vanilla "develop add-on" button is only shown on products the player owns, so this is how
// a player makes hardware for an operating system owned by an AI company or another player.
// It opens the vanilla add-on design window; nothing is patched.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ComputerManufacturing
{
    public static class Launcher
    {
        private static MainBottomButton _button;
        private static bool _failed;

        public static void EnsureButton()
        {
            if (_button != null || _failed || HUD.Instance == null) return;
            try
            {
                _button = HUD.Instance.AddBottomButton("Computers", "Computer Manufacturing",
                    "Design a computer or a server for a Computer operating system, your own or another company's.", null);
                Button b = _button.GetComponent<Button>() ?? _button.GetComponentInChildren<Button>();
                if (b != null) b.onClick.AddListener(PickOs);
            }
            catch (Exception e)
            {
                _failed = true;   // do not retry every frame
                Debug.LogError(Info.Tag + "Could not add the bottom-bar button: " + e);
            }
        }

        /// <summary>Drops the reference when the game scene goes away (the object is destroyed with it).</summary>
        public static void Forget()
        {
            _button = null;
            _failed = false;
        }

        private static void PickOs()
        {
            try
            {
                List<SoftwareProduct> list = ComputerSystems();
                if (list == null)
                {
                    WindowManager.SpawnDialog("The market is busy. Try again in a moment.", false, DialogWindow.DialogType.Information);
                    return;
                }
                if (list.Count == 0)
                {
                    WindowManager.SpawnDialog("There is no released Computer operating system on the market yet.", false, DialogWindow.DialogType.Information);
                    return;
                }
                var labels = new List<string>();
                foreach (SoftwareProduct p in list)
                {
                    string owner = p.DevCompany != null ? p.DevCompany.Name : "?";
                    labels.Add(p.Name + "  (" + owner + ", " + p.Userbase.ToString("N0") + " users)");
                }
                WindowManager.Instance.MultiWindow.Show("Operating system to build hardware for", labels, (int i) =>
                {
                    if (i < 0 || i >= list.Count) return;
                    PickAddOn(list[i]);
                }, false);
            }
            catch (Exception e)
            {
                Debug.LogError(Info.Tag + "Could not list operating systems: " + e);
            }
        }

        private static void PickAddOn(SoftwareProduct os)
        {
            try
            {
                var addons = new List<SoftwareAddOn>();
                var labels = new List<string>();
                foreach (AddOnDef d in Catalog.All)
                {
                    SoftwareAddOn a;
                    if (os.Type != null && os.Type.AddOns != null && os.Type.AddOns.TryGetValue(d.Name, out a) && a != null)
                    {
                        addons.Add(a);
                        labels.Add(d.Name);
                    }
                }
                if (addons.Count == 0)
                {
                    WindowManager.SpawnDialog("The computer and server add-ons are not available in this game.", false, DialogWindow.DialogType.Warning);
                    return;
                }
                WindowManager.Instance.MultiWindow.Show("Hardware for " + os.Name, labels, (int i) =>
                {
                    if (i < 0 || i >= addons.Count) return;
                    try { HUD.Instance.addonDesignWindow.Show(addons[i], os); }
                    catch (Exception e) { Debug.LogError(Info.Tag + "Could not open the design window: " + e); }
                }, false);
            }
            catch (Exception e)
            {
                Debug.LogError(Info.Tag + "Could not list the add-ons: " + e);
            }
        }

        // Released Computer operating systems, own ones first, then by users.
        // The market runs on another thread, so the list is copied and null is returned if it changed meanwhile.
        private static List<SoftwareProduct> ComputerSystems()
        {
            MarketSimulation sim = MarketSimulation.Active;
            if (sim == null) return new List<SoftwareProduct>();
            var result = new List<SoftwareProduct>();
            for (int attempt = 0; attempt < 3; attempt++)
            {
                result.Clear();
                try
                {
                    foreach (SoftwareProduct p in sim.GetAllProducts(false))
                    {
                        if (p == null || p.Type == null || p.Category == null) continue;
                        if (p.Type.Name != Catalog.OsType || p.Category.Name != Catalog.OsCategory) continue;
                        if (p.Archived || p.IsMock) continue;
                        result.Add(p);
                    }
                    result.Sort(Compare);
                    return result;
                }
                catch (InvalidOperationException)
                {
                    // Collection was modified by the market thread: try again.
                }
            }
            return null;
        }

        private static int Compare(SoftwareProduct a, SoftwareProduct b)
        {
            bool mineA = a.DevCompany != null && a.DevCompany.IsLocalPlayer;
            bool mineB = b.DevCompany != null && b.DevCompany.IsLocalPlayer;
            if (mineA != mineB) return mineA ? -1 : 1;
            return b.Userbase.CompareTo(a.Userbase);
        }
    }
}
