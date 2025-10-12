using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{


    [CalloutInterface("[JM Callouts] Purple Alert", CalloutProbability.Medium, "Reports of a missing person with disability", "Code 2", "LSPD")]


    public class PurpleAlert : Callout
    {

        private static Ped suspect;
        private static Blip blip;
        private static Vector3 spawnpoint;
        private static int counter;
        private static string malefemale;

        private enum PurpleAlertScenario
        {
            Cooperative,
            Confused,
            Hostile
        }
        private static PurpleAlertScenario scenario;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(1000f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("AMBERALERT JMCallouts_Purple_Alert_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "A family member reported missing.");
            CalloutMessage = "Amber Alert for Missing Person.";
            CalloutPosition = spawnpoint;

            var values = Enum.GetValues(typeof(PurpleAlertScenario));
            scenario = (PurpleAlertScenario)values.GetValue(new Random().Next(values.Length));

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("JM Callouts Remastered Log: Purple Alert callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Purple Alert", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            suspect = new Ped(spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.IsValid();

            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@lazlow@hi_dancefloor@"), "crowddance_hi_11_handup_laz", -1f, AnimationFlags.Loop);

            blip = suspect.AttachBlip();
            blip.Color = System.Drawing.Color.DarkTurquoise;
            blip.IsRouteEnabled = true;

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
            if (blip) blip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;

                    try
                    {
                        switch (scenario)
                        {
                            case PurpleAlertScenario.Cooperative:
                                if (counter == 1)
                                    Game.DisplaySubtitle("~b~Player~w~: Excuse me, " + malefemale + ". What's going on? Are you okay?");
                                if (counter == 2)
                                    Game.DisplaySubtitle("~o~Suspect~w~: Yes, I'm fine. My phone died and I couldn't call anyone.");
                                if (counter == 3)
                                    Game.DisplaySubtitle("~b~Player~w~: Your family was worried. Let's get you home.");
                                if (counter == 4)
                                    Game.DisplaySubtitle("~o~Suspect~w~: Thank you, Officer.");
                                if (counter == 5)
                                    Game.DisplaySubtitle("Conversation Ended. Call a Taxi or Uber");
                                break;

                            case PurpleAlertScenario.Confused:
                                if (counter == 1)
                                    Game.DisplaySubtitle("~b~Player~w~: Hello, " + malefemale + ". Are you lost?");
                                if (counter == 2)
                                    Game.DisplaySubtitle("~o~Suspect~w~: I... I'm not sure where I am. I was trying to get home.");
                                if (counter == 3)
                                    Game.DisplaySubtitle("~b~Player~w~: Your family reported you missing. Let's get you some help.");
                                if (counter == 4)
                                    Game.DisplaySubtitle("~o~Suspect~w~: Thank you. I got confused and couldn't find my way.");
                                if (counter == 5)
                                    Game.DisplaySubtitle("Conversation Ended. Assist the suspect.");
                                break;

                            case PurpleAlertScenario.Hostile:
                                if (counter == 1)
                                    Game.DisplaySubtitle("~b~Player~w~: Excuse me, " + malefemale + ". Can I talk to you?");
                                if (counter == 2)
                                    Game.DisplaySubtitle("~o~Suspect~w~: Leave me alone! I don't need help.");
                                if (counter == 3)
                                    Game.DisplaySubtitle("~b~Player~w~: Your family is worried. Please let me help.");
                                if (counter == 4)
                                    Game.DisplaySubtitle("~o~Suspect~w~: I said I'm fine! Go away!");
                                if (counter == 5)
                                    Game.DisplaySubtitle("Conversation Ended. Consider calling for backup.");
                                break;
                        }
                    }
                    catch(Exception error)
                    {
                        Game.LogTrivial("JM Callouts Remastered Error: " + error.StackTrace);
                        Game.LogTrivial("JM Callouts Remastered Error: " + error.Message);
                        LoggingManager.Log("JM Callouts Remastered Error: " + error.StackTrace);
                        LoggingManager.Log("JM Callouts Remastered Error: " + error.Message);
                    }
                }
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.HelpMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.HelpMessages = false;
                    return;
                }

                End();
            }

            if (Game.IsKeyDown(Settings.EndCall))
            {
                if (Settings.HelpMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Nice work, Officer!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.HelpMessages = false;
                    return;
                }
            }
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (blip) blip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Purple Alert", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            base.End();

            if (Settings.HelpMessages)
            {

                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Purple Alert is Code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.HelpMessages = false;
                return;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Purple Alert is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }
    }
}
