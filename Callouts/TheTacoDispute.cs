using System;
using System.Collections.Generic;
using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{


    [CalloutInterface("[JM Callouts] The Taco Dispute", CalloutProbability.Medium, "A taco business requesting police assistance", "CODE2", "LSPD")]
    public class TheTacoDispute : Callout
    {
        private static Ped suspect;
        private static Blip suspectBlip;
        private static Ped theManager;
        private static Blip managerBlip;
        private static Vector3 spawnpoint;
        private static int counter;
        private static string malefemale;
        private static readonly string[] managerPedList = new string[] { "s_m_m_ammucountry", "ig_andreas", "csb_anita", "a_f_y_business_01" };
        private static Vector3 managerSpawn;

        // Dialog lines using JMCommon helper
        private static List<JMCommonLib.DialogLine> dialogLines;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(4.41f, -1604.42f, 29.29f),
                new(651.34f, 2727.58f, 42.00f),
                new(447.91f, -1244.57f, 30.29f),
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_The_Taco_Dispute_Callout_Audio_1");
            // localized callout message
            CalloutInterfaceAPI.Functions.SendMessage(this, "TacoStand_Dispute_Callout");
            CalloutMessage = "Taco Stand Dispute";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: The Taco Dispute callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~The Taco Dispute", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            else
            {
                Settings.ConsoleCommandHelp = false;
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Taco_Dispute_Respond_Code_2_Audio");

            suspect = new Ped(spawnpoint);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();
            suspect.Exists();

            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);

            suspectBlip = suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.Yellow;
            suspectBlip.IsRouteEnabled = true;

            // spawn a manager ped at/near the callout location so the player can roleplay talking to them
            try
            {
                managerSpawn = new Vector3(spawnpoint.X + 1.5f, spawnpoint.Y + 0.5f, spawnpoint.Z);
                var rnd = new Random();
                string managerModel = managerPedList[rnd.Next(managerPedList.Length)];

                theManager = new Ped(managerModel, managerSpawn, 0f);
                theManager.IsPersistent = true;
                theManager.BlockPermanentEvents = true;
                theManager.IsValid();

                theManager.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_smoking@male@male_a"), "idle_a", -1f, AnimationFlags.Loop);

                managerBlip = theManager.AttachBlip();
                managerBlip.Color = System.Drawing.Color.Red;
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Failed to spawn manager for The Taco Dispute: " + ex.Message);
                LoggingManager.Log("JM Callouts Remastered [ERROR]: Failed to spawn manager for The Taco Dispute: " + ex.Message);
            }

            if (suspect.IsMale)
                malefemale = "sir";
            else
                malefemale = "ma'am";

            return base.OnCalloutAccepted();
        }

        public override void End()
        {
            if (suspect.Exists()) suspect.Dismiss();
            if (suspectBlip.Exists()) suspectBlip.Delete();
            if (theManager.Exists()) theManager.Dismiss();
            if (managerBlip.Exists()) managerBlip.Delete();

            // Reset dialog state
            dialogLines = null;
            counter = 0;

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~The Taco Dispute", "~b~You~w~: Dispatch, we are ~g~Code4~w~. Show me back10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            base.End();

            if (Settings.MissionMessages)
            {

                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("Code4_Title", "Code4_Subtitle", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }


            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - The Taco Dispute is Code4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }
    }
}
