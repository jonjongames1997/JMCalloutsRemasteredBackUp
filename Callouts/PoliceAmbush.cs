using CalloutInterfaceAPI;
using System;
using System.Collections.Generic;
using Rage;
using LSPD_First_Response.Engine.UI;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Police Ambush", CalloutProbability.Medium, "An unknown 911 call", "Code 2", "LSPD")]
    public class PoliceAmbush : Callout
    {
        // Instance fields (not static) to prevent state leakage between callouts
        private Vector3 ambushLocation;
        private bool ambushTriggered;
        private Ped theSuspect;
        private Vector3 calloutSpawn;
        private Blip suspectBlip;
        private float suspectHeading;
        private Vector3 suspectSpawn;
        private LHandle pursuit;
        private bool hasRequestedPanicBackup;

        // Constants for better maintainability
        private const int SUSPECT_ARMOR = 3500;
        private const int PLAYER_ARMOR = 3500;
        private const float AMBUSH_TRIGGER_DISTANCE = 50f;
        private const float CALLOUT_AREA_RADIUS = 100f;

        public override bool OnBeforeCalloutDisplayed()
        {
            calloutSpawn = new Vector3(-41.68f, -1816.88f, 26.55f);
            ambushLocation = new Vector3(5.50f, -1827.36f, 25.06f);
            suspectSpawn = new Vector3(43.40f, -1831.83f, 24.42f);
            suspectHeading = 330.24f;

            ShowCalloutAreaBlipBeforeAccepting(calloutSpawn, CALLOUT_AREA_RADIUS);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JM_PoliceAmbush_Crime", calloutSpawn);
            CalloutInterfaceAPI.Functions.SendMessage(this, "An unknown 911 call");
            CalloutMessage = "Unknown 911 call Reported";
            CalloutPosition = calloutSpawn;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            try
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Police Ambush callout accepted!");
                    LoggingManager.Log("Police Ambush callout accepted!", LoggingManager.LogLevel.Debug);
                }

                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", 
                    "~w~Police Ambush", "~b~Dispatch:~w~ An unknown 911 call was received. Respond ~r~Code 2.");

                // Spawn suspect
                theSuspect = new Ped(suspectSpawn)
                {
                    IsPersistent = true,
                    BlockPermanentEvents = true,
                    Armor = SUSPECT_ARMOR
                };

                if (!theSuspect.Exists())
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Failed to create suspect ped");
                    LoggingManager.Log("Police Ambush: Failed to create suspect ped", LoggingManager.LogLevel.Error);
                    return false;
                }

                theSuspect.Heading = suspectHeading;

                // Create suspect blip
                suspectBlip = theSuspect.AttachBlip();
                if (suspectBlip != null && suspectBlip.Exists())
                {
                    suspectBlip.Color = Color.Red;
                    suspectBlip.IsRouteEnabled = true;
                }

                // Request backup
                RequestBackup();

                return base.OnCalloutAccepted();
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JM Callouts Remastered Log]: Police Ambush OnCalloutAccepted error: {ex.Message}");
                LoggingManager.Log($"Police Ambush OnCalloutAccepted error: {ex}", LoggingManager.LogLevel.Error);
                return false;
            }
        }

        public override void OnCalloutNotAccepted()
        {
            CleanupEntities();
            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (theSuspect == null || !theSuspect.Exists())
            {
                End();
                return;
            }

            // Trigger ambush when player gets close
            if (!ambushTriggered && MainPlayer.DistanceTo(theSuspect) <= AMBUSH_TRIGGER_DISTANCE)
            {
                TriggerAmbush();
            }

            // Handle panic backup request (test key - consider removing in production)
            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract) && !hasRequestedPanicBackup)
            {
                hasRequestedPanicBackup = true;
                RequestPanicBackup();
            }

            // Check if suspect is arrested, dead, or fleeing
            if (ambushTriggered)
            {
                if (theSuspect.IsDead)
                {
                    if (Settings.EnableDebugLogging)
                    {
                        LoggingManager.Log("Police Ambush: Suspect is dead", LoggingManager.LogLevel.Debug);
                    }
                    Game.DisplaySubtitle("Suspect is ~r~down~w~. Call for medical assistance.", 5000);
                    End();
                }
                else if (LSPD_First_Response.Mod.API.Functions.IsPedArrested(theSuspect))
                {
                    if (Settings.EnableDebugLogging)
                    {
                        LoggingManager.Log("Police Ambush: Suspect arrested", LoggingManager.LogLevel.Debug);
                    }
                    Game.DisplaySubtitle("Suspect in ~g~custody~w~.", 5000);
                    End();
                }
                else if (pursuit == null && theSuspect.DistanceTo(MainPlayer) > 25f && !theSuspect.IsInCombat)
                {
                    // Start pursuit if suspect flees
                    StartPursuit();
                }
            }
        }

        public override void End()
        {
            CleanupEntities();
            
            if (pursuit != null)
            {
                LSPD_First_Response.Mod.API.Functions.ForceEndPursuit(pursuit);
                pursuit = null;
            }

            ambushTriggered = false;

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", 
                "~w~Police Ambush", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("Callout Complete", "You survived the ambush!", 
                    RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND("MISSION_COMPLETE_SUCCEEDED", "HUD_AWARDS");
            }

            base.End();
        }

        #region Helper Methods

        private void TriggerAmbush()
        {
            ambushTriggered = true;

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Ambush Triggered");
                LoggingManager.Log("Police Ambush: Ambush Triggered", LoggingManager.LogLevel.Debug);
            }

            // Give player armor boost
            MainPlayer.Armor = PLAYER_ARMOR;

            // Arm and engage suspect
            theSuspect.Inventory.GiveNewWeapon("WEAPON_ASSAULTRIFLE", 9999, true);
            theSuspect.RelationshipGroup = "HATES_PLAYER";
            theSuspect.Tasks.FightAgainst(MainPlayer, -1);

            Game.DisplaySubtitle("~r~It's an ambush! ~w~Take cover!", 5000);
        }

        private void StartPursuit()
        {
            try
            {
                pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
                LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, theSuspect);
                LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);

                if (Settings.EnableDebugLogging)
                {
                    LoggingManager.Log("Police Ambush: Started pursuit", LoggingManager.LogLevel.Debug);
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JM Callouts Remastered Log]: Failed to start pursuit: {ex.Message}");
                LoggingManager.Log($"Police Ambush: Failed to start pursuit: {ex}", LoggingManager.LogLevel.Error);
            }
        }

        private void RequestBackup()
        {
            try
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup(calloutSpawn);

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Requested PolicingRedefined Code 2 backup for Police Ambush.");
                    LoggingManager.Log("Police Ambush: Requested PolicingRedefined Code 2 backup.", LoggingManager.LogLevel.Debug);
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JM Callouts Remastered Log]: Failed to request PolicingRedefined backup: {ex.Message}");
                LoggingManager.Log($"Police Ambush: Failed to request PolicingRedefined backup: {ex}", LoggingManager.LogLevel.Error);
            }
        }

        private void RequestPanicBackup()
        {
            try
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestPanicBackup();
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("PR_AllUnitsRespond_02");

                if (Settings.EnableDebugLogging)
                {
                    LoggingManager.Log("Police Ambush: Panic backup requested", LoggingManager.LogLevel.Debug);
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JM Callouts Remastered Log]: Failed to request panic backup: {ex.Message}");
                LoggingManager.Log($"Police Ambush: Failed to request panic backup: {ex}", LoggingManager.LogLevel.Error);
            }
        }

        private void CleanupEntities()
        {
            if (theSuspect != null && theSuspect.Exists())
            {
                theSuspect.Dismiss();
            }

            if (suspectBlip != null && suspectBlip.Exists())
            {
                suspectBlip.Delete();
            }
        }

        #endregion
    }
}
