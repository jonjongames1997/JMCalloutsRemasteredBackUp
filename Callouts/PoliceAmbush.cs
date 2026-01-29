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
        // Use PolicingRedefined backup API instead of manual AI spawn
        private static Vector3 ambushLocation; // Location where the ambush is set
        private static bool ambushTriggered = false; // Flag to indicate if the ambush has been triggered
        private static Ped theSuspect; // The suspect Ped
        private static Vector3 calloutSpawn; // Location where the callout spawns
        private static Blip suspectBlip; // Blip for the suspect
        private static float suspectHeading; // Heading for the suspect
        private static int suspectArmour = 3500; // Armour value for the suspect
        private static int playerArmour = 3500; // Armour value for the player
        private static Vector3 suspectSpawn;



        public override bool OnBeforeCalloutDisplayed()
        {
            calloutSpawn = new(-41.68f, -1816.88f, 26.55f); // Location where the callout spawns
            ambushLocation = new(5.50f, -1827.36f, 25.06f); // Location where the ambush is set
            suspectSpawn = new(43.40f, -1831.83f, 24.42f); // The suspect Ped spawn
            suspectHeading = 330.24f; // Heading for the suspect
            ShowCalloutAreaBlipBeforeAccepting(calloutSpawn, 100f); // Show the callout area blip
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JM_PoliceAmbush_Crime", calloutSpawn); // Play scanner audio
            CalloutInterfaceAPI.Functions.SendMessage(this, "An unknown 911 call"); // Send message to the player
            CalloutMessage = "Unknown 911 call Reported"; // Set the callout message
            CalloutPosition = calloutSpawn; // Set the callout position

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging) // If debug logging is enabled
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Police Ambush callout accepted!");
                LoggingManager.Log("Police Ambush callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false; // Disable debug logging
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Police Ambush", "~b~Dispatch:~w~ An unknown 911 call was received. Respond ~r~Code 2."); // Display notification to the player

            theSuspect = new Ped(suspectSpawn); // Create the suspect Ped
            theSuspect.IsPersistent = true; // Make the suspect persistent
            theSuspect.BlockPermanentEvents = true; // Block permanent events for the suspect
            theSuspect.Armor = suspectArmour; // Set the suspect's armour
            theSuspect.Exists();
            theSuspect.IsValid();

            suspectBlip = theSuspect.AttachBlip(); 
            if (suspectBlip != null) 
            {
                suspectBlip.Color = Color.Red;
                suspectBlip.IsRouteEnabled = true; 
            }

            // Request PolicingRedefined Code 2 backup at the callout position (falls back internally if PR not available)
            try
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup(calloutSpawn);

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Requested PolicingRedefined Code 2 backup for Police Ambush.");
                    LoggingManager.Log("Police Ambush: Requested PolicingRedefined Code 2 backup.");
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Failed to request PolicingRedefined backup: " + ex.Message);
                LoggingManager.Log("Police Ambush: Failed to request PolicingRedefined backup: " + ex.Message);
            }

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (theSuspect != null && theSuspect.Exists()) theSuspect.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();

            // PolicingRedefined handles backup entity cleanup

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if(!ambushTriggered && theSuspect != null && theSuspect.Exists() && MainPlayer.DistanceTo(theSuspect) <= 50f)
            {
                ambushTriggered = true;
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Ambush Triggered");
                    LoggingManager.Log("[JMCallouts]: Ambush Triggered");
                }
                else
                {
                    Settings.EnableDebugLogging = false;
                }

                MainPlayer.Armor = playerArmour;
                theSuspect.Tasks.FightAgainst(MainPlayer, -1);
                theSuspect.Tasks.FightAgainstClosestHatedTarget(100f);
                theSuspect.Inventory.GiveNewWeapon("WEAPON_ASSAULTRIFLE", 9999, true);
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestPanicBackup();
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("PR_AllUnitsRespond_02");
            }

            base.Process();

            Game.LogTrivial($"suspect==null:{theSuspect == null}, Exists:{theSuspect?.Exists() ?? false}");
        }

        public override void End()
        {
            if (theSuspect != null && theSuspect.Exists()) theSuspect.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();

            // PolicingRedefined handles dispatched backup cleanup
            ambushTriggered = false;
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Police Ambush", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("Callout Complete", "You survived the ambush!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND("MISSION_COMPLETE_SUCCEEDED", "HUD_AWARDS");
            }
            else
            {
                Settings.MissionMessages = false;
            }

            base.End();
        }
    }
}
