using System;
using System.Collections.Generic;
using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Prostitution Sting", CalloutProbability.Medium, "Undercover sting targeting suspected prostitution activity", "CODE2", "LSPD")]
    
    public class ProstitutionSting : Callout
    {
        private static Ped suspectCustomer;
        private static Ped suspectWorker;
        private static Ped undercoverOfficer;
        private static Blip customerBlip;
        private static Blip workerBlip;
        private static Blip officerBlip;
        private static Vector3 spawnpoint;
        private static readonly Random rng = new();
        private static readonly string[] workerModels = new string[] { "a_f_y_bevhills_01", "a_f_y_business_02", "a_f_y_hipster_01", "mp_f_stripperlite" };
        private static readonly string[] customerModels = new string[] { "g_m_y_salvagoon_01", "s_m_m_ammucountry", "a_m_m_beach_01" };

         // Dialog lines placeholder
        private static List<JMCommonLib.DialogLine> dialogLines = new();

        // Interaction state
        private static int counter;
        private enum ScenarioType { Comply, Flee, Attack }
        private static ScenarioType scenario;
        private static LHandle pursuit;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(128.52f, -1301.78f,29.27f),
                new(-182.03f, -1630.45f,33.03f),
                new(343.12f, -1020.45f,28.15f),
            };

            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint,80f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Prostitution_Sting_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "Need an officer to operate a prostitution sting in a well known area for Prostitution.");
            CalloutMessage = "Possible Prostitution Sting";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Prostitution Sting callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "~b~Dispatch~w~: Reports of a possible sting. Respond ~r~Code2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.",5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Prostitution_Sting_Respond_Code_2_Audio");

            try
            {
                 // Spawn a worker and customer near the location and an undercover officer observing
                Vector3 workerSpawn = new(spawnpoint.X +1.2f, spawnpoint.Y +0.6f, spawnpoint.Z);
                Vector3 customerSpawn = new(spawnpoint.X -1.2f, spawnpoint.Y -0.6f, spawnpoint.Z);
                Vector3 officerSpawn = new(spawnpoint.X +3.0f, spawnpoint.Y +3.0f, spawnpoint.Z);

                string workerModel = workerModels[rng.Next(workerModels.Length)];
                string customerModel = customerModels[rng.Next(customerModels.Length)];

                suspectWorker = new Ped(workerModel, workerSpawn,0f);
                suspectWorker.IsPersistent = true;
                suspectWorker.BlockPermanentEvents = true;
                suspectWorker.IsValid();
                suspectWorker.Tasks.PlayAnimation(new AnimationDictionary("missfbi4prepp1"), "idle_a", -1f, AnimationFlags.Loop);

                suspectCustomer = new Ped(customerModel, customerSpawn,0f);
                suspectCustomer.IsPersistent = true;
                suspectCustomer.BlockPermanentEvents = true;
                suspectCustomer.IsValid();
                suspectCustomer.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_smoking@male@male_a"), "idle_a", -1f, AnimationFlags.Loop);

                undercoverOfficer = new Ped("s_m_y_cop_01", officerSpawn,0f);
                undercoverOfficer.IsPersistent = true;
                undercoverOfficer.BlockPermanentEvents = true;
                undercoverOfficer.IsValid();
                undercoverOfficer.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_mobile@male@standing@phone@base"), "base", -1f, AnimationFlags.Loop);

                // Attach blips for roleplay and easier location
                workerBlip = suspectWorker.AttachBlip();
                workerBlip.Color = System.Drawing.Color.Magenta;

                customerBlip = suspectCustomer.AttachBlip();
                customerBlip.Color = System.Drawing.Color.Yellow;

                officerBlip = undercoverOfficer.AttachBlip();
                officerBlip.Color = System.Drawing.Color.Blue;

                // Prepare dialog lines
                dialogLines = new List<JMCommonLib.DialogLine>();

                // Choose a random scenario outcome for the interaction
                scenario = (ScenarioType)rng.Next(0,3);

                // reset interaction counter
                counter = 0;
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Error spawning entities for Prostitution Sting: " + ex.Message);
                LoggingManager.Log("JM Callouts Remastered [ERROR]: Prostitution Sting spawn error: " + ex.Message);
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~r~JM Callouts Remastered", "~r~Prostitution Sting Error", "An error occurred during the Prostitution Sting callout. Check logs for details and report it to the developer ASAP.");
                End();
            }

                return base.OnCalloutAccepted();
        }

        public override void Process()
        {
            base.Process();

            try
            {
                // Allow calling for backup
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
                {
                    PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "~b~You~w~: Dispatch, I need additional units to my location.");
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
                }

                // Interaction when close to the worker/customer
                if ((suspectWorker != null && suspectWorker.Exists() && MainPlayer.DistanceTo(suspectWorker) <=10f) ||
                    (suspectCustomer != null && suspectCustomer.Exists() && MainPlayer.DistanceTo(suspectCustomer) <=10f))
                {
                    if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                    {
                        counter++;

                        switch (counter)
                        {
                            case 1:
                                // Approach and announce
                                if (suspectWorker != null && suspectWorker.Exists())
                                {
                                    JMCommonLib.TurnPedToPlayer(suspectWorker);
                                    suspectWorker.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                                }
                                Game.DisplaySubtitle("~b~You~w~: Evening. We're conducting a routine check. What's going on here?");
                                break;

                            case 2:
                                if (suspectWorker != null && suspectWorker.Exists())
                                {
                                    suspectWorker.Tasks.PlayAnimation(new AnimationDictionary("missfbi4prepp1"), "idle_a", -1f, AnimationFlags.Loop);
                                }
                                Game.DisplaySubtitle("~o~Worker~w~: We're just chatting with some customers, officer. Nothing illegal going on.");
                                break;

                            case 3:
                                if (suspectCustomer != null && suspectCustomer.Exists())
                                {
                                    JMCommonLib.TurnPedToPlayer(suspectCustomer);
                                    suspectCustomer.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_smoking@male@male_a"), "idle_a", -1f, AnimationFlags.Loop);
                                }
                                Game.DisplaySubtitle("~y~Customer~w~: Sorry officer, I'm not causing any trouble.");
                                break;

                            case 4:
                                // Undercover reveals themselves
                                if (undercoverOfficer != null && undercoverOfficer.Exists())
                                {
                                    JMCommonLib.TurnPedToPlayer(undercoverOfficer);
                                    JMCommonLib.PlayPedAnimation(undercoverOfficer, "missheist_agency2", "idle", -1f, AnimationFlags.Loop);
                                }
                                Game.DisplaySubtitle("~b~Undercover Officer~w~: This was a sting operation. Solicitation is an arrestable offense.");
                                break;

                            case 5:
                                // Outcome depends on scenario
                                switch (scenario)
                                {
                                    case ScenarioType.Comply:
                                        if (suspectCustomer != null && suspectCustomer.Exists())
                                        {
                                            suspectCustomer.Tasks.PutHandsUp(10000, MainPlayer);
                                            Game.DisplaySubtitle("~y~Customer~w~: Okay, officer. I won't do it again.");
                                            GameFiber.StartNew(delegate
                                            {
                                                GameFiber.Sleep(2500);
                                                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "~b~You~w~: Suspect detained. Issue citation or transport as required.");
                                            });
                                        }

                                        // End callout after a short delay to let player roleplay arrest/citation
                                        GameFiber.StartNew(delegate
                                        {
                                            GameFiber.Sleep(5000);
                                            End();
                                        });
                                        break;

                                    case ScenarioType.Flee:
                                        if (suspectCustomer != null && suspectCustomer.Exists())
                                        {
                                            suspectCustomer.Tasks.ReactAndFlee(MainPlayer);
                                            Game.DisplaySubtitle("~y~Customer~w~: I'm not staying! *runs* ");

                                            // start pursuit
                                            pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
                                            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspectCustomer);
                                            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);

                                            // notify
                                            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "~b~You~w~: Suspect fleeing. Pursuit started.");
                                        }
                                        break;

                                    case ScenarioType.Attack:
                                        if (suspectCustomer != null && suspectCustomer.Exists())
                                        {
                                            suspectCustomer.Tasks.FightAgainst(MainPlayer);
                                            suspectCustomer.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL",9999, true);
                                            Game.DisplaySubtitle("~y~Customer~w~: Get off me! *attacks*");
                                        }
                                        break;
                                }

                                break;

                            default:
                                Game.DisplaySubtitle("Conversation ended. Deal with the situation as you see fit.");
                                break;
                        }
                    }
                }

                // End call if player presses the configured EndCall key
                if (Game.IsKeyDown(Settings.EndCall))
                {
                    End();
                }

                // If player dies, fail the callout
                if (MainPlayer.IsDead)
                {
                    JMCommonLib.ShowMissionFailed();
                    End();
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Error in ProstitutionSting.Process: " + ex.Message);
                LoggingManager.Log("JM Callouts Remastered [ERROR]: ProstitutionSting.Process error: " + ex.Message);
            }
        }

        public override void End()
        {
            try
            {
                if (suspectCustomer != null && suspectCustomer.Exists())
                {
                    suspectCustomer.Dismiss();
                    suspectCustomer = null;
                }

                if (suspectWorker != null && suspectWorker.Exists())
                {
                    suspectWorker.Dismiss();
                    suspectWorker = null;
                }

                if (undercoverOfficer != null && undercoverOfficer.Exists())
                {
                    undercoverOfficer.Dismiss();
                    undercoverOfficer = null;
                }

                if (customerBlip != null && customerBlip.Exists())
                {
                    customerBlip.Delete();
                    customerBlip = null;
                }

                if (workerBlip != null && workerBlip.Exists())
                {
                    workerBlip.Delete();
                    workerBlip = null;
                }

                if (officerBlip != null && officerBlip.Exists())
                {
                    officerBlip.Delete();
                    officerBlip = null;
                }

                // Cancel any active pursuit
                try
                {
                    if (pursuit != null)
                    {
                        // Force end the pursuit if one was started
                        LSPD_First_Response.Mod.API.Functions.ForceEndPursuit(pursuit);
                    }
                }
                catch { }

                dialogLines = null;

                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "~b~You~w~: Scene is clear. Code4.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
                base.End();

                if (Settings.MissionMessages)
                {
                    JMCommonLib.ShowCode4();
                }

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("JM Callouts Remastered - Prostitution Sting is Code4!");
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Error during End() for Prostitution Sting: " + ex.Message);
                LoggingManager.Log("JM Callouts Remastered [ERROR]: End() error (Prostitution Sting): " + ex.Message);
            }
        }
    }
}
