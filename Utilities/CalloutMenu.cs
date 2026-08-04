using LemonUI;
using LemonUI.Menus;
using LSPD_First_Response.Mod.API;
using Rage;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using JMCalloutsRemastered.Callouts;

namespace JMCalloutsRemastered.Utilities
{
    /// <summary>
    /// Manages the JM Callouts Remastered LemonUI callout menu.
    /// Open with F11 (configurable) while on duty.
    /// </summary>
    internal static class CalloutMenu
    {
        // ── LemonUI objects ────────────────────────────────────────────────────
        private static ObjectPool _pool;
        private static NativeMenu _mainMenu;
        private static NativeMenu _calloutSubMenu;

        // ── Key to open the menu ───────────────────────────────────────────────
        private static readonly Keys OpenKey = Keys.F11;

        // ── Callout roster pulled from Settings ───────────────────────────────
        // Each entry: (display name, Type)
        private static readonly List<(string Label, Type CalloutType)> _calloutEntries
            = new List<(string, Type)>
        {
            ("911 Hang-Up",                             typeof(_911HangUp)),
            ("Abandoned Car on Railroad Tracks",        typeof(AbandonedCarOnRailroadTracks)),
            ("Bicycle Blocking Roadway",                typeof(BicycleBlockingRoadway)),
            ("Code Karen",                              typeof(CodeKaren)),
            ("Dead Body",                               typeof(DeadBody)),
            ("Domestic Disturbance",                    typeof(DomesticDisturbance)),
            ("Domestic Disturbance - Grapeseed",        typeof(DomesticDisturbanceGrapeSeed)),
            ("Domestic Disturbance - Harmony",          typeof(DomesticDisturbanceHarmony)),
            ("Domestic Disturbance - Paleto Bay",       typeof(DomesticDisturbancePaletoBay)),
            ("Domestic Disturbance - Sandy Shores",     typeof(DomesticDisturbanceSandyShores)),
            ("First Amendment Auditors",                typeof(FirstAmendmentAuditors)),
            ("GTA 6 Heist",                             typeof(GTA6Heist)),
            ("Homeless Person",                         typeof(HomelessPerson)),
            ("Illegal Campfire on Public Beach",        typeof(IllegalCampfireOnPublicBeach)),
            ("Illegal Prostitution",                    typeof(IllegalProstitution)),
            ("Injured Person",                          typeof(InjuredPerson)),
            ("Intoxicated Individual",                  typeof(IntoxicatedIndividual)),
            ("Lost Individual",                         typeof(LostIndividual)),
            ("Marital Dispute",                         typeof(MaritalDispute)),
            ("Person Carrying an Explosive Weapon",     typeof(PersonCarryingAnExplosiveWeapon)),
            ("Person on the Highway",                   typeof(PersonOnTheHighway)),
            ("Peeping Tom",                             typeof(PeepingTom)),
            ("Police Ambush",                           typeof(PoliceAmbush)),
            ("Possible Prostitution",                   typeof(PossibleProstitution)),
            ("Prank Call",                              typeof(PrankCall)),
            ("Public Disturbance",                      typeof(PublicDisturbance)),
            ("Prostitution Sting",                      typeof(ProstitutionSting)),
            ("Purple Alert",                            typeof(PurpleAlert)),
            ("Refuse to Leave",                         typeof(RefuseToLeave)),
            ("Refuse to Pay",                           typeof(RefuseToPay)),
            ("Soliciting",                              typeof(Soliciting)),
            ("Soliciting - Del Perro",                  typeof(SolicitingDelPerro)),
            ("Squatters at Abandoned Motel",            typeof(SquattersTrespassingOnAbandonedMotelProperty)),
            ("Stalking",                                typeof(Stalking)),
            ("Stolen Construction Equipment",           typeof(StolenConstructionEquipment)),
            ("Stolen Money Truck",                      typeof(StolenMoneyTruck)),
            ("Suspicious Activity",                     typeof(SuspiciousActivity)),
            ("Suspicious Person",                       typeof(SuspiciousPerson)),
            ("The Taco Dispute",                        typeof(TheTacoDispute)),
            ("Trespassing - Casino Track",              typeof(TrespassingOnCasinoTrack)),
            ("Trespassing - Construction Property",     typeof(TrespassingOnConstructionProperty)),
            ("Trespassing - Private Property",          typeof(TrespassingOnPrivateProperty)),
            ("Trespassing - Railroad Property",         typeof(TrespassingOnRailRoadProperty)),
            ("Trespassing - School Grounds",            typeof(TrespassingOnSchoolGrounds)),
            ("Unauthorized Access - Movie Studio",      typeof(UnauthorizedAccessMovieStudio)),
        };

        // ── Public API ─────────────────────────────────────────────────────────

        /// <summary>
        /// Builds the LemonUI menu pool and registers a GameFiber to process it.
        /// Call once from <see cref="Main.Functions_OnOnDutyStateChanged"/> when going on duty.
        /// </summary>
        internal static void Initialize()
        {
            try
            {
                _pool = new ObjectPool();

                // ── Main menu ──────────────────────────────────────────────────
                _mainMenu = new NativeMenu("JM Callouts Remastered", "Callout Menu");

                // 1. Select Callout (sub-menu)
                _calloutSubMenu = new NativeMenu("JM Callouts Remastered", "Select a Callout");
                BuildCalloutSubMenu();
                _pool.Add(_calloutSubMenu);

                NativeSubmenuItem selectCalloutItem = new NativeSubmenuItem(_calloutSubMenu, _mainMenu);
                selectCalloutItem.Title = "Select a Callout";
                selectCalloutItem.Description = "Manually trigger one of the registered callouts.";
                _mainMenu.Add(selectCalloutItem);

                // 2. Get Ammo
                NativeItem getAmmoItem = new NativeItem("Get Ammo", "Refill ammo for all weapons in your inventory.");
                getAmmoItem.Activated += OnGetAmmo;
                _mainMenu.Add(getAmmoItem);

                // 3. Get Armor
                NativeItem getArmorItem = new NativeItem("Get Armor", "Restore your body armor to full.");
                getArmorItem.Activated += OnGetArmor;
                _mainMenu.Add(getArmorItem);

                // 4. Get Loadout
                NativeItem getLoadoutItem = new NativeItem("Get Loadout", "Equip your standard officer loadout.");
                getLoadoutItem.Activated += OnGetLoadout;
                _mainMenu.Add(getLoadoutItem);

                // 5. Request Backup
                NativeItem requestBackupItem = new NativeItem("Request Backup", "Request a backup unit to respond to your location.");
                requestBackupItem.Activated += OnRequestBackup;
                _mainMenu.Add(requestBackupItem);

                _pool.Add(_mainMenu);

                // ── Process loop ───────────────────────────────────────────────
                GameFiber.StartNew(ProcessMenuLoop, "JMCallouts_MenuFiber");

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered]: CalloutMenu initialized. Press " + OpenKey + " to open.");
                    LoggingManager.Log("CalloutMenu initialized. Open key: " + OpenKey);
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered ERROR]: CalloutMenu.Initialize failed: " + ex.Message);
                LoggingManager.Log("CalloutMenu.Initialize failed: " + ex.Message, LoggingManager.LogLevel.Error);
            }
        }

        // ── Private helpers ────────────────────────────────────────────────────

        private static void BuildCalloutSubMenu()
        {
            foreach (var entry in _calloutEntries)
            {
                // Capture loop variable safely
                Type calloutType = entry.CalloutType;
                string label     = entry.Label;

                NativeItem item = new NativeItem(label, "Manually start the ~b~" + label + "~w~ callout.");
                item.Activated += (sender, e) =>
                {
                    _calloutSubMenu.Visible = false;
                    _mainMenu.Visible       = false;
                    TriggerCallout(calloutType, label);
                };
                _calloutSubMenu.Add(item);
            }
        }

        private static void TriggerCallout(Type calloutType, string displayName)
        {
            try
            {
                Functions.StartCallout(calloutType.Name);
                Game.DisplayNotification(
                    "web_jonjongames", "web_jonjongames",
                    "~w~JM Callouts Remastered", "~b~Callout Menu",
                    "~w~Starting callout: ~b~" + displayName);

                if (Settings.EnableDebugLogging)
                    LoggingManager.Log("CalloutMenu: Manually triggered callout " + displayName);
            }
            catch (Exception ex)
            {
                Game.DisplayNotification(
                    "commonmenu", "mp_alerttriangle",
                    "~w~JM Callouts Remastered", "~r~Callout Menu Error",
                    "~w~Could not start ~b~" + displayName + "~w~. See log.");
                Game.LogTrivial("[JM Callouts Remastered ERROR]: TriggerCallout(" + displayName + "): " + ex.Message);
                LoggingManager.Log("TriggerCallout error for " + displayName + ": " + ex.Message, LoggingManager.LogLevel.Error);
            }
        }

        private static void OnGetAmmo(object sender, EventArgs e)
        {
            try
            {
                Ped player = Game.LocalPlayer.Character;
                if (!player.Exists()) return;

                foreach (Rage.WeaponDescriptor weapon in player.Inventory.Weapons)
                    player.Inventory.GiveNewWeapon(weapon.Asset, 9999, false);

                Game.DisplayNotification(
                    "web_jonjongames", "web_jonjongames",
                    "~w~JM Callouts Remastered", "~b~Callout Menu",
                    "~w~Ammo ~g~refilled~w~ for all weapons.");

                if (Settings.EnableDebugLogging)
                    LoggingManager.Log("CalloutMenu: Player ammo refilled.");
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered ERROR]: OnGetAmmo: " + ex.Message);
            }
        }

        private static void OnGetArmor(object sender, EventArgs e)
        {
            try
            {
                Ped player = Game.LocalPlayer.Character;
                if (!player.Exists()) return;

                player.Armor = 100;

                Game.DisplayNotification(
                    "web_jonjongames", "web_jonjongames",
                    "~w~JM Callouts Remastered", "~b~Callout Menu",
                    "~w~Body armor ~g~restored~w~ to full.");

                if (Settings.EnableDebugLogging)
                    LoggingManager.Log("CalloutMenu: Player armor restored.");
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered ERROR]: OnGetArmor: " + ex.Message);
            }
        }

        private static void OnGetLoadout(object sender, EventArgs e)
        {
            try
            {
                Ped player = Game.LocalPlayer.Character;
                if (!player.Exists()) return;

                // Standard officer loadout
                player.Inventory.GiveNewWeapon("WEAPON_PISTOL_MK2",       250,  false);
                player.Inventory.GiveNewWeapon("WEAPON_STUNGUN",           100,  false);
                player.Inventory.GiveNewWeapon("WEAPON_NIGHTSTICK",        1,    false);
                player.Inventory.GiveNewWeapon("WEAPON_FLASHLIGHT",        1,    false);
                player.Inventory.GiveNewWeapon("WEAPON_PUMPSHOTGUN_MK2",   60,   false);
                player.Inventory.GiveNewWeapon("WEAPON_CARBINERIFLE_MK2",  300,  false);
                player.Armor = 100;

                Game.DisplayNotification(
                    "web_jonjongames", "web_jonjongames",
                    "~w~JM Callouts Remastered", "~b~Callout Menu",
                    "~w~Officer loadout ~g~equipped~w~.");

                if (Settings.EnableDebugLogging)
                    LoggingManager.Log("CalloutMenu: Officer loadout given to player.");
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered ERROR]: OnGetLoadout: " + ex.Message);
            }
        }

        private static void OnRequestBackup(object sender, EventArgs e)
        {
            try
            {
                JMCommonLib.RequestCode2Backup();

                Game.DisplayNotification(
                    "web_jonjongames", "web_jonjongames",
                    "~w~JM Callouts Remastered", "~b~Callout Menu",
                    "~b~You~w~: Dispatch, requesting backup to my location.");

                if (Settings.EnableDebugLogging)
                    LoggingManager.Log("CalloutMenu: Backup requested via menu.");
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered ERROR]: OnRequestBackup: " + ex.Message);
            }
        }

        private static void ProcessMenuLoop()
        {
            while (true)
            {
                GameFiber.Yield();

                try
                {
                    _pool?.Process();

                    if (Game.IsKeyDown(OpenKey) && LSPD_First_Response.Mod.API.Functions.GetCurrentCallout() != null)
                    {
                        if (_mainMenu != null)
                            _mainMenu.Visible = !_mainMenu.Visible;
                    }
                }
                catch (Exception ex)
                {
                    Game.LogTrivial("[JM Callouts Remastered ERROR]: CalloutMenu ProcessMenuLoop: " + ex.Message);
                }
            }
        }
    }
}