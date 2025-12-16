using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Trespassing On Private Property", CalloutProbability.Medium, "An individual spotted on private property", "Code 1", "LSPD")]

    public class TrespassingOnPrivateProperty : Callout
    {
        // General Variables //

        private static readonly string[] wepList = new string[] { "WEAPON_PISTOL", "WEAPON_MG", "WEAPON_BAT", "WEAPON_GOLFCLUB", "WEAPON_KNIFE", "WEAPON_HATCHET", "WEAPON_SWITCHBLADE", "WEAPON_COMBATPISTOL" };
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;
        private enum ScenarioType
        {
            Compliant,
            Aggressive,
            Fleeing,
            Armed
        }
        private static ScenarioType scenario;
        private static bool scenarioInitialized = false;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(-895.89f, -4.68f, 43.80f), // OCRP Postal 679
                new(980.39f, -627.39f, 59.24f), // OCRP Postal 430
                new(-350.56f, 513.67f, 120.64f), // OCRP Postal 549
                new(-1943.11f, 449.60f, 102.93f), // OCRP Postal 832
                new(-817.84f, 178.33f, 72.22f),
                new(-1039.47f, 314.27f, 66.88f),
                new(-802.71f, 423.11f, 91.58f),
                new(1643.42f, 4772.87f, 42.01f),
                new(-366.61f, 6207.90f, 31.57f),
                new(-368.03f, 6341.05f, 29.84f),
                new(1274.82251f, -1721.72473f, 54.65502f), // Lester The Molester's House 
                new(1414.40515f, -1479.8667f, 60.2580376f), // Near the Oil fields
                new(1266.172f, -703.6823f, 64.5484848f), // Mirror Park
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Trespassing_On_Private_Property_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "A business owner reported an individual trespassing on their property.");
            CalloutMessage = "Trespassing On Private Property Reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Trespassing On Private Property Callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On Private Property", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            var values = Enum.GetValues(typeof(ScenarioType));
            scenario = (ScenarioType)values.GetValue(new Random().Next(values.Length));
            scenarioInitialized = false;

            Suspect = new Ped(Spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            Suspect.IsValid();
            Suspect.Exists();

            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.Black;
            SuspectBlip.IsRouteEnabled = true;

            if (Suspect.IsMale)
                malefemale = "sir";
            else
                malefemale = "ma'am";

            counter = 0;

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

            if (!scenarioInitialized)
            {
                // Scenario-specific setup
                switch (scenario)
                {
                    case ScenarioType.Armed:
                        Suspect.Inventory.GiveNewWeapon(wepList[new Random().Next(wepList.Length)], 999, true);
                        break;
                    case ScenarioType.Fleeing:
                        // Optionally set up for fleeing
                        break;
                        // Add more as needed
                }
                scenarioInitialized = true;
            }

            if (MainPlayer.DistanceTo(Suspect) <= 10f)
            {

                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;

                    switch (scenario)
                    {
                        case ScenarioType.Compliant:
                            // Original dialogue, or make it more compliant
                            if (counter == 1)
                            {
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", can I talk to you for a moment?");
                            }
                            if (counter == 2)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~y~Suspect~w~: Sorry officer, I didn't realize I was trespassing.");
                            }
                            if (counter == 3)
                            {
                                Suspect.Tasks.Clear();
                                Game.DisplaySubtitle("~b~Player~w~: Please leave the property.");
                                GameFiber.Yield();
                                Suspect.Tasks.Wander();
                                Game.DisplayNotification("Suspect is leaving the property.");
                            }
                            break;

                        case ScenarioType.Aggressive:
                            if (counter == 1)
                            {
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", can I talk to you for a moment?");
                            }
                            if (counter == 2)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~y~Suspect~w~: Get lost, cop! I go where I want.");
                            }
                            if (counter == 3)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "rcmjosh1", "idle", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~b~Player~w~: You need to leave now.");
                            }
                            if (counter == 4)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~y~Suspect~w~: Make me, bitch!");
                                GameFiber.Yield();
                                Suspect.Tasks.FightAgainst(MainPlayer);
                            }
                            break;

                        case ScenarioType.Fleeing:
                            if (counter == 1)
                            {
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", can I talk to you for a moment?");
                            }
                            if (counter == 2)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~y~Suspect~w~: Oh no, I'm not going back to jail!");
                                GameFiber.Yield();
                                Suspect.Tasks.ReactAndFlee(MainPlayer);
                                Game.DisplayNotification("Suspect is fleeing!");
                            }
                            break;

                        case ScenarioType.Armed:
                            if (counter == 1)
                            {
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", can I talk to you for a moment?");
                            }
                            if (counter == 2)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~y~Suspect~w~: Stay back! I'm armed!");
                                GameFiber.Yield();
                                Suspect.Tasks.FightAgainst(MainPlayer);
                                Game.DisplayNotification("Suspect is armed and hostile!");
                            }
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

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Nice work, Officer!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
                End();
            }
        }

        public override void End()
        {
            base.End();
            if (Suspect.Exists()) Suspect.Dismiss();
            if (SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On Private Property", "~b~You~w~: Dispatch, We are ~g~Code 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Trespasing on Private Property is Code 4!");
            }
        }

    }
}
