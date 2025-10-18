using System;
using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{


    [CalloutInterface("[JM Callouts] The Taco Dispute", CalloutProbability.Medium, "A taco business requesting police assistance", "CODE 2", "LSPD")]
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
            CalloutInterfaceAPI.Functions.SendMessage(this, "An individual causing a scene at a local taco shop.");
            CalloutMessage = "Taco Stand Dispute Reported";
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

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~The Taco Dispute", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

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

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect) suspect.Delete();
            if (suspectBlip) suspectBlip.Delete();
            if (theManager) theManager.Delete();
            if (managerBlip) managerBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();


            if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
            {
                counter++;
                try
                {
                    if (counter == 1)
                    {
                        NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1);
                        Game.DisplaySubtitle("~b~You~w~: Excuse me, " + malefemale + ". What's going on here? What's the problem?");
                    }
                    if (counter == 2)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: About time! These people are not letting me buy my tacos. It's my right to eat my American made tacos.");
                    }
                    if (counter == 3)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: What exactly was said?");
                    }
                    if (counter == 4)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: Are you for real?");
                    }
                    if (counter == 5)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: Yes. I need more information on the situation. I wasn't here, I don't know what happened. Just explain to me what happened so I understand the situation.");
                    }
                    if (counter == 6)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: Oh, Jesus fucking Christ. Okay fine. I was hungry, I decided to go to the taco stand and get me some tacos, I stepped aside to make sure I have money to pay for my food.");
                    }
                    if (counter == 7)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: Okay, go on.");
                    }
                    if (counter == 8)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: I went up to the window and started ordering but the manager told me that I need to leave and I asked why.");
                    }
                    if (counter == 9)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: Did they give you a reason why they told you to leave?");
                    }
                    if (counter == 10)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: No. I didn't do anything wrong. I have my 'Murican right to eat tacos, I'm hangry, I need food in me.....Pause. I'm just hangry.");
                    }
                    if (counter == 11)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: Okay, I'll talk to the manager and see what they say. Sit tight for me.");
                    }
                    if (counter == 12)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: Okay.");
                    }
                    if (counter == 13)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                        Game.DisplayHelp("Talk to the manager. *Roleplay it out*");
                    }
                    if (counter == 14)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: Okay, " + malefemale + ". I talked to the manager and they said you've made that story up and they said, you were pan handling outside of their store.");
                    }
                    if (counter == 15)
                    {
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: ~o~BULLSHIT~w~! I call bullshit!");
                    }
                    if (counter == 16)
                    {

                        Game.DisplaySubtitle("Conversation Ended! Deal with the situation");
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                    }
                }
                catch (Exception ex)
                {
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~The Taco Dispute", "~r~Error", "An error occurred, please check the log.");
                    Game.LogTrivial("[JM Callouts Remastered Log]: Exception in The Taco Dispute callout: " + ex.Message);
                }

                if (MainPlayer.IsDead)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }
            }
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (suspectBlip) suspectBlip.Delete();
            if (theManager) theManager.Dismiss();
            if (managerBlip) managerBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~The Taco Dispute", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            base.End();

            if (Settings.MissionMessages)
            {

                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "You handled the situation well.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }


            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - The Taco Dispute is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }
    }
}
