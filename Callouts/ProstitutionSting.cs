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
                new(-1142.00f, -1713.55f, 4.24f), // East Side of Vespucci Beach
                new(141.86f, -1311.12f, 28.94f), // Vanilla Unicorn
                new(-1314.04f, 258.26f, 62.52f), // Richman Hotel Area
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

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Prostitution_Sting_Callout_Accepted_01");

            try
            {
                 // Spawn a worker and customer near the location and an undercover officer observing
                Vector3 workerSpawn = new(spawnpoint.X +1.2f, spawnpoint.Y +0.6f, spawnpoint.Z);
                Vector3 customerSpawn = new(spawnpoint.X -1.2f, spawnpoint.Y -0.6f, spawnpoint.Z);
                Vector3 officerSpawn = new(spawnpoint.X +3.0f, spawnpoint.Y +3.0f, spawnpoint.Z);

                string workerModel = workerModels[rng.Next(workerModels.Length)];
                string customerModel = customerModels[rng.Next(customerModels.Length)];

                suspectWorker = new Ped(workerModel, workerSpawn, 0f);
                suspectWorker.IsPersistent = true;
                suspectWorker.BlockPermanentEvents = true;
                suspectWorker.IsValid();
                // Use safe helper to play animation (handles invalid dictionaries)
                JMCommonLib.PlayPedAnimation(suspectWorker, "missfbi4prepp1", "idle_a", -1f, AnimationFlags.Loop);

                suspectCustomer = new Ped(customerModel, customerSpawn, 0f);
                suspectCustomer.IsPersistent = true;
                suspectCustomer.BlockPermanentEvents = true;
                suspectCustomer.IsValid();
                JMCommonLib.PlayPedAnimation(suspectCustomer, "amb@world_human_smoking@male@male_a", "idle_a", -1f, AnimationFlags.Loop);

                undercoverOfficer = new Ped("s_m_y_cop_01", officerSpawn, 0f);
                undercoverOfficer.IsPersistent = true;
                undercoverOfficer.BlockPermanentEvents = true;
                undercoverOfficer.IsValid();
                JMCommonLib.PlayPedAnimation(undercoverOfficer, "amb@world_human_stand_mobile@male@standing@phone@base", "base", -1f, AnimationFlags.Loop);

                // Attach blips for roleplay and easier location
                workerBlip = suspectWorker.AttachBlip();
                workerBlip.Color = System.Drawing.Color.Magenta;

                customerBlip = suspectCustomer.AttachBlip();
                customerBlip.Color = System.Drawing.Color.Yellow;

                officerBlip = undercoverOfficer.AttachBlip();
                officerBlip.Color = System.Drawing.Color.Blue;

                // Prepare dialog lines
                dialogLines = new List<JMCommonLib.DialogLine>
                {
                    new JMCommonLib.DialogLine("You", "Evening. We're conducting a routine check. What's going on here?", "rcmjosh1", "idle", AnimationFlags.Loop),
                    new JMCommonLib.DialogLine("Worker", "We're just chatting with some customers, officer. Nothing illegal going on.", "missfbi4prepp1", "idle_a", AnimationFlags.Loop),
                    new JMCommonLib.DialogLine("Customer", "Sorry officer, I'm not causing any trouble.", "amb@world_human_smoking@male@male_a", "idle_a", AnimationFlags.Loop),
                    new JMCommonLib.DialogLine("Undercover Officer", "This was a sting operation. Solicitation is an arrestable offense.", "missheist_agency2", "idle", AnimationFlags.Loop)
                };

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
                    // Use JMCommonLib dialog helper to advance conversation
                    if (dialogLines != null && dialogLines.Count > 0)
                    {
                        bool convoFinished = JMCommonLib.AdvanceDialog(ref counter, dialogLines);

                        if (!convoFinished)
                        {
                            int idx = counter - 1; // the line that was just displayed
                            try
                            {
                                switch (idx)
                                {
                                    case 0:
                                        // Approach and announce -> worker animation
                                        if (suspectWorker != null && suspectWorker.Exists())
                                        {
                                            JMCommonLib.TurnPedToPlayer(suspectWorker);
                                            JMCommonLib.PlayPedAnimation(suspectWorker, dialogLines[idx].AnimationDictionary, dialogLines[idx].AnimationName, -1f, dialogLines[idx].AnimFlags);
                                        }
                                        break;

                                    case 1:
                                        if (suspectWorker != null && suspectWorker.Exists())
                                        {
                                            JMCommonLib.PlayPedAnimation(suspectWorker, dialogLines[idx].AnimationDictionary, dialogLines[idx].AnimationName, -1f, dialogLines[idx].AnimFlags);
                                        }
                                        break;

                                    case 2:
                                        if (suspectCustomer != null && suspectCustomer.Exists())
                                        {
                                            JMCommonLib.TurnPedToPlayer(suspectCustomer);
                                            JMCommonLib.PlayPedAnimation(suspectCustomer, dialogLines[idx].AnimationDictionary, dialogLines[idx].AnimationName, -1f, dialogLines[idx].AnimFlags);
                                        }
                                        break;

                                    case 3:
                                        // Undercover reveals themselves
                                        if (undercoverOfficer != null && undercoverOfficer.Exists())
                                        {
                                            JMCommonLib.TurnPedToPlayer(undercoverOfficer);
                                            JMCommonLib.PlayPedAnimation(undercoverOfficer, dialogLines[idx].AnimationDictionary, dialogLines[idx].AnimationName, -1f, dialogLines[idx].AnimFlags);
                                        }
                                        break;
                                }
                            }
                            catch { }
                        }
                        else
                        {
                            // Conversation finished: handle scenario outcome once
                            try
                            {
                                switch (scenario)
                                {
                                    case ScenarioType.Comply:
                                        if (suspectCustomer != null && suspectCustomer.Exists())
                                        {
                                            suspectCustomer.Tasks.PutHandsUp(10000, MainPlayer);
                                            Game.DisplaySubtitle("~y~Customer~w~: Okay, officer. I won't do it again.");

                                            // non-blocking notification after delay
                                            JMCommonLib.RunDelayedOnMain(2500, () =>
                                            {
                                                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "~b~You~w~: Suspect detained. Issue citation or transport as required.");
                                            });

                                            JMCommonLib.RunDelayedOnMain(5000, () => End());
                                        }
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
                            }
                            catch (Exception ex)
                            {
                                Game.LogTrivial("[JM Callouts Remastered Log]: Error handling Prostitution Sting outcome: " + ex.Message);
                                LoggingManager.Log("JM Callouts Remastered [ERROR]: Prostitution Sting outcome error: " + ex.Message);
                            }

                            // prevent replaying the same dialog outcome
                            dialogLines = null;
                            counter = 0;
                        }
                    }

                    // If dialog not prepared for some reason, allow legacy Y handling
                    else if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                    {
                        // fallback to previous one-off subtitle
                        Game.DisplaySubtitle("Conversation ended. Deal with the situation as you see fit.");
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
