using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Illegal Campfire On Public Beach", CalloutProbability.Medium, "An individual started a campfire on Vespucci Beach.", "Code 2", "POLICE/SHERIFF")]
    
    public class IllegalCampfireOnPublicBeach : Callout
    {
        private enum CalloutOutcome { Comply, NotComplying, Fleeing, Resisting, Shootout }

        // General Variables //
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;
        private static CalloutOutcome outcome;
        private static bool outcomeTriggered;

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
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 500f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Illegal_Campfire_Crime", Spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Security reporting an individual starting a campfire on the beach. Suspect refused to put out the fire as requested by security.");
            CalloutMessage = "Illegal Campfire Reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Illegal Campfire On Public Beach callout accepted!");
            }

            outcome = (CalloutOutcome)new Random().Next(0, 5);
            outcomeTriggered = false;

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Campfire On Public Beach", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            if (outcome == CalloutOutcome.Shootout)
            {
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Campfire On Public Beach", "~r~Warning~w~: Intel suggests the suspect may be armed. ~r~Approach with caution~w~.");
            }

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

            malefemale = Suspect.IsMale ? "sir" : "ma'am";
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
                        HandleDialogue();
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JMCallouts [ERROR]: An error has been detected! Error: " + ex.StackTrace);
                        Game.LogTrivial("JMCallouts [ERROR]: An error has been detected! Error: " + ex.Message);
                        LoggingManager.Log("JMCallouts [ERROR]: An error has been detected! Error: " + ex.StackTrace);
                        LoggingManager.Log("JMCallouts [ERROR]: An error has been detected! Error: " + ex.Message);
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

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }
        }

        private static void HandleDialogue()
        {
            
            if (counter == 1)
            {
                JMCommonLib.TurnPedToPlayer(Suspect);
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~Player~w~: Good evening, " + malefemale + ". Mind if I have a word with you?");
            }
            else if (counter == 2)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: Evening, officer. Something wrong?");
            }
            else if (counter == 3)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~Player~w~: Are you aware there's a city-wide ban on campfires on public beaches? There's an active heat wave and fire risk in the area.");
            }
            else if (counter == 4)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~y~Suspect~w~: A ban? Nobody told me about any ban.");
            }
            else if (counter == 5)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~Player~w~: It went into effect last week. " + malefemale + ", I'm going to need you to extinguish that fire and clear the area immediately.");
            }

            // --- Branched outcome dialogue (counters 6+) ---
            else if (counter == 6)
            {
                TriggerOutcomeDialogueA();
            }
            else if (counter == 7)
            {
                TriggerOutcomeDialogueB();
            }
            else if (counter >= 8 && !outcomeTriggered)
            {
                TriggerOutcomeAction();
            }
        }

        private static void TriggerOutcomeDialogueA()
        {
            switch (outcome)
            {
                case CalloutOutcome.Comply:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: You know what, you're right officer. I had no idea. I'll put it out right now, I'm sorry for the trouble.");
                    break;

                case CalloutOutcome.NotComplying:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: I'm not putting out anything. This is a public beach, I have every right to be here.");
                    break;

                case CalloutOutcome.Fleeing:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Look... I don't really want any trouble with the law. I just wanted to enjoy the beach tonight.");
                    break;

                case CalloutOutcome.Resisting:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: I'm not going anywhere! You got a serious problem, you know that?");
                    break;

                case CalloutOutcome.Shootout:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Back the hell up, cop. You really don't want to push me right now.");
                    break;
            }
        }

        private static void TriggerOutcomeDialogueB()
        {
            switch (outcome)
            {
                case CalloutOutcome.Comply:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Fire's out. I'll pack my things and head home. Again, I'm real sorry about this, officer.");
                    break;

                case CalloutOutcome.NotComplying:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: You can stand there all night. I'm not moving. Do what you gotta do.");
                    break;

                case CalloutOutcome.Fleeing:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Actually... you know what? I think I'm gonna just... go.");
                    break;

                case CalloutOutcome.Resisting:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Get out of my face before I make you! Touch me and I'll drop you right here!");
                    break;

                case CalloutOutcome.Shootout:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: I said ~r~BACK OFF~w~! Last warning, pig!");
                    break;
            }
        }

        private static void TriggerOutcomeAction()
        {
            outcomeTriggered = true;

            switch (outcome)
            {
                case CalloutOutcome.Comply:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~g~Suspect~w~ is cooperating. You may release them or issue a citation. ~w~Press ~y~End~w~ to clear the scene.");
                    SuspectBlip.Color = System.Drawing.Color.Green;
                    SuspectBlip.IsRouteEnabled = false;
                    break;

                case CalloutOutcome.NotComplying:
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~o Suspect is refusing to comply with a lawful order~w~. ~w~Place the suspect under ~r~arrest~w~.");
                    SuspectBlip.Color = System.Drawing.Color.Orange;
                    break;

                case CalloutOutcome.Fleeing:
                    Game.DisplaySubtitle("~y~Suspect is attempting to flee~w~! ~w~Do not let them escape!");
                    Suspect.Tasks.ReactAndFlee(MainPlayer);
                    SuspectBlip.Color = System.Drawing.Color.Yellow;
                    break;

                case CalloutOutcome.Resisting:
                    Game.DisplaySubtitle("~o~Suspect is resisting~w~! ~w~Subdue and place the suspect under ~r~arrest~w~.");
                    Suspect.Tasks.FightAgainst(MainPlayer);
                    SuspectBlip.Color = System.Drawing.Color.Red;
                    break;

                case CalloutOutcome.Shootout:
                    Game.DisplaySubtitle("~r~SHOTS FIRED! SHOTS FIRED!~w~ Suspect is armed and dangerous!");
                    Suspect.Inventory.GiveNewWeapon("WEAPON_PISTOL", 200, true);
                    Suspect.Tasks.FightAgainst(MainPlayer);
                    SuspectBlip.Color = System.Drawing.Color.Red;
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_ShotsFired");
                    PolicingRedefined.API.BackupDispatchAPI.RequestPanicBackup();
                    break;
            }
        }

        public override void End()
        {
            base.End();

            if (Suspect != null && Suspect.Exists())
            {
                if (outcome == CalloutOutcome.Comply)
                    Suspect.Dismiss();
                else
                    Suspect.Dismiss();
            }

            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Campfire On Public Beach", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect is in custody!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Illegal Campfire On Public Beach is Code 4!");
            }
        }
    }
}
