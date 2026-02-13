using CalloutInterfaceAPI;
using System;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Refuse To Pay", CalloutProbability.Medium, "An Individual refusing to pay", "Code 2", "LSPD")]

    public class RefuseToPay : Callout
    {

        // General Variables //
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;
        private enum ScenarioType { Cooperative, Aggressive, Intoxicated }
        private static ScenarioType scenarioType;


        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(-53.57f, -1757.29f, 29.44f), // LTD on Grove Street
                new(166.99f, -1554.36f, 29.26f), // Ron Station on MacDonald Street/Davis Ave
                new(288.13f, -1267.06f, 29.44f), // Gas Station near Vanilla Unicorn on Capital Blvd
                new(2677.34f, 3281.31f, 55.24f), // Gas Station on Senora Freeway/Route 13
                new(2001.63f, 3779.19f, 32.18f), // Gas station on Alhambra Dr next to the 24/7 in Sandy Shores
                new(-1820.98f, 792.17f, 138.12f),
                new(-3170.89f, 1043.86f, 20.86f),
                new(-3041.66f, 585.92f, 7.91f),
                new(-1109.27075f, 2709.905f, 19.1078682f), // Discount Store on Route 68 near Fort Zancudo
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Refuse_To_Pay_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "An Individual is refusing to pay.");
            CalloutMessage = "Shopping Dispute Reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Refuse To Pay callout Accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Refuse To Pay", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            Suspect = new Ped(Spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            Suspect.IsValid();
            Suspect.Exists();

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.HotPink;
            SuspectBlip.IsRouteEnabled = true;
            SuspectBlip.Exists();

            if (Suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

                counter = 0;

            Random rand = new Random();
            scenarioType = (ScenarioType)rand.Next(0, 3);

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (Suspect != null &&  Suspect.Exists()) Suspect.Delete();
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

                    switch (scenarioType)
                    {
                        case ScenarioType.Cooperative:
                            if (counter == 1)
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", can you tell me what's going on?");
                            if (counter == 2)
                                Game.DisplaySubtitle("~y~Suspect~w~: I'm so sorry, officer. I forgot my wallet and the cashier wouldn't let me leave to get it.");
                            if (counter == 3)
                                Game.DisplaySubtitle("~b~Player~w~: Alright, let's sort this out calmly.");
                            if (counter == 4)
                                Game.DisplaySubtitle("~y~Suspect~w~: Thank you, officer. I really didn't mean any trouble.");
                            if (counter == 5)
                            {
                                Game.DisplayNotification("You resolved the situation peacefully. The suspect is cooperative.");
                                End();
                            }
                            break;

                        case ScenarioType.Aggressive:
                            if (counter == 1)
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Hello " + malefemale + ", can you come talk to me?");
                            if (counter == 2)
                                Game.DisplaySubtitle("~y~Suspect~w~: About time you showed up! This is bullshit!");
                            if (counter == 3)
                                Game.DisplaySubtitle("~b~Player~w~: Calm down, I just want to hear your side.");
                            if (counter == 4)
                                Game.DisplaySubtitle("~y~Suspect~w~: I'm not talking to you. I'm outta here!");
                            if (counter == 5)
                            {
                                Game.DisplaySubtitle("Suspect is fleeing!");
                                Suspect.Tasks.ReactAndFlee(Suspect);
                                Suspect.Armor = 1500;
                                Suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);
                                GameFiber.Yield();
                                Suspect.Tasks.FightAgainst(MainPlayer);

                            }
                            break;

                        case ScenarioType.Intoxicated:
                            if (counter == 1)
                                JMCommonLib.TurnPedToPlayer(Suspect);
                                Game.DisplaySubtitle("~b~Player~w~: Hey " + malefemale + ", what's going on?");
                            if (counter == 2)
                                Game.DisplaySubtitle("~y~Suspect~w~: Officer... hic... I just wanted some chips. The room is spinning...");
                            if (counter == 3)
                                Game.DisplaySubtitle("~b~Player~w~: Have you been drinking?");
                            if (counter == 4)
                                Game.DisplaySubtitle("~y~Suspect~w~: Maybe a little... I can't remember if I paid or not.");
                            if (counter == 5)
                            {
                                Game.DisplayNotification("The suspect appears intoxicated. Consider calling EMS or detaining.");
                                // Optionally trigger further actions or end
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
                End();
            }
        }

        public override void End()
        {
            base.End();
            if (Suspect != null && Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Refuse To Pay", "~b~You~w~: We are ~g~Code-4~w~! Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Refuse to pay is Code 4!");
            }

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "All units return to patrol!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            }
        }
    }
}
