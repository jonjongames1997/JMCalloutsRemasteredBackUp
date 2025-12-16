using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Trespassing On Construction Property", CalloutProbability.Medium, "A individual trespassing on construction property", "Code 1", "LSPD")]

    public class TrespassingOnConstructionProperty : Callout
    {
        // General Variables //
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static string malefemale;
        private static int counter;
        private static int scenarioType; // 1 = Flee, 2 = Compliant, 3 = Aggressive

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(7.788585f, -394.9392f, 39.41744f), // Construction site next the Freeway
                new(-129.83f, -1041.61f, 27.27f), // Across from Simeon's Dealership
                new(-2349.65f, 3997.07f, 26.90f), // On the G.O.H near Route 68
                new(-452.89f, -541.51f, 25.13f),
                new(-59.43f, -546.32f, 31.59f),
                new(55.14f, -710.83f, 30.84f),
                new(1093.11f, 2238.07f, 45.38f),
                new(-191.15f, 1857.57f, 198.27f),
                new(1622.69f, 3573.09f, 35.15f), // Sandy Motel Construction Site - Santos Mods Map
                new(1511.56f, 3564.49f, 38.73f), // Sandy Motel Construction Site - Santos Mods Map
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Trespassing_On_Construction_Property_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "A citizen reporting a trespasser on construction property.");
            CalloutMessage = "Trespassing on Construction Property Reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remasteed Log]: Trespassing On Construction Property Callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On Construction Property", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_1_Response_Audio");

            Suspect = new Ped(Spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            Suspect.IsValid();

            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.Beige;
            SuspectBlip.IsRouteEnabled = true;

            if (Suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            scenarioType = new Random().Next(1, 4); // 1 to 3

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

                    switch (scenarioType)
                    {
                        case 1: // Suspect flees immediately
                            if (counter == 1)
                            {
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Excuse me, " + malefemale + ". Can you come talk to me for a minute?");
                            }
                            if(counter == 2)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: I'm not talking to you!");
                                Suspect.Tasks.ReactAndFlee(Suspect);
                            }
                            break;

                        case 2: // Suspect is compliant
                            if (counter == 1)
                            {
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Excuse me, " + malefemale + ". Can you come talk to me for a minute?");
                            }
                            if (counter == 2)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~y~Suspect~w~: Sure, officer. Is there a problem?");
                            }
                            if (counter == 3)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "rcmjosh1", "idle", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~b~Player~w~: You can't be on construction property. Are you an employee?");
                            }
                            if (counter == 4)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~y~Suspect~w~: Yes, here's my ID.");
                            }
                            if (counter == 5)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "rcmjosh1", "idle", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~b~Player~w~: Thank you, " + malefemale + ". Standby.");
                            }
                            if (counter == 6)
                            {
                                if (Settings.HelpMessages)
                                {
                                    Game.DisplayHelp("Run the suspect's name then deal the situation you see fit.");
                                }
                            }
                            break;

                        case 3: // Suspect becomes aggressive
                            if (counter == 1)
                            {
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Excuse me, " + malefemale + ". Can you come talk to me for a minute?");
                            }
                            if (counter == 2)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~y~Suspect~w~: Get lost! I don't have to talk to you.");
                            }
                            if (counter == 3)
                            {
                                JMCommonLib.PlayPedAnimation(Suspect, "rcmjosh1", "idle", -1, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~b~Player~w~: " + malefemale + ", I need you to cooperate.");
                            }
                            if (counter == 4)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: Make me!");
                                Suspect.Tasks.FightAgainst(MainPlayer);
                            }
                            break;
                    }
                }

                if (MainPlayer.IsDead)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }

                if(Game.IsKeyDown(System.Windows.Forms.Keys.End))
                {
                    End();
                }
            }
        }
        

        public override void End()
        {
            base.End();
            if (Suspect.Exists()) Suspect.Dismiss();
            if (SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On Construction Property", "~b~You~w~: We are ~g~Code 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Situation under control!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }
            else
            {
                Settings.MissionMessages = false; // No big messages will be shown //
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Trespassing on Construction Property is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false; // No debug messages will be logged in the RAGE Plugin Hook Log or JMCalloutsRemastered Log //
            }
        }
    }
}
