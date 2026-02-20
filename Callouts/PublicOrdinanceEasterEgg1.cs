using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Public Ordinance - Streamer Easter Egg 1", CalloutProbability.Medium, "Twitch streamer rage disturbance", "CODE 2", "LEO")]

    public class PublicOrdinanceEasterEgg1 : Callout
    {


        // General Variables //
        private static readonly string[] pedList = new string[] { "a_m_m_afriamer_01", "u_m_y_antonb", "g_m_y_ballaeast_01", "g_m_y_ballaorig_01", "ig_ballasog", "g_m_y_ballasout_01", "a_m_m_beach_01", "s_m_m_bouncer_01" };
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static string malefemale;
        private static string copgender;
        private static int counter;
        private static OutcomeType outcome;
        private enum OutcomeType
        {
            SuspectComplies,
            SuspectRuns,
            SuspectAttacks
        }
        private static LHandle pursuit;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(-1156.54f, -1517.99f, 10.63f), // Debra's Apartment
                new(1977.52f, 3819.61f, 33.45f), // Trevor's Trailer
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A person being very loud.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Public_Ordinance_Easter_Egg_1_Audio_1");
            CalloutMessage = "Public Ordinance Reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Public Ordinance Easter Egg 1 callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Public Ordinance Easter Egg 1", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            else
            {
                Settings.ConsoleCommandHelp = false;
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            Suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], Spawnpoint, 0f)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };

            JMCommonLib.PlayPedAnimation(Suspect, "oddjobs@assassinate@vice@hooker", "argue_a", -1f, AnimationFlags.Loop);

            var rand = new Random();
            outcome = (OutcomeType)rand.Next(0, 3);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.Red;
            SuspectBlip.Alpha = 0.45f;
            SuspectBlip.IsRouteEnabled = true;

            if (Suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (MainPlayer.IsMale)
                copgender = "Sir";
            else
                copgender = "Ma'am";

            counter = 0;


            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if(Suspect != null && Suspect.Exists()) Suspect.Delete();
            if(SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();


            if(MainPlayer.DistanceTo(Suspect) <= 10f)
            {
                if (Settings.ConsoleCommandHelp)
                {
                    Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.");
                }

                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;

                    if(counter == 1)
                    {
                        JMCommonLib.TurnPedToPlayer(Suspect);
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: Police Department. What's going on, " + malefemale + "?. We've gotten a call from your neighbor that you were being too loud and you were breaking your game controllers.");
                    }
                    if(counter == 2)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                        LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("suspect01");
                        Game.DisplaySubtitle("~r~Suspect~w~: Bro, I was only playing my video game on my Playbox Console online.");
                    }
                    if(counter == 3)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: Ok. You just need to calm down. It's only a game. Wait a minute, Are you FlightReacts?");
                    }
                    if(counter == 4)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                        LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("suspect02");
                        Game.DisplaySubtitle("~r~Suspect~w~: Yes, " + copgender + ". I'm also known as DemonReacts, LReacts, I scored 6 like a touchdown, bitch Reacts, IQReacts, etc. You know what I'm saying.");
                    }
                    if(counter == 5)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: I need you to calm down and relax. Try not to piss off your neighbors, Ok.");
                    }
                    if(counter == 6)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                        LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("suspect03");
                        Game.DisplaySubtitle("~r~Suspect~w~: Yes, " + copgender + ". I do apologize about this. Gamer rage gets the best of me.");
                    }
                    if (counter == 7)
                    {
                        switch (outcome)
                        {
                            case OutcomeType.SuspectComplies:
                                Suspect.Tasks.PutHandsUp(-1, MainPlayer);
                                Game.DisplaySubtitle("Ended! Suspect complied. Deal with the situation as you see fit.");
                                Suspect.KeepTasks = true;
                                break;
                            case OutcomeType.SuspectRuns:
                                Suspect.Tasks.ReactAndFlee(MainPlayer);
                                Game.DisplaySubtitle("Suspect is fleeing! Pursue and apprehend.");
                                LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, Suspect);
                                LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
                                break;
                            case OutcomeType.SuspectAttacks:
                                Suspect.Tasks.FightAgainst(MainPlayer);
                                Suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);
                                Game.DisplaySubtitle("Suspect is attacking you! Defend yourself.");
                                break;
                        }
                    }
                }
            }

            if (MainPlayer.IsDead)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }
        }

        public override void End()
        {
            if (Suspect != null && Suspect.Exists()) Suspect.Dismiss();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();
            
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Public Ordinance Easter Egg 1", "~b~You~w~: Dispatch, we are ~g~Code 4~w~! Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect Complied!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            base.End();

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Public Ordinance Easter Egg 1 is Code 4!");
                LoggingManager.Log("Public Ordinance Easter Egg 1 ended successfully.");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }
    }
}
