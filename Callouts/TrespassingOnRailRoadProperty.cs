using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Trespassing On Railroad Property", CalloutProbability.Medium, "A citizen trespassing on Railroad Property", "Code 1", "LSPD")]

    public class TrespassingOnRailRoadProperty : Callout
    {


        // General Variables //
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;

        private enum ScenarioType
        {
            Paranoid,
            FilmingTrains,
            Homeless,
            Aggressive
        }

        private static ScenarioType scenario;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(452.94f, -1648.89f, 29.97f), // Next to Davis Sheriff
                new(1743.83f, 3464.93f, 38.50f), // Railroad tracks on Panarama Dr/Sandy Shores Welcome sign
                new(2609.09f, 1699.36f, 26.83f), // Near power station near Sandy Shores/Davis Quartz
                new(2744.25f, 3888.97f, 43.94f), // See screenshot for location 
                new(153.24f, -2070.53f, 17.99f),
                new(222.25f, -2401.46f, 8.10f),
                new(221.80f, -2542.75f, 6.20f),
                new(2648.33f, 2980.72f, 40.65f),
                new(2852.87f, 4401.80f, 49.24f),
                new(2903.36f, 4832.92f, 63.04f),
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 1000f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Trespassing_On_Railroad_Property_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "A citizen reporting a suspicious person on the railroad tracks.");
            CalloutMessage = "Trespassing On Railroad Reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Trespassing On Railroad Property callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On Railroad Property", "~b~Dispatch~w~: Suspect Spotted. Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            else
            {
                Settings.ConsoleCommandHelp = false;
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_1_Response_Audio");

            Suspect = new Ped(Spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            Suspect.IsValid();
            Suspect.Exists();

            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.CadetBlue;
            SuspectBlip.IsRouteEnabled = true;
            SuspectBlip.Scale = 0.75f;

            if (Suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            // Randomly select a scenario
            Array values = Enum.GetValues(typeof(ScenarioType));
            Random rand = new Random();
            scenario = (ScenarioType)values.GetValue(rand.Next(values.Length));

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip.Exists()) SuspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (MainPlayer.DistanceTo(Suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;
                    switch (scenario)
                    {
                        case ScenarioType.Paranoid:
                            HandleParanoidScenario();
                            break;
                        case ScenarioType.FilmingTrains:
                            HandleFilmingTrainsScenario();
                            break;
                        case ScenarioType.Homeless:
                            HandleHomelessScenario();
                            break;
                        case ScenarioType.Aggressive:
                            HandleAggressiveScenario();
                            break;
                    }
                }
            }

            if (MainPlayer.IsDead)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }

            if(Game.IsKeyDown(Settings.EndCall))
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Nice work, Officer!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                End();
            }
        }

        private void HandleParanoidScenario()
        {
            if (counter == 1)
            {
                Suspect.Face(MainPlayer);
                Game.DisplaySubtitle("~b~Player~w~: Hello there " + malefemale + ". Can I speak to you for a moment?");
            }
            else if (counter == 2)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: ALIENS! ALIENS! They're here! RUN FOR YOUR LIVES!");
            }
            else if (counter == 3)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~Player~w~: " + malefemale + ", Calm down for me please.");
            }
            else if (counter == 4)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: Oh, I thought you were an alien. Sorry, Officer. What's up? Want to smoke some crack? Smoke some weed?");
            }
            else if (counter == 5)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~Player~w~: Did you do any illegal drugs that I should know about? and why are you on railroad property?");
            }
            else if (counter == 6)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: Yeah, drugs are the 2nd best medicine cause laughter is the #1 best medicine. I'm trying to record some videos of the trains coming through. Why?");
            }
            else if (counter == 7)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~Player~w~: Well " + malefemale + ", that's fine but you can't be on the tracks cause people have been comitting suicide by train almost every year. As long as you're on the other side of the crossing, that's fine. Can I see some identification from you if it's in your possession?");
            }
            else if (counter == 8)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: What's a identification again?");
            }
            else if (counter == 9)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~Player~w~: " + malefemale + ", you're under arrest.");
            }
            else if (counter == 10)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: I'm not going back to prison to drop the soap!");
            }
            else if (counter == 11)
            {
                Game.DisplaySubtitle("Conversation ended.");
                Suspect.Tasks.FightAgainst(MainPlayer);
                Suspect.Inventory.GiveNewWeapon("WEAPON_KNIFE", 500, true);
            }
        }

        private void HandleFilmingTrainsScenario()
        {
            if (counter == 1)
            {
                Suspect.Face(MainPlayer);
                Game.DisplaySubtitle("~b~Player~w~: Excuse me " + malefemale + ", can I ask what you're doing here?");
            }
            else if (counter == 2)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: Oh hey, Officer! I'm just filming trains for my YouTube channel.");
            }
            else if (counter == 3)
            {
                Game.DisplaySubtitle("~b~Player~w~: You know it's dangerous to be on the tracks, right?");
            }
            else if (counter == 4)
            {
                Game.DisplaySubtitle("~y~Suspect~w~: Yeah, but I always watch out! I promise I won't get in the way.");
            }
            else if (counter == 5)
            {
                Game.DisplaySubtitle("~b~Player~w~: Please move to a safe area. Can I see your ID?");
            }
            else if (counter == 6)
            {
                Game.DisplaySubtitle("~y~Suspect~w~: Sure, here you go.");
            }
            else if (counter == 7)
            {
                Game.DisplaySubtitle("~b~Player~w~: Thank you. You're free to go, but stay off the tracks.");
            }
        }

        private void HandleHomelessScenario()
        {
            if (counter == 1)
            {
                Suspect.Face(MainPlayer);
                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", are you alright?");
            }
            else if (counter == 2)
            {
                Game.DisplaySubtitle("~y~Suspect~w~: I'm just looking for a place to sleep, Officer. I didn't mean any harm.");
            }
            else if (counter == 3)
            {
                Game.DisplaySubtitle("~b~Player~w~: It's not safe here. There are shelters nearby. Can I help you get there?");
            }
            else if (counter == 4)
            {
                Game.DisplaySubtitle("~y~Suspect~w~: That would be nice, thank you.");
            }
            else if (counter == 5)
            {
                Game.DisplaySubtitle("~b~Player~w~: Let's get you some help.");
            }
        }

        private void HandleAggressiveScenario()
        {
            if (counter == 1)
            {
                Suspect.Face(MainPlayer);
                Game.DisplaySubtitle("~b~Player~w~: Excuse me " + malefemale + ", you can't be here.");
            }
            else if (counter == 2)
            {
                Game.DisplaySubtitle("~y~Suspect~w~: Mind your own business, cop!");
            }
            else if (counter == 3)
            {
                Game.DisplaySubtitle("~b~Player~w~: I'm going to have to ask you to leave the tracks.");
            }
            else if (counter == 4)
            {
                Game.DisplaySubtitle("~y~Suspect~w~: Make me!");
            }
            else if (counter == 5)
            {
                Game.DisplaySubtitle("~b~Player~w~: Last warning.");
            }
            else if (counter == 6)
            {
                Game.DisplaySubtitle("~y~Suspect~w~: You're not taking me in!");
                Suspect.Tasks.FightAgainst(MainPlayer);
                Suspect.Inventory.GiveNewWeapon("WEAPON_BAT", 1, true);
            }
        }

        public override void End()
        {
            base.End();
            if (Suspect.Exists()) Suspect.Dismiss();
            if (SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On Railroad Property", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            Game.LogTrivial("JM Callouts Remastered - Trespassing On Railroad Property is Code 4!");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "All units return to patrol", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
        }

    }
}
