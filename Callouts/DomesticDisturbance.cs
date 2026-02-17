using CalloutInterfaceAPI;
using RAGENativeUI.Elements;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Domestic Disturbance - Franklin's Old Crib", CalloutProbability.Medium, "Reports of a domestic disturbance", "Code 2", "LSPD")]

    public class DomesticDisturbance : Callout
    {
        // General Variables //
        private static Ped victim;
        private static Ped suspect;
        private static Blip vicBlip;
        private static Blip susBlip;
        private static Vector3 spawnPoint;
        private static Vector3 suspectSpawnpoint;
        private static float suspectHeading;
        private static float heading;
        private static int counter;
        private static string malefemale;
        private static string[] weaponList = new string[] { "weapon_crowbar", "weapon_pistol", "weapon_combatpistol", "weapon_doubleaction", "weapon_knife", "weapon_battleaxe", "weapon_switchblade" };

        // dialog
        private static List<JMCommonLib.DialogLine> dialogLines = new();

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnPoint = new(-9.02f, -1440.39f, 31.10f);
            heading = 204.81f;
            suspectSpawnpoint = new(-18.09f, -1432.39f, 31.10f);
            suspectHeading = 236.09f;
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_DomesticDisturbance_Crime_01", spawnPoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A Domestic Disturbance In Progress");
            CalloutMessage = "Reports of a domestic disturbance";
            CalloutPosition = spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Domestic Disturbance callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");


            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", spawnPoint);


            victim = new Ped(spawnPoint, heading)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };

            // use dialog helper instead of direct animation calls in Process
            JMCommonLib.PlayPedAnimation(victim, "friends@frj@ig_1", "wave_a", -1f, AnimationFlags.Loop);

            PolicingRedefined.API.PedAPI.IsPedDrunk(suspect);

            suspect = new Ped(suspectSpawnpoint, suspectHeading)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.KeepTasks = true;
            suspect.IsValid();
            susBlip = suspect.AttachBlip();
            susBlip.Color = System.Drawing.Color.Red;
            suspect.Exists();

            vicBlip = victim.AttachBlip();
            vicBlip.Color = System.Drawing.Color.DodgerBlue;
            vicBlip.IsRouteEnabled = true;

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (victim.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            // prepare dialog lines
            dialogLines = new List<JMCommonLib.DialogLine>
            {
                new JMCommonLib.DialogLine("You", "It's the Police. Hello, there " + malefemale + ". How are you? and what's seems to be the problem? I have gotten a call from your neighbor saying that you and another person were arguing about something.", "", ""),
                new JMCommonLib.DialogLine("Victim", "Hello, Officer. I am doing fine.... well, kinda. We are having an argument over headphones and earbuds. My buddy claims that over the head headphones is different from headphones. I told my buddy is stil headphones. I do apologize for you being called out.", "anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo", "idle_a", AnimationFlags.Loop),
                new JMCommonLib.DialogLine("You", "Is that why I was being called out here over headphones and earbuds?", "rcmjosh1", "idle", AnimationFlags.Loop),
                new JMCommonLib.DialogLine("You", "I'll solve this argument right now. Headphones is headphones. The over the ear headphones is considered headphones. Earbuds is earbuds. I swear y'all Gen Z's are being idiotic.", "", ""),
                new JMCommonLib.DialogLine("You", "But I will talk to your buddy and tell them what I said.", "", ""),
                new JMCommonLib.DialogLine("Victim", "I'm not a Gen Z, officer, my buddy is. But ok officer.", "josh_1_int-5", "cs_josh_dual-5", AnimationFlags.Loop),
                new JMCommonLib.DialogLine("Narrator", "Conversation Ended. Talk to the ~r~Suspect~w~. Roleplay it out.", "", "")
            };

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();
            if (victim != null && victim.Exists()) victim.Delete();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();


            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("Call for back up at anytime by pressing ~y~" + Settings.CallBackUpUnitKey.ToString() + "~w~.", 5000);
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupAPI.RequestBackup(PolicingRedefined.API.EBackupUnit.LocalPatrol, PolicingRedefined.Backup.Entities.EBackupResponseCode.Code2, true, true, true);
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance", "~b~You~w~: I have a ~g~Code 2~w~ Domestic Disturbance in progress. Requesting backup.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
            }

            if (MainPlayer.DistanceTo(victim) <= 10f)
            {
                // advance dialog using helper
                if (dialogLines != null && dialogLines.Count > 0)
                {
                    bool finished = JMCommonLib.AdvanceDialog(ref counter, dialogLines, victim);
                    if (finished)
                    {
                        // conversation finished; clear dialog to avoid replay
                        dialogLines = null;
                        counter = 0;
                    }
                }
            }

            if (MainPlayer.IsDead)
            {

                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Callout Failed!","You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.MissionMessages = false;
                }

                End();
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }
        }

        public override void End()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();
            if (victim != null && victim.Exists()) victim.Delete();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Nice work, Officer!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            base.End();

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Domestic Disturbance is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }
    }
}
