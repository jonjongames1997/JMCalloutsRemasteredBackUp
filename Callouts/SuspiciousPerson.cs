using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Suspicious Person", CalloutProbability.Medium, "Reports of a suspicious person", "Code 2", "LSPD")]

    public class SuspiciousPerson : Callout
    {
        private static Ped suspect;
        private static Vector3 spawnpoint;
        private static int counter;
        private static string malefemale;
        private static Blip susBlip;
        private static string copGender;
        private static ScenarioType scenario;

        private enum ScenarioType
        {
            Compliant,
            Aggressive,
            Fleeing
        }

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(500f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Suspicious_Person_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "Multiple reports of a suspicous person in the area.");
            CalloutMessage = "Suspicious Person Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[LOG]: JM Callouts Remastered - Suspicious Person callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remasterd", "~w~Suspicious Person", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.KeysConfig.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            suspect = new Ped(spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.IsValid();

            susBlip = suspect.AttachBlip();
            susBlip.Color = System.Drawing.Color.CornflowerBlue;
            susBlip.IsRouteEnabled = true;

            if (suspect.IsMale)
                malefemale = "sir";
            else
                malefemale = "ma'am";

            if (MainPlayer.IsMale)
                copGender = "Sir";
            else
                copGender = "Ma'am";

            counter = 0;

            // Randomly select a scenario
            scenario = (ScenarioType)new Random().Next(0, 3);

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect) suspect.Delete();
            if (susBlip) susBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {

                if (Game.IsKeyDown(Settings.KeysConfig.Dialog))
                {
                    counter++;
                    switch (scenario)
                    {
                        case ScenarioType.Compliant:
                            ProcessCompliantScenario();
                            break;
                        case ScenarioType.Aggressive:
                            ProcessAggressiveScenario();
                            break;
                        case ScenarioType.Fleeing:
                            ProcessFleeingScenario();
                            break;
                    }
                }
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.KeysConfig.EndCall))
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }
        }

        private void ProcessCompliantScenario()
        {
            if (counter == 1)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~You~w~: Police! Stop right there, " + malefemale + ". Please keep your hands visible.");
            }
            else if (counter == 2)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@world_human_cop_idles@male@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: Of course, officer. Is there a problem?");
            }
            else if (counter == 3)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~You~w~: We received reports of suspicious activity. Can you tell me what you're doing here?");
            }
            else if (counter == 4)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@world_human_cop_idles@male@idle_b"), "idle_b", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: I'm just waiting for a friend, that's all.");
            }
            else if (counter == 5)
            {
                Game.DisplaySubtitle("~b~You~w~: Thank you for your cooperation. You're free to go.");
                suspect.Tasks.Wander();
            }
            else if (counter == 6)
            {
                Game.DisplaySubtitle("END OF CONVERSATION!");
                End();
            }
        }

        private void ProcessAggressiveScenario()
        {
            if (counter == 1)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~You~w~: Police! Stop right there, " + malefemale + ". Don't move.");
            }
            else if (counter == 2)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: What the hell do you want?");
            }
            else if (counter == 3)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~You~w~: We have reports of suspicious activity. Identify yourself.");
            }
            else if (counter == 4)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: I'm not telling you anything!");
            }
            else if (counter == 5)
            {
                suspect.Tasks.FightAgainst(MainPlayer);
                Game.DisplaySubtitle("~y~Suspect~w~: You wanna go? Let's go!");
            }
            else if (counter == 6)
            {
                Game.DisplaySubtitle("END OF CONVERSATION!");
                End();
            }
        }

        private void ProcessFleeingScenario()
        {
            if (counter == 1)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~You~w~: Police! Stop right there, " + malefemale + ". Don't move.");
            }
            else if (counter == 2)
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: I didn't do anything, leave me alone!");
            }
            else if (counter == 3)
            {
                suspect.Tasks.ReactAndFlee(MainPlayer);
                Game.DisplaySubtitle("~y~Suspect~w~: I'm outta here!");
            }
            else if (counter == 4)
            {
                Game.DisplaySubtitle("END OF CONVERSATION!");
                End();
            }
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (susBlip) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Person", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "All units, return to patrol.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);


            base.End();

            Game.LogTrivial("[LOG]: JM Callouts Remastered - Suspicious Person is Code 4!");
        }
    }
}
