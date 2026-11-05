using LemonUI;
using LemonUI.Menus;
using LSPD_First_Response.Mod.API;
using Rage;
using System;
using System.Windows.Forms;

namespace JMCalloutsRemastered.Utilities
{
    /// <summary>
    /// Manages the JM Callouts Remastered police tools menu.
    /// Open with F11 while on duty.
    /// </summary>
    internal static class PoliceToolsMenu
    {
        private static Keys OpenKey
        {
            get { return Settings.PoliceToolBoxMenuKey; }
        }

        private static ObjectPool _pool;
        private static NativeMenu _mainMenu;

        /// <summary>
        /// Builds the police tools menu and starts its processing fiber.
        /// </summary>
        internal static void Initialize()
        {
            try
            {
                _pool = new ObjectPool();
                _mainMenu = new NativeMenu("JM Callouts Remastered", "Police Tools");

                NativeItem getAmmoItem = new NativeItem(
                    "Get Ammo",
                    "Refill ammunition for all weapons in your inventory.");
                getAmmoItem.Activated += OnGetAmmo;
                _mainMenu.Add(getAmmoItem);

                NativeItem getArmorItem = new NativeItem(
                    "Get Armor",
                    "Restore your body armor to full.");
                getArmorItem.Activated += OnGetArmor;
                _mainMenu.Add(getArmorItem);

                NativeItem getLoadoutItem = new NativeItem(
                    "Get Loadout",
                    "Equip the standard officer loadout.");
                getLoadoutItem.Activated += OnGetLoadout;
                _mainMenu.Add(getLoadoutItem);

                NativeItem requestBackupItem = new NativeItem(
                    "Request Backup",
                    "Request a backup unit to respond to your location.");
                requestBackupItem.Activated += OnRequestBackup;
                _mainMenu.Add(requestBackupItem);

                _pool.Add(_mainMenu);

                GameFiber.StartNew(
                    ProcessMenuLoop,
                    "JMCallouts_PoliceToolsMenuFiber");

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial(
                        "[JM Callouts Remastered]: PoliceToolsMenu initialized. Press "
                        + OpenKey
                        + " to open.");

                    LoggingManager.Log(
                        "PoliceToolsMenu initialized. Open key: " + OpenKey);
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial(
                    "[JM Callouts Remastered ERROR]: PoliceToolsMenu.Initialize failed: "
                    + ex.Message);

                LoggingManager.Log(
                    "PoliceToolsMenu.Initialize failed: " + ex.Message,
                    LoggingManager.LogLevel.Error);
            }
        }

        private static void OnGetAmmo(object sender, EventArgs e)
        {
            try
            {
                Ped player = Game.LocalPlayer.Character;

                if (!player.Exists())
                    return;

                foreach (Rage.WeaponDescriptor weapon in player.Inventory.Weapons)
                    player.Inventory.GiveNewWeapon(weapon.Asset, 9999, false);

                ShowNotification(
                    "Ammo ~g~refilled~w~ for all weapons.",
                    "Ammo Restored");

                if (Settings.EnableDebugLogging)
                    LoggingManager.Log("PoliceToolsMenu: Player ammo refilled.");
            }
            catch (Exception ex)
            {
                LogError("OnGetAmmo", ex);
            }
        }

        private static void OnGetArmor(object sender, EventArgs e)
        {
            try
            {
                Ped player = Game.LocalPlayer.Character;

                if (!player.Exists())
                    return;

                player.Armor = 100;

                ShowNotification(
                    "Body armor ~g~restored~w~ to full.",
                    "Armor Restored");

                if (Settings.EnableDebugLogging)
                    LoggingManager.Log("PoliceToolsMenu: Player armor restored.");
            }
            catch (Exception ex)
            {
                LogError("OnGetArmor", ex);
            }
        }

        private static void OnGetLoadout(object sender, EventArgs e)
        {
            try
            {
                Ped player = Game.LocalPlayer.Character;

                if (!player.Exists())
                    return;

                player.Inventory.GiveNewWeapon(
                    "WEAPON_PISTOL_MK2",
                    250,
                    false);

                player.Inventory.GiveNewWeapon(
                    "WEAPON_STUNGUN",
                    100,
                    false);

                player.Inventory.GiveNewWeapon(
                    "WEAPON_NIGHTSTICK",
                    1,
                    false);

                player.Inventory.GiveNewWeapon(
                    "WEAPON_FLASHLIGHT",
                    1,
                    false);

                player.Inventory.GiveNewWeapon(
                    "WEAPON_PUMPSHOTGUN_MK2",
                    60,
                    false);

                player.Inventory.GiveNewWeapon(
                    "WEAPON_CARBINERIFLE",
                    300,
                    false);

                player.Inventory.GiveNewWeapon(
                    "WEAPON_TACTICALRIFLE",
                    300,
                    false);

                player.Armor = 100;

                ShowNotification(
                    "Officer loadout ~g~equipped~w~.",
                    "Loadout Equipped");

                if (Settings.EnableDebugLogging)
                    LoggingManager.Log(
                        "PoliceToolsMenu: Officer loadout given to player.");
            }
            catch (Exception ex)
            {
                LogError("OnGetLoadout", ex);
            }
        }

        private static void OnRequestBackup(object sender, EventArgs e)
        {
            try
            {
                JMCommonLib.RequestCode2Backup();

                ShowNotification(
                    "~b~You~w~: Dispatch, requesting backup to my location.",
                    "Backup Requested");

                if (Settings.EnableDebugLogging)
                    LoggingManager.Log(
                        "PoliceToolsMenu: Backup requested via menu.");
            }
            catch (Exception ex)
            {
                LogError("OnRequestBackup", ex);
            }
        }

        private static void ShowNotification(
            string message,
            string subtitle)
        {
            Game.DisplayNotification(
                "web_jonjongames",
                "web_jonjongames",
                "~w~JM Callouts Remastered",
                "~b~" + subtitle,
                "~w~" + message);
        }

        private static void LogError(string operation, Exception ex)
        {
            Game.LogTrivial(
                "[JM Callouts Remastered ERROR]: "
                + operation
                + ": "
                + ex.Message);

            LoggingManager.Log(
                operation + ": " + ex.Message,
                LoggingManager.LogLevel.Error);
        }

        private static bool IsPlayerOnDuty()
        {
            return Game.LocalPlayer != null && Game.LocalPlayer.Character != null && Game.LocalPlayer.Character.Exists() && Functions.GetCurrentAgencyScriptName() != null;
        }

        private static void ProcessMenuLoop()
        {
            while (true)
            {
                GameFiber.Yield();

                try
                {
                    _pool?.Process();

                    if (!IsPlayerOnDuty())
                    {
                        if (_mainMenu != null)
                            _mainMenu.Visible = false;

                        continue;
                    }

                    if (Game.IsKeyDown(OpenKey))
                    {
                        if (_mainMenu != null)
                            _mainMenu.Visible = !_mainMenu.Visible;

                        while (Game.IsKeyDown(OpenKey))
                            GameFiber.Yield();
                    }
                }
                catch (Exception ex)
                {
                    Game.LogTrivial(
                        "[JM Callouts Remastered ERROR]: "
                        + "PoliceToolsMenu.ProcessMenuLoop: "
                        + ex.Message);
                }
            }
        }
    }
}