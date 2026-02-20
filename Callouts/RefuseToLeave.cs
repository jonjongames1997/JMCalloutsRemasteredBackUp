using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Refuse To Leave", CalloutProbability.Medium, "An individual refuses to leave property", "Code 1", "LSPD")]

    public class RefuseToLeave : Callout
    {

        // General Variables //
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;

        private enum ScenarioType
        {
            Argumentative,
            Compliant,
            Aggressive
        }
        private static ScenarioType scenario;


        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(-1222.80f, -907.12f, 12.33f), // Rob's Liquors near the Nightclub
                new(-1193.68f, -768.45f, 17.32f), // Suburban near Vespucci PD HQ
                new(-330.96f, 6081.46f, 31.45f), // Ammunation Near Paleto PD
                new(-113.23f, 6469.90f, 31.63f), // Paleto Bank
                new(-57.16f, 6522.26f, 31.49f), // Willie's Grocery Store
                new(-3170.89f, 1043.86f, 20.86f), // Suburban in Chumash
                new(-1660.25f, -1043.75f, 13.15f),
                new(-1276.61f, -1417.05f, 4.34f),
                new(26.69f, -1343.42f, 29.50f),
                new(4.41f, -1604.42f, 29.29f),
                new(811.931f, -2157.31787f, 29.61901f),
                new(1960.81f, 3742.55981f, 32.34375f),
                new(1730.44019f, 6415.804f, 35.0372238f),
                new(-1118.57764f, 2696.9436f, 18.5541515f),
                new(2735.473f, 3482.82471f, 55.67017f), // Requires YouTool Addon by Zamalone
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Refuse_To_Leave_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "Person refusing to leave");
            CalloutMessage = "Refuse To Leave";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Refuse To Leave callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Refuse To Leave", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 1~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_1_Response_Audio");

            Suspect = new Ped(Spawnpoint);
            Suspect.IsPersistent = true;
            Suspect.BlockPermanentEvents = true;
            Suspect.IsValid();
            Suspect.Exists();

            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.BlueViolet;
            SuspectBlip.IsRouteEnabled = true;
            SuspectBlip.Exists();

            if (Suspect.IsMale)
                malefemale = "sir";
            else
                malefemale = "ma'am";

            counter = 0;

            var values = Enum.GetValues(typeof(ScenarioType));
            scenario = (ScenarioType)values.GetValue(new Random().Next(values.Length));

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

            if (MainPlayer.DistanceTo(Suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;

                    switch (scenario)
                    {
                        case ScenarioType.Argumentative:
                            HandleArgumentativeScenario();
                            break;
                        case ScenarioType.Compliant:
                            HandleCompliantScenario();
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
        }

        private void HandleArgumentativeScenario()
        {
            if(counter == 1)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("random@shop_tattoo"), "_idle_a", -1f, AnimationFlags.UpperBodyOnly);
                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", can I talk to you for a second?");
            }
            if(counter == 2)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_RefuseToLeave_Suspect01");
                Game.DisplaySubtitle("~y~Suspect~w~: What do you want, officer? I'm not doing anything wrong!");
            }
            if(counter == 3)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("random@shop_tattoo"), "_idle_a", -1f, AnimationFlags.UpperBodyOnly);
                Game.DisplaySubtitle("~b~Player~w~: I need you to leave this property immediately.");
            }
            if(counter == 4)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_RefuseToLeave_Suspect02");
                Game.DisplaySubtitle("~y~Suspect~w~: I'm not going anywhere! You can't make me!");
            }
            if(counter == 5)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("random@shop_tattoo"), "_idle_a", -1f, AnimationFlags.UpperBodyOnly);
                Game.DisplaySubtitle("~b~Player~w~: If you don't leave, I'll have to arrest you.");
            }
            if (counter == 6)
            {
                Game.DisplaySubtitle("~y~Suspect~w~: You think you can scare me? Bring it on!");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_RefuseToLeave_Suspect03");
                Suspect.Tasks.FightAgainst(MainPlayer);
            }
        }

        private void HandleCompliantScenario()
        {
            if (counter == 1)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("random@shop_tattoo"), "_idle_a", -1f, AnimationFlags.UpperBodyOnly);
                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", can I talk to you for a second?");
            }
            else if (counter == 2)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_RefuseToLeave_Suspect04");
                Game.DisplaySubtitle("~y~Suspect~w~: Yes, officer. I know I shouldn't be here. I'll leave now.");
            }
            else if (counter == 3)
            {
                Game.DisplaySubtitle("~b~Player~w~: Thank you for cooperating. Please don't come back.");
            }
            else if (counter == 4)
            {
                Game.DisplaySubtitle("Conversation ended!");
                Suspect.Tasks.Clear();
                Suspect.Tasks.Wander();
            }
        }

        private void HandleAggressiveScenario()
        {
            if (counter == 1)
            {
                Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", can I talk to you for a second?");
            }
            else if (counter == 2)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_RefuseToLeave_Suspect05");
                Game.DisplaySubtitle("~y~Suspect~w~: Get lost, cop! You can't tell me what to do!");
            }
            else if (counter == 3)
            {
                Game.DisplaySubtitle("~b~Player~w~: I'm asking you to leave the property.");
            }
            else if (counter == 4)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_RefuseToLeave_Suspect06");
                Game.DisplaySubtitle("~y~Suspect~w~: I've had enough of this!");
                Suspect.Tasks.FightAgainst(MainPlayer);
                Suspect.Inventory.GiveNewWeapon("WEAPON_KNIFE", 1, true);
            }
            else if (counter == 5)
            {
                Game.DisplaySubtitle("Suspect is attacking!");
            }
        }

        public override void End()
        {
            base.End();
            if (Suspect != null && Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Refuse To Leave", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "All units return to patrol!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Refuse to leave is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }

    }
}
