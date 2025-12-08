using System;
using System.Collections.Generic;
using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Prostitution Sting [Early Alpha]", CalloutProbability.Medium, "Undercover sting targeting suspected prostitution activity", "CODE2", "LSPD")]
    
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
        // task progression: 0 = not started, 1 = worker spoken, 2 = customer spoken, 3 = officer revealed
        private static int taskStage;
        private enum ScenarioType { Comply, Flee, Attack }
        private static ScenarioType scenario;
        private static LHandle pursuit;
        // Whether the scripted outcome has already been triggered
        private static bool outcomeTriggered;
        // simple throttling for HUD updates
        private static int lastHudTick;

        // Trigger the previously-randomized scenario outcome
        private void TriggerOutcome()
        {
            try
            {
                // Draw simple 3D markers above NPCs to indicate who to talk to (marker + small HUD help)
                try
                {
                    int markerType = 1;
                    // Worker marker when not yet spoken to worker
                    if (suspectWorker != null && suspectWorker.Exists() && taskStage == 0)
                    {
                        var pos = suspectWorker.Position;
                        NativeFunction.Natives.DRAW_MARKER(markerType, pos.X, pos.Y, pos.Z + 1.2f, 0f, 0f, 0f, 0f, 0f, 0f, 0.6f, 0.6f, 0.6f, 255, 0, 255, 120, false, false, 2, false, null, null, false);
                    }

                    // Customer marker when worker has been spoken to but not customer
                    if (suspectCustomer != null && suspectCustomer.Exists() && taskStage == 1)
                    {
                        var pos = suspectCustomer.Position;
                        NativeFunction.Natives.DRAW_MARKER(markerType, pos.X, pos.Y, pos.Z + 1.2f, 0f, 0f, 0f, 0f, 0f, 0f, 0.6f, 0.6f, 0.6f, 255, 200, 0, 120, false, false, 2, false, null, null, false);
                    }

                    // Undercover officer marker when ready to reveal
                    if (undercoverOfficer != null && undercoverOfficer.Exists() && taskStage == 2)
                    {
                        var pos = undercoverOfficer.Position;
                        NativeFunction.Natives.DRAW_MARKER(markerType, pos.X, pos.Y, pos.Z + 1.2f, 0f, 0f, 0f, 0f, 0f, 0f, 0.6f, 0.6f, 0.6f, 0, 100, 255, 120, false, false, 2, false, null, null, false);
                    }
                }
                catch { }

                // Simple HUD element listing current task (throttled to once per second)
                try
                {
                    int now = Environment.TickCount;
                    if (now - lastHudTick > 1000)
                    {
                        lastHudTick = now;
                        string taskText = "";
                        switch (taskStage)
                        {
                            case 0: taskText = "Task: Speak to the worker (" + Settings.Dialog.ToString() + ")"; break;
                            case 1: taskText = "Task: Speak to the customer (" + Settings.Dialog.ToString() + ")"; break;
                            case 2: taskText = "Task: Prompt the undercover officer (" + Settings.Dialog.ToString() + ")"; break;
                            case 3: taskText = "Task: Handle the situation as you see fit"; break;
                        }

                        if (!string.IsNullOrEmpty(taskText))
                        {
                            // Use DisplayHelp to simulate a persistent small HUD message
                            Game.DisplayHelp(taskText, 1000);
                        }
                    }
                }
                catch { }
                if (outcomeTriggered) return;
                outcomeTriggered = true;

                switch (scenario)
                {
                    case ScenarioType.Comply:
                        if (suspectCustomer != null && suspectCustomer.Exists())
                        {
                            suspectCustomer.Tasks.PutHandsUp(10000, MainPlayer);
                            Game.DisplaySubtitle("~y~Customer~w~: Okay, officer. I won't do it again.");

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

                            pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
                            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspectCustomer);
                            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);

                            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "~b~You~w~: Suspect fleeing. Pursuit started.");
                        }
                    break;

                    case ScenarioType.Attack:
                        if (suspectCustomer != null && suspectCustomer.Exists())
                        {
                            suspectCustomer.Tasks.FightAgainst(MainPlayer);
                            suspectCustomer.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);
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
        }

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
                workerBlip.IsRouteEnabled = false;
                workerBlip.Name = "Worker - Talk (" + Settings.Dialog.ToString() + ")";

                customerBlip = suspectCustomer.AttachBlip();
                customerBlip.Color = System.Drawing.Color.Yellow;
                customerBlip.IsRouteEnabled = false;
                customerBlip.Name = "Customer - Talk (" + Settings.Dialog.ToString() + ")";

                officerBlip = undercoverOfficer.AttachBlip();
                officerBlip.Color = System.Drawing.Color.Blue;
                officerBlip.IsRouteEnabled = false;
                officerBlip.Name = "Undercover - Reveal (" + Settings.Dialog.ToString() + ")";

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

                // reset interaction counter and task progression
                counter = 0;
                taskStage = 0; // player must talk to worker -> customer -> undercover officer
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
                    // Use staged, key-driven dialog progression so player must speak to worker -> customer -> undercover officer
                    if (dialogLines != null && dialogLines.Count > 0)
                    {
                        // Player must press the configured dialog key to advance the staged conversation
                        if (Game.IsKeyDown(Settings.Dialog))
                        {
                            try
                            {
                                switch (taskStage)
                                {
                                    case 0:
                                        // Talk to worker first
                                        if (suspectWorker != null && suspectWorker.Exists() && MainPlayer.DistanceTo(suspectWorker) <= 10f)
                                        {
                                            // Player line (index 0)
                                            Game.DisplaySubtitle(dialogLines[0].Text);

                                            // Worker responds (index 1)
                                            if (suspectWorker != null && suspectWorker.Exists())
                                            {
                                                JMCommonLib.TurnPedToPlayer(suspectWorker);
                                                Game.DisplaySubtitle("~y~Worker~w~: " + dialogLines[1].Text);
                                                JMCommonLib.PlayPedAnimation(suspectWorker, dialogLines[1].AnimationDictionary, dialogLines[1].AnimationName, -1f, dialogLines[1].AnimFlags);
                                            }

                                            taskStage = 1;
                                            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "Now speak to the ~y~customer~w~.");
                                            Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~w~ to speak to the customer.", 3000);
                                        }
                                        break;

                                    case 1:
                                        // Talk to customer second
                                        if (suspectCustomer != null && suspectCustomer.Exists() && MainPlayer.DistanceTo(suspectCustomer) <= 10f)
                                        {
                                            Game.DisplaySubtitle("~y~Customer~w~: " + dialogLines[2].Text);
                                            JMCommonLib.TurnPedToPlayer(suspectCustomer);
                                            JMCommonLib.PlayPedAnimation(suspectCustomer, dialogLines[2].AnimationDictionary, dialogLines[2].AnimationName, -1f, dialogLines[2].AnimFlags);

                                            taskStage = 2;
                                            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "Wait for the undercover officer to reveal themself and then handle the situation.");
                                            Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~w~ to prompt the undercover officer when nearby.", 3000);
                                        }
                                        break;

                                    case 2:
                                        // Undercover reveals themselves third
                                        if (undercoverOfficer != null && undercoverOfficer.Exists() && MainPlayer.DistanceTo(undercoverOfficer) <= 12f)
                                        {
                                            Game.DisplaySubtitle("~y~Undercover Officer~w~: " + dialogLines[3].Text);
                                            JMCommonLib.TurnPedToPlayer(undercoverOfficer);
                                            JMCommonLib.PlayPedAnimation(undercoverOfficer, dialogLines[3].AnimationDictionary, dialogLines[3].AnimationName, -1f, dialogLines[3].AnimFlags);

                                            taskStage = 3;

                                            // Notify player that the scripted conversation is complete and they should handle the situation
                                            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Prostitution Sting", "~b~You~w~: Conversation over. Handle the situation as you see fit.");

                                            // End scripted dialog sequence to allow player-driven outcomes
                                            dialogLines = null;
                                            counter = 0;

                                            // Trigger the randomized outcome automatically after a short delay so player sees the reveal first
                                            JMCommonLib.RunDelayedOnMain(1200, () => TriggerOutcome());
                                        }
                                        break;
                                }
                            }
                            catch (Exception ex)
                            {
                                Game.LogTrivial("[JM Callouts Remastered Log]: Error in staged dialog progression: " + ex.Message);
                                LoggingManager.Log("JM Callouts Remastered [ERROR]: Prostitution Sting staged dialog error: " + ex.Message);
                            }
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
