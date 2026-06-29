using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] 9-1-1 Hang Up", CalloutProbability.Medium, "An individual hung up on 911.", "Code 2", "LSPD")]

    public class _911HangUp : Callout
    {

        // General Variables //
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static readonly string malefemale;
        private static int counter;
        private static Vehicle copCar;
        private static readonly string[] pedModels = new string[] { "s_m_y_cop_01", "s_m_y_sheriff_01", "s_m_y_hwaycop_01", "s_m_y_swat_01" };
        private static Ped theCop;
        private static readonly string[] copCarModels = new string[] { "POLICE", "POLICE2", "POLICE3", "SHERIFF", "SHERIFF2", "POLICE4", "FBI", "FBI2", "AMBULANCE", "FIRETRUK", "POLICEB", "PBUS", "PRANGER", "POLICET", "RIOT", "RIOT2", "LGUARD", "POLICEOLD1", "POLICEOLD2", "POLICET3", "POLIMPALER5", "POLIMAPLER6", "POLGAUNTLET", "POLICE5", "poldominator10", "poldorado", "polgreenwood", "polimpaler5", "polimpaler6", "polcaracara", "polcoquette4", "polfaction2", "polterminus" };

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(1082.087f, -346.2961f, 67.1872f), // Mirror Park near Horny's //
                new(-1294.99f, -1316.46f, 4.69f), // OCRP Postal 305/Vespucci Beach //
                new(-1281.43f, -1139.24f, 6.47f), // Bean Machine in Vespucci Beach
                new(-1335.80f, -929.51f, 11.75f), // Motel Near Rob's Liquors
                new(-232.05f, -2055.64f, 27.62f), // Maze Bank Arena Parking 
                new(139.11f, -1635.78f, 29.30f), // Near Ron Station on Davis Ave
                new(130.16f, -1737.21f, 30.11f), // Train Station next to Davis Mall
                new(-1324.74f, -397.55f, 35.83f), // Ammunation in Morningwood 
                new(332.11f, 180.63f, 103.11f), // Oriental Theatre on Vinewood Blvd.
                new(344.79f, -191.55f, 57.23f), // OCRP Postal 582
                new(757.17f, -229.23f, 66.11f), // The park near Cab Depot
                new(1316.90f, -1666.68f, 51.24f), // OCRP Postal 184
                new(947.70f, -2112.82f, 30.56f), // Meat Factory Near Mirror Park
                new(1072.90f, -3066.06f, 5.58f), // The docks 
                new(501.06f, -3015.24f, 5.72f), // OCRP Postal 28
                new(181.76f, -2996.86f, 5.42f), // OCRP postal 23
                new(-169.38f, -2615.76f, 5.68f), // The Ports
                new(-993.00f, -2130.90f, 10.20f), // Near LSIA
                new(-1049.26f, -1622.02f, 3.96f), // Vespucci Beach/OCRP Postal 321
                new(-1038.28f, -1133.90f, 1.83f), // Vespucci Canals
                new(-1367.36f, -658.04f, 27.53f), // OCRP Postal 628
                new(-3224.25f, 1080.55f, 10.52f), // Chumash/G.O.H.
                new(-448.69f, 118.38f, 64.22f), // OCRP Postal 527
                new(-9.04f, -285.22f, 46.86f), // OCRP Postal 540
                new(470.14f, 270.12f, 102.73f), // Clinton Ave Hotel
                new(267.27f, 2604.40f, 44.83f), // Route 68
                new(12.80f, 3686.28f, 39.65f), // Stab City
                new(-255.89f, 6248.51f, 31.49f), // Paleto Bay
                new(3319.07f, 5175.83f, 18.42f), // Catfish View
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A civilian called 9-1-1 then immediately hung up. Deal with this, Officer.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_911_HangUp_01", Spawnpoint);
            CalloutMessage = "9-1-1 Hangup"; // Brief description of callout //
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: 9-1-1 Hang Up callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~9-1-1 Hang Up", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", Spawnpoint);

            Suspect = new Ped(Spawnpoint);
            Suspect.IsPersistent = true;
            Suspect.BlockPermanentEvents = true;
            Suspect.IsValid();
            Suspect.Exists(); // Checks whether the Ped exists in the game world //

            SuspectBlip = Suspect.AttachBlip();
            Suspect.Tasks.PutHandsUp(500, MainPlayer);
            SuspectBlip.Color = System.Drawing.Color.Yellow;
            SuspectBlip.IsRouteEnabled = true;

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (Suspect != null && Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~9-1-1 Hangup", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (MainPlayer.DistanceTo(Suspect) <= 10f)
            {

                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;

                    try
                    {
                        if (counter == 1)
                        {
                            JMCommonLib.TurnPedToPlayer(Suspect);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: Excuse me, Citizen, Can I speak to you for a moment?");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if (counter == 2)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: Of course, Officer. What's going on?");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if (counter == 3)
                        {
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: We received a call from your cell phone ping. Did you call 9-1-1?");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if (counter == 4)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: No I didn't call 9-1-1, what made you think that?");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if (counter == 5)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: We received a 9-1-1 call from your phone, but it was disconnected. Are you sure you didn't call?");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if (counter == 6)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: I didn't call 9-1-1, I don't know why you would think that.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if (counter == 7)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: Well, we have to check it out. Can I see your ID?");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if (counter == 8)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: Sure, here it is. Is that all?");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 9)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: Yes, thank you. Just stand by for me, please.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 10)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: No problem, Officer. I'll be right here.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 11)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: Thank you for your cooperation.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 12)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: If you didn't call 9-1-1, then why did we receive a call from your phone?");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 13)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: I don't know, maybe it was a mistake or a pocket dial.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 14)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: Alright, well, if you didn't call 9-1-1, then we have to let you go. But please be careful with your phone.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 15)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: I will, Officer. Thank you for checking.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 16)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: No problem, have a good day.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 17)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: You too, Officer. Take care.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 18)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: If you have any further questions, feel free to call us back.");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                        if(counter == 19)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: I will, thank you. Goodbye.");
                            }
                        }
                        if(counter == 20)
                        {
                            Suspect.Tasks.Wander();
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("Conversation Ended");
                            }
                            else
                            {
                                Settings.isSubtitlesEnabled = false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JMCallouts [LOG]: Error found in 9-1-1 Hangup callout: " + ex.Message);
                        Game.LogTrivial("JMCallouts [LOG]: Stacktrace Error: " + ex.StackTrace);
                        LoggingManager.Log("JMCallouts [LOG]: Error found in 9-1-1 Hangup callout: " + ex.Message);
                        LoggingManager.Log("JMCallouts [LOG]: Error found in 9-1-1 Hangup callout: " + ex.StackTrace);
                    }
                }
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Mission Failed", "You'll get 'em next time", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    MissionMessages = false;
                }

                if (Settings.EnableDebugLogging)
                {
                    LoggingManager.Log("JM Callouts Remastered [LOG]: 9-1-1 Hang Up callout failed due to player death or call end key pressed.");
                }
                else
                {
                    Settings.EnableDebugLogging = false;
                }

                End();
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }

            if (Settings.EndCalloutAutomatically)
            {
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~w~9-1-1 Hanng Up", "~y~Callout Ended Automatically.");
                End();
            }
            else
            {
                Settings.EndCalloutAutomatically = false;
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("Callout Ended Automatically. Callout: 9-1-1 Hang Up by JM Modifications");
                }
                else
                {
                    Settings.EnableDebugLogging = false;
                }
            }
        }

        public override void End()
        {
            if (Suspect != null && Suspect.Exists()) Suspect.Dismiss();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~9-1-1 Hang Up", "~b~You~w~: Dispatch, we are ~g~Code 4~w~! Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("Code 4", "No further assistance needed.", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                LoggingManager.Log("JM Callouts Remastered [LOG]: 9-1-1 Hang Up callout ended successfully.");

                Game.LogTrivial("JM Callouts Remastered [LOG]: 911 Hang Up is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            base.End();
        }
    }
}
