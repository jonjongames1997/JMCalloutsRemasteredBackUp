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
            CalloutInterfaceAPI.Functions.SendMessage(this, Utilities.LocalizationWrapper.T("TacoStand_Dispute_Callout"));
            CalloutMessage = Utilities.LocalizationWrapper.T("TacoStand_Dispute_Title");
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

            // Initialize dialog lines using LocalizationWrapper.Dialog (keys or raw text)
            dialogLines = new List<JMCommonLib.DialogLine>
            {
                Utilities.LocalizationWrapper.Dialog("You", $"Excuse me, {malefemale}. What's going on here? What's the problem?"),
                Utilities.LocalizationWrapper.Dialog("Suspect", "About time! These people are not letting me buy my tacos. It's my right to eat my American-made tacos.", "josh_1_int-5", "cs_josh_dual-5", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("You", "What exactly was said?", "anim@amb@nightclub@peds@", "rcmme_amanda1_stand_loop_cop", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("Suspect", "Are you for real?", "josh_1_int-5", "cs_josh_dual-5", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("You", "Yes. I need more information on the situation. I wasn't here, I don't know what happened. Just explain to me what happened so I understand the situation.", "anim@amb@nightclub@peds@", "rcmme_amanda1_stand_loop_cop", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("Suspect", "I was hungry and stepped aside to make sure I had money to pay for my food.", "josh_1_int-5", "cs_josh_dual-5", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("You", "Okay, go on.", "anim@amb@nightclub@peds@", "rcmme_amanda1_stand_loop_cop", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("Suspect", "I went up to the window and started ordering but the manager told me that I need to leave and I asked why.", "josh_1_int-5", "cs_josh_dual-5", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("You", "Did they give you a reason why they told you to leave?", "anim@amb@nightclub@peds@", "rcmme_amanda1_stand_loop_cop", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("Suspect", "No. I didn't do anything wrong. I'm hungry and I need food.", "josh_1_int-5", "cs_josh_dual-5", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("You", "Okay, I'll talk to the manager and see what they say. Sit tight for me.", "anim@amb@nightclub@peds@", "rcmme_amanda1_stand_loop_cop", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("Suspect", "Okay.", "josh_1_int-5", "cs_josh_dual-5", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("", Utilities.LocalizationWrapper.T("TalkToManager")),
                Utilities.LocalizationWrapper.Dialog("You", $"Okay, {malefemale}. I talked to the manager and they said you've made that story up and they said you were panhandling outside of their store.", "anim@amb@nightclub@peds@", "rcmme_amanda1_stand_loop_cop", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("Suspect", "That's not true! I call that false!", "anim@amb@casino@brawl@fights@argue@", "arguement_loop_mp_m_brawler_02", AnimationFlags.Loop),
                Utilities.LocalizationWrapper.Dialog("", Utilities.LocalizationWrapper.T("ConversationEnded"), "anim@amb@nightclub@peds@", "rcmme_amanda1_stand_loop_cop", AnimationFlags.Loop)
            };

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect.Exists()) suspect.Delete();
            if (suspectBlip.Exists()) suspectBlip.Delete();
            if (theManager.Exists()) theManager.Delete();
            if (managerBlip.Exists()) managerBlip.Delete();

            // Reset dialog state
            dialogLines = null;
            counter = 0;

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();


            // Use JMCommon.AdvanceDialog to handle dialog progression when the configured key is pressed
            if (suspect != null && MainPlayer.DistanceTo(suspect) <= 10f)
            {
                bool finished = JMCommonLib.AdvanceDialog(ref counter, dialogLines, suspect, Settings.Dialog);
                if (finished)
                {
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle(Utilities.LocalizationWrapper.T("ConversationEnded"));
                }
            }

            if (MainPlayer.IsDead)
            {
                JMCommonLib.ShowMissionFailed();
                End();
            }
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

                bigMessage.MessageInstance.ShowColoredShard(Utilities.LocalizationWrapper.T("Code4_Title"), Utilities.LocalizationWrapper.T("Code4_Subtitle"), RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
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
