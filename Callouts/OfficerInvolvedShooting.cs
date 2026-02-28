using CalloutInterfaceAPI;
using RAGENativeUI;
using RAGENativeUI.Elements;
using RAGENativeUI.PauseMenu;
using System;
using System.Windows.Forms;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Officer Involved Shooting", CalloutProbability.Medium, "Officer Involved Shooting Reported", "Code 3", "LSPD")]
    public class OfficerInvolvedShooting : Callout
    {
        // Constants for better maintainability
        private const float ENGAGEMENT_DISTANCE = 3500f;
        private const int HEAVY_ARMOR = 3500;
        private const short WEAPON_AMMO = 9999;
        private const float CALLOUT_AREA_RADIUS = 100f;

        // Model arrays
        private static readonly string[] copList = new string[] 
        { 
            "s_f_y_cop_01", "s_m_y_cop_01", "csb_cop", 
            "s_f_y_sheriff_01", "s_m_y_sheriff_01" 
        };

        private static readonly string[] emergencyVehicleList = new string[] 
        { 
            "police", "police2", "police3", "police4", 
            "sheriff", "sheriff2", "police5", "polgauntlet", 
            "policeb", "fbi", "fbi2", "riot", 
            "policeold1", "policeold2", "poldominator10", 
            "poldorado", "polgreenwood", "polimpaler5", 
            "polimpaler6", "polcaracara", "polcoquette4", 
            "polfaction2", "polterminus", "policeb2" 
        };

        // Entity references
        private Ped suspect;
        private Ped cop;
        private Vehicle lawEnforcementVehicle;

        // Blip references
        private Blip copBlip;
        private Blip suspectBlip;
        private Blip vehicleBlip;

        // Spawn data
        private Vector3 spawnpoint;
        private Vector3 suspectSpawn;
        private Vector3 vehicleSpawn;
        private float heading;
        private float susHeading;

        // State tracking
        private bool combatInitiated;
        private bool copWeaponGiven;

        public override bool OnBeforeCalloutDisplayed()
        {
            // Check DLC requirements
            if (!DLCChecker.AreRequiredDLCsInstalled())
            {
                string missing = DLCChecker.GetMissingDLC();
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~r~DLC Missing", "~w~JMCallouts Remastered", 
                    $"Required DLC '{missing}' is not installed. This callout will not function properly.");
                LogDebug($"Required DLC '{missing}' is not installed. This callout will not function properly.");
                return false;
            }

            // Initialize spawn locations
            spawnpoint = new Vector3(1115.81873f, -3115.11768f, 5.80089569f);
            heading = 267.799866f;
            suspectSpawn = new Vector3(1147.40564f, -3114.71729f, 5.8009f);
            susHeading = 110.051826f;
            vehicleSpawn = new Vector3(1101.583f, -3107.8103f, 5.900779f);

            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, CALLOUT_AREA_RADIUS);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_ShotsFired", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Officer Involved Shooting Reported");
            
            CalloutMessage = "Officer Involved Shooting Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            LogDebug("Officer Involved Shooting callout accepted!");

            // Display notifications
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", 
                "~w~Officer Involved Shooting", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 3~w~.");

            Game.DisplayNotification("3dtextures", "mpgroundlogo_cops", "~b~Chief of Police", 
                "Chief McChuckleson", "Lethal Force Is Authorized! Take him out, damn it!");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("LETHALFORCEISAUTHORIZED");

            // Spawn officer
            try
            {
                cop = new Ped(copList[new Random().Next(copList.Length)], spawnpoint, heading);
                if (!cop.Exists())
                {
                    LogDebug("Failed to spawn cop ped.");
                    return false;
                }

                cop.IsPersistent = true;
                cop.BlockPermanentEvents = true;

                copBlip = cop.AttachBlip();
                copBlip.Color = System.Drawing.Color.Blue;
                copBlip.IsFriendly = true;
                copBlip.IsRouteEnabled = true;
            }
            catch (Exception ex)
            {
                LogDebug($"Error spawning cop: {ex.Message}");
                CleanupEntities();
                return false;
            }

            // Spawn suspect
            try
            {
                suspect = new Ped(suspectSpawn, susHeading);
                if (!suspect.Exists())
                {
                    LogDebug("Failed to spawn suspect ped.");
                    CleanupEntities();
                    return false;
                }

                suspect.IsPersistent = true;
                suspect.BlockPermanentEvents = true;
                suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", WEAPON_AMMO, true);
                suspect.Armor = HEAVY_ARMOR;

                suspectBlip = suspect.AttachBlip();
                suspectBlip.Color = System.Drawing.Color.Red;
            }
            catch (Exception ex)
            {
                LogDebug($"Error spawning suspect: {ex.Message}");
                CleanupEntities();
                return false;
            }

            // Spawn vehicle
            try
            {
                lawEnforcementVehicle = new Vehicle(emergencyVehicleList[new Random().Next(emergencyVehicleList.Length)], 
                    vehicleSpawn, 0f);
                
                if (lawEnforcementVehicle.Exists())
                {
                    lawEnforcementVehicle.IsPersistent = true;
                    lawEnforcementVehicle.IsSirenOn = true;
                    lawEnforcementVehicle.IsSirenSilent = true;

                    vehicleBlip = lawEnforcementVehicle.AttachBlip();
                    vehicleBlip.Color = System.Drawing.Color.LightBlue;
                }
                else
                {
                    LogDebug("LawEnforcementVehicle spawn failed.");
                }
            }
            catch (Exception ex)
            {
                LogDebug($"Error spawning vehicle: {ex.Message}");
                // Continue without vehicle - not critical
            }

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            CleanupEntities();
            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            // Check if player is dead
            if (MainPlayer.IsDead)
            {
                ShowMissionFailure();
                End();
                return;
            }

            // Manual end key
            if (Game.IsKeyDown(Keys.End))
            {
                ShowMissionComplete();
                LogDebug("Officer Involved Shooting has been ended by the player.");
                End();
                return;
            }

            // Request backup
            if (Game.IsKeyDown(Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestPanicBackup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", 
                    "~w~Officer Involved Shooting", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            // Call ambulance
            if (Game.IsKeyDown(Settings.CallAmbulanceKey))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestEMSCode3Backup();
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Call_Ambulance_Audio");
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", 
                    "~b~Dispatch Center~w~", "~b~Dispatch~w~: An ambulance has been called to the scene.");
            }

            // Initialize combat when player is close enough
            if (!combatInitiated && MainPlayer.DistanceTo(cop) <= ENGAGEMENT_DISTANCE)
            {
                InitiateCombat();
                combatInitiated = true;
            }

            // Auto-end when suspect is neutralized
            if (combatInitiated && suspect.Exists() && (suspect.IsDead || suspect.IsCuffed))
            {
                GameFiber.Sleep(2000);
                ShowMissionComplete();
                End();
            }
        }

        public override void End()
        {
            CleanupEntities();

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", 
                "~w~Officer Involved Shooting", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect Neutralized!", 
                    RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }

            LogDebug("Officer Involved Shooting is Code 4!");
            base.End();
        }

        // Helper Methods

        private void InitiateCombat()
        {
            if (!cop.Exists() || !suspect.Exists()) return;

            try
            {
                // Give cop weapon once
                if (!copWeaponGiven)
                {
                    cop.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", WEAPON_AMMO, true);
                    cop.Armor = HEAVY_ARMOR;
                    copWeaponGiven = true;
                }

                cop.Tasks.FightAgainst(suspect);
                suspect.Tasks.FightAgainst(MainPlayer);
                suspect.Tasks.FightAgainst(cop);
            }
            catch (Exception ex)
            {
                LogDebug($"Error initiating combat: {ex.Message}");
            }
        }

        private void CleanupEntities()
        {
            if (cop?.Exists() == true) cop.Delete();
            if (copBlip?.Exists() == true) copBlip.Delete();
            if (lawEnforcementVehicle?.Exists() == true) lawEnforcementVehicle.Delete();
            if (vehicleBlip?.Exists() == true) vehicleBlip.Delete();
            if (suspect?.Exists() == true) suspect.Delete();
            if (suspectBlip?.Exists() == true) suspectBlip.Delete();
        }

        private void ShowMissionComplete()
        {
            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CALLOUT COMPLETE!", "Return to patrol the streets!", 
                RAGENativeUI.HudColor.Yellow, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }
        }

        private void ShowMissionFailure()
        {
            BigMessageThread bigMessage = new BigMessageThread();
            bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", 
                RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
        }

        private void LogDebug(string message)
        {
            if (Settings.EnableDebugLogging)
            {
                string formattedMessage = $"JM Callouts Remastered [Log]: {message}";
                Game.LogTrivial(formattedMessage);
                LoggingManager.Log(message);
            }
        }
    }
}
