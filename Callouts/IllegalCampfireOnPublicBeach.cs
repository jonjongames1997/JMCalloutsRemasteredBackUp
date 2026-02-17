using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Illegal Campfire On Public Beach", CalloutProbability.Medium, "An individual started a campfire on Vespucci Beach.", "Code 2", "POLICE/SHERIFF")]

    public class IllegalCampfireOnPublicBeach : Callout
    {

        // General Variables //
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                // Campfire Spawns at night //
                new(-1537.564f, -1214.748f, 1.887064f), /// Vespucci Beach ///
                new(-1420.77f, -1536.43f, 2.12f),
                new(-1463.18f, -1357.66f, 2.89f),
                new(-1490.16f, -1283.89f, 2.43f),
                new(-1571.04f, -1131.01f, 3.20f),
                new(-3078.07f, 532.86f, 2.36f),
                new(-2951.33f, 3.74f, 7.43f),
                new(-2868.12f, -28.59f, 5.34f),
                new(-2065.61f, -548.95f, 5.52f),
                new(-1955.56f, -658.09f, 6.51f),
                new(-1888.42f, -731.95f, 6.71f),
                new(-1871.27f, -771.81f, 6.07f),
                new(-1817.46f, -905.95f, 2.76f),
                new(-1329.29f, -1694.91f, 2.20f),
                new(-1241.34f, -1785.47f, 2.50f),
                new(1299.17f, 6610.68f, 2.13f), // Procorpio Beach/Blaine County
                new(-2609.83f, 3563.55f, 4.01f),
                new(-2320.80f, 4373.31f, 8.01f),
                new(-1731.23f, 4941.31f, 4.15f),
                new(-837.07f, 5903.42f, 5.11f),
                new(-345.28f, 6502.31f, 2.91f),
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 500f); // Blips the area of the callout //
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Illegal_Campfire_Crime", Spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Security reporting an individual starting a campfire on the beach. Suspect refused to put out the fire as requested by security.");
            CalloutMessage = "Illegal Campfire Reported"; // Brief description of the call //
            CalloutPosition = Spawnpoint; // Gives the position of where the callout is located at //

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Illegal Campfire On Public Beach callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Campfire On Public Beach", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            Suspect = new Ped(Spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            Suspect.Exists();
            Suspect.IsValid();

            JMCommonLib.PlayPedAnimation(Suspect, "amb@world_human_strip_watch_stand@male_c@base", "base", -1f, AnimationFlags.Loop);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.Chocolate;
            SuspectBlip.IsRouteEnabled = true;
            SuspectBlip.Exists();

            if (Suspect.IsMale)
                malefemale = "sir";
            else
                malefemale = "ma'am";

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
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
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
                            Game.DisplaySubtitle("~b~Player~w~: Good evening " + malefemale + ", May I speak with you for a moment?");
                        }
                        if (counter == 2)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Good evening to you as well officer. What seems to be the problem?");
                        }
                        if (counter == 3)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Are you aware of the City Wide Ban on campfires on public beaches?");
                        }
                        if (counter == 4)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: No, officer. Is there really a ban on campfires on beaches?");
                        }
                        if (counter == 5)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Yes there is. The city said there is a a heat wave that's in effect until further notice and it's a high risk of causing wild fires.");
                        }
                        if (counter == 6)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: RISK OF WILDFI.... That's asinine! This is sand. Are they mentally retarded? They need to go back to science class.");
                        }
                        if (counter == 7)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: " + malefemale + ", I'm gonna ask you to put out the fire and leave or I'll place you under arrest for failure to comply with a lawful order.");
                        }
                        if (counter == 8)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Fuck you, Dick Tickler! I'll do my campfires any time anywhere I want. It's my right as a US Citizen.");
                        }
                        if (counter == 9)
                        {
                            Game.DisplaySubtitle("Conversation has ended!");
                            Game.DisplaySubtitle("Arrest the suspect, Officer.");
                            Suspect.Tasks.ReactAndFlee(Suspect);
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JMCallouts [ERROR]: An error has been detected! Error: " + ex.StackTrace);
                        Game.LogTrivial("JMCallouts [ERROR]: An error has been detected! Error: " + ex.Message);
                        LoggingManager.Log("JMCallouts [ERROR]: An error has been detected! Error: " +  ex.StackTrace);
                        LoggingManager.Log("JMCallouts [ERROR]: An error has been detected! Error: " +  ex.Message);
                    }
                }
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.MissionMessages = false;
                }
                End();
            }

            if(Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }
        }

        public override void End()
        {
            base.End();
            if (Suspect != null && Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Campfire On Public Beach", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect is in custody!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Illegal Campfire On Public Beach is Code 4!");
            }
        }
    }
}
