using CalloutInterfaceAPI;
using System;
using System.Collections.Generic;
using JMCalloutsRemastered.Utilities;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Refuse To Pay", CalloutProbability.Medium, "An Individual refusing to pay", "Code 2", "LSPD")]
    public class RefuseToPay : Callout
    {
        // Instance variables
        private Ped Suspect;
        private Blip SuspectBlip;
        private Vector3 Spawnpoint;
        private int counter;
        private string malefemale;

        private enum ScenarioType { Cooperative, Aggressive, Intoxicated }
        private ScenarioType scenarioType;

        private static readonly Random Rand = new();

        public override bool OnBeforeCalloutDisplayed()
        {
            // Ensure localization is loaded for the current language before the callout shows
            LocalizationManager.Load(Settings.Language);

            var list = new List<Vector3>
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

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.HotPink;
            SuspectBlip.IsRouteEnabled = true;

            malefemale = Suspect.IsMale ? "Sir" : "Ma'am";

            counter = 0;
            scenarioType = (ScenarioType)Rand.Next(0, Enum.GetNames(typeof(ScenarioType)).Length);

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            Cleanup();
            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Suspect == null || !Suspect.Exists())
            {
                return;
            }

            if (MainPlayer.DistanceTo(Suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;
                    HandleInteraction();
                }
            }

            if (MainPlayer.IsDead)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
                return;
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }
        }

        private void HandleInteraction()
        {
            switch (scenarioType)
            {
                case ScenarioType.Cooperative:
                    HandleCooperative();
                    break;
                case ScenarioType.Aggressive:
                    HandleAggressive();
                    break;
                case ScenarioType.Intoxicated:
                    HandleIntoxicated();
                    break;
            }
        }

        private void HandleCooperative()
        {
            if (counter == 1)
            {
                JMCommonLib.TurnPedToPlayer(Suspect);
                Game.DisplaySubtitle(LocalizationManager.Get("Coop_Player_1", malefemale));
                return;
            }

            if (counter == 2)
            {
                Game.DisplaySubtitle(LocalizationManager.Get("Coop_Suspect_2"));
                return;
            }

            if (counter == 3)
            {
                Game.DisplaySubtitle(LocalizationManager.Get("Coop_Player_3"));
                return;
            }

            if (counter == 4)
            {
                Game.DisplaySubtitle(LocalizationManager.Get("Coop_Suspect_4"));
                return;
            }

            if (counter >= 5)
            {
                Game.DisplayNotification(LocalizationManager.Get("Coop_Resolved"));
                End();
            }
        }

        private void HandleAggressive()
        {
            if (counter == 1)
            {
                JMCommonLib.TurnPedToPlayer(Suspect);
                Game.DisplaySubtitle(LocalizationManager.Get("Agg_Player_1", malefemale));
                return;
            }

            if (counter == 2)
            {
                var choices = new[] { "Agg_Suspect_2_A", "Agg_Suspect_2_B" };
                var pickKey = choices[Rand.Next(choices.Length)];
                Game.DisplaySubtitle(LocalizationManager.Get(pickKey));
                return;
            }

            if (counter == 3)
            {
                Game.DisplaySubtitle(LocalizationManager.Get("Agg_Player_3"));
                return;
            }

            if (counter == 4)
            {
                Game.DisplaySubtitle(LocalizationManager.Get("Agg_Suspect_4"));
                return;
            }

            if (counter >= 5)
            {
                var randVal = Rand.NextDouble();
                if (randVal < Settings.RefuseToPay_AggressiveFleeProbability)
                {
                    Game.DisplaySubtitle(LocalizationManager.Get("Agg_Flee"));
                    Suspect.Tasks.ReactAndFlee(Suspect);
                }
                else if (randVal < Settings.RefuseToPay_AggressiveFleeProbability + Settings.RefuseToPay_AggressiveFightProbability)
                {
                    Game.DisplaySubtitle(LocalizationManager.Get("Agg_Fight"));
                    Suspect.Armor = 1500;
                    Suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);
                    GameFiber.Yield();
                    Suspect.Tasks.FightAgainst(MainPlayer);
                }
                else
                {
                    Game.DisplaySubtitle(LocalizationManager.Get("Agg_Flee"));
                    Suspect.Tasks.ReactAndFlee(Suspect);
                }
            }
        }

        private void HandleIntoxicated()
        {
            if (counter == 1)
            {
                JMCommonLib.TurnPedToPlayer(Suspect);
                Game.DisplaySubtitle(LocalizationManager.Get("Intox_Player_1", malefemale));
                return;
            }

            if (counter == 2)
            {
                Game.DisplaySubtitle(LocalizationManager.Get("Intox_Suspect_2"));
                return;
            }

            if (counter == 3)
            {
                Game.DisplaySubtitle(LocalizationManager.Get("Intox_Player_3"));
                return;
            }

            if (counter == 4)
            {
                Game.DisplaySubtitle(LocalizationManager.Get("Intox_Suspect_4"));
                return;
            }

            if (counter >= 5)
            {
                var randVal = Rand.NextDouble();
                if (randVal < Settings.RefuseToPay_IntoxicatedCallEmsProbability)
                {
                    Game.DisplayNotification(LocalizationManager.Get("Intox_Resolved_Ems"));
                }
                else
                {
                    Game.DisplayNotification(LocalizationManager.Get("Intox_Resolved_Warn"));
                }
            }
        }

        public override void End()
        {
            base.End();
            Cleanup();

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

        private void Cleanup()
        {
            try
            {
                if (Suspect != null && Suspect.Exists())
                {
                    Suspect.Delete();
                    Suspect = null;
                }

                if (SuspectBlip != null && SuspectBlip.Exists())
                {
                    SuspectBlip.Delete();
                    SuspectBlip = null;
                }
            }
            catch (Exception ex)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered] Cleanup error: {ex}");
                }
            }
        }
    }
}
