using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Soliciting", CalloutProbability.Medium, "An individual soliciting", "Code 2", "LEO")]

    public class Soliciting : Callout
    {

        // General Variables //
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;
        private static LHandle pursuit;
        private static bool isPursuitEnabled = false;
        private enum ScenarioType { Flee, Cooperative, Aggressive }
        private static ScenarioType scenario;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(-330.96f, 6081.46f, 31.45f), // Ammunation Near Paleto PD
                new(-113.23f, 6469.90f, 31.63f), // Paleto Bank
                new(-57.16f, 6522.26f, 31.49f), // Willie's Grocery Store
                new(-1251.52f, -1453.30f, 4.35f),
                new(-1014.72f, -1366.83f, 5.55f),
                new(-1181.91f, -884.12f, 13.78f),
                new(-32.71f, -145.04f, 57.09f),
                new(243.80f, -42.57f, 69.90f), 
                new(1162.14868f, -327.073822f, 69.21683f), // LTD Gas Station in Mirror Park
                new(-3162.8623f, 1058.80139f, 20.853281f), // Surbabn in Chumash
                new(-2542.202f, 2317.575f, 33.2156944f), // Ron Station near Fort Zancudo / Off of G.O.H./On Route 68
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Soliciting_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "An individual is asking people for money and harassing them.");
            CalloutMessage = "An Individual asking people for money.";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Soliciting Callout accaepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Soliciting", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            else
            {
                Settings.ConsoleCommandHelp = false;
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            Suspect.Tasks.PlayAnimation(new AnimationDictionary("timetable@tracy@ig_5@idle_a"), "idle_a", 1f, AnimationFlags.Loop);

            Suspect = new Ped(Spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            Suspect.IsValid();
            Suspect.Exists();

            Random rand = new Random();
            scenario = (ScenarioType)rand.Next(0, 3);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.Indigo;
            SuspectBlip.IsRouteEnabled = true;
            SuspectBlip.Exists();

            if (Suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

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

            if (MainPlayer.DistanceTo(Suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;

                    switch (scenario)
                    {
                        case ScenarioType.Flee:
                            if (counter == 1)
                            {
                                NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Suspect, MainPlayer, -1f);
                                Game.DisplaySubtitle("~b~Player~w~: Excuse me, " + malefemale + ". Can you stop and talk to me please?");
                            }
                            if (counter == 2)
                            {
                                Game.DisplaySubtitle("~y~Suspect:~w~ Oh, Shit!! The po po is here!");
                                Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@team_idles@male_a"), "idle", -1f, AnimationFlags.Loop);
                            }
                            if (counter == 3)
                            {
                                Game.DisplaySubtitle("Conversation ended!");
                                Suspect.Tasks.ReactAndFlee(Suspect);
                                pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
                                LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, Suspect);
                                LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
                                isPursuitEnabled = true;
                            }
                            break;

                        case ScenarioType.Cooperative:
                            if (counter == 1)
                            {
                                NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Suspect, MainPlayer, -1f);
                                Game.DisplaySubtitle("~b~Player~w~: Excuse me, " + malefemale + ". You need to leave. Soliciting is against the law.");
                            }
                            if (counter == 2)
                            {
                                Game.DisplaySubtitle("~y~Suspect:~w~ Sorry officer, I won't do it again. I'll leave now.");
                                Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_cop_idles@male@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                            }
                            if (counter == 3)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: Thank you for cooperating. Move along.");
                                Suspect.Tasks.Wander();
                                End();
                            }
                            break;

                        case ScenarioType.Aggressive:
                            if (counter == 1)
                            {
                                NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Suspect, MainPlayer, -1f);
                                Game.DisplaySubtitle("~b~Player~w~: Excuse me, " + malefemale + ". Can you stop and talk to me please?");
                            }
                            if (counter == 2)
                            {
                                Game.DisplaySubtitle("~y~Suspect:~w~ Mind your own business!");
                                Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@mp_player_intcelebrationmale@finger"), "finger", -1f, AnimationFlags.Loop);
                            }
                            if (counter == 3)
                            {
                                Game.DisplaySubtitle("~y~Suspect:~w~ You want trouble? I'll give you trouble!");
                                Suspect.PlayAmbientSpeech("WON_DISPUTE_01", false);
                                Suspect.Tasks.FightAgainst(MainPlayer);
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

            if (Game.IsKeyDown(Settings.EndCall))
            {
                End();
            }
        }

        public override void End()
        {
            base.End();
            if (Suspect.Exists()) Suspect.Dismiss();
            if (SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Soliciting", "~b~You~w~: We are ~g~Code 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Situation dealt with. Return to patrol!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Soliciting is Code 4!");
                LoggingManager.Log("JM Callouts Remastered - Soliciting is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }

    }
}
