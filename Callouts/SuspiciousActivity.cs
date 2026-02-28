using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Suspicious Activity", CalloutProbability.Medium, "Reports of suspicious activity in the area", "Code 2", "LSPD")]
    
    public class SuspiciousActivity : Callout
    {
        private static Ped suspect;
        private static Blip suspectBlip;
        private static Vector3 spawnpoint;
        private static int counter;
        private static string malefemale;
        private static readonly Random random = new Random();
        private static LHandle pursuitHandle;
        
        private enum ActivityType
        {
            Lookout,          // Casing a location for robbery
            DrugDeal,         // Meeting for drug transaction
            CarTheft,         // About to steal a vehicle
            Vandalism,        // Spray painting or property damage
            Trespassing,      // Loitering suspiciously
            Stalking,         // Following/watching someone
            Prostitution      // Prostitute picked up by client, cruising in vehicle
        }
        
        private enum OutcomeType
        {
            Compliant,        // Cooperates fully
            Nervous,          // Anxious but complies
            Defensive,        // Argumentative
            Flee,             // Runs away
            Aggressive        // Attacks officer
        }
        
        private static ActivityType activity;
        private static OutcomeType outcome;
        private static Vehicle nearbyVehicle;
        private static Ped victim; // For stalking scenario
        private static Ped client; // For prostitution scenario
        private static Vehicle clientVehicle; // Client's vehicle for prostitution
        private static Blip vehicleBlip;
        private static bool vehicleIsCruising;
        private static GameFiber cruisingFiber;
        
        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(1167.78f, -323.01f, 69.21f), // Mirror Park residential
                new(-1278.88f, -1115.05f, 7.00f), // Vespucci Beach parking
                new(-1430.11f, -276.66f, 46.27f), // Richman residential
                new(1207.80f, -470.63f, 66.21f), // El Rancho Blvd
                new(-815.12f, 178.52f, 76.74f), // West Vinewood Hills
                new(315.30f, -229.00f, 54.02f), // Pillbox Hill
                new(-163.61f, 6431.41f, 31.92f), // Paleto Bay
                new(1692.62f, 3866.93f, 34.91f), // Sandy Shores
                new(-1820.53f, 794.61f, 138.09f), // Lake Vinewood Estates
                new(72.13f, -1948.26f, 21.17f), // Davis
                new(-1014.72f, -1366.83f, 5.55f), // Vespucci Canals
                new(1162.15f, -327.07f, 69.21f), // Mirror Park LTD
                new(141.86f, -1311.12f, 28.94f), // Near Vanilla Unicorn
                new(-1142.00f, -1713.55f, 4.24f), // Vespucci Beach side street
                new(334.57f, -2033.05f, 20.94f), // Elysian Island industrial
            };
            
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_SUSPICIOUS_ACTIVITY IN_OR_ON_POSITION", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Multiple reports of suspicious activity in the area.");
            CalloutMessage = "Suspicious Activity Reported";
            CalloutPosition = spawnpoint;
            
            // Randomly determine activity and outcome
            var activityValues = Enum.GetValues(typeof(ActivityType));
            activity = (ActivityType)activityValues.GetValue(random.Next(activityValues.Length));
            
            var outcomeValues = Enum.GetValues(typeof(OutcomeType));
            outcome = (OutcomeType)outcomeValues.GetValue(random.Next(outcomeValues.Length));
            
            return base.OnBeforeCalloutDisplayed();
        }
        
        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial($"[JM Callouts Remastered Log]: Suspicious Activity callout accepted! Activity: {activity}, Outcome: {outcome}");
                LoggingManager.Log($"JM Callouts Remastered Log: Suspicious Activity - {activity} with {outcome} outcome");
            }
            
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");
            
            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp($"If you are having issues with using the ~y~{Settings.EndCall}~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");
            
            // Spawn suspect
            suspect = new Ped(spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.IsValid();
            suspect.Exists();
            
            // Setup activity-specific props and animations
            SetupActivity();
            
            suspectBlip = suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.Yellow;
            suspectBlip.IsRouteEnabled = true;
            suspectBlip.Exists();
            
            malefemale = suspect.IsMale ? "sir" : "ma'am";
            counter = 0;
            vehicleIsCruising = false;
            
            // Create pursuit handle for potential use
            try
            {
                pursuitHandle = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
            }
            catch { }
            
            return base.OnCalloutAccepted();
        }
        
        private void SetupActivity()
        {
            try
            {
                switch (activity)
                {
                    case ActivityType.Lookout:
                        JMCommonLib.PlayPedAnimation(suspect, "amb@world_human_binoculars@male@idle_b", "idle_f", -1f, AnimationFlags.Loop);
                        break;
                        
                    case ActivityType.DrugDeal:
                        JMCommonLib.PlayPedAnimation(suspect, "mp_common", "givetake1_a", -1f, AnimationFlags.Loop);
                        break;
                        
                    case ActivityType.CarTheft:
                        // Spawn a vehicle nearby
                        Vector3 vehiclePos = spawnpoint.Around2D(3f);
                        nearbyVehicle = new Vehicle("ORACLE", vehiclePos);
                        nearbyVehicle.IsPersistent = true;
                        JMCommonLib.PlayPedAnimation(suspect, "anim@amb@clubhouse@tutorial@bkr_tut_ig3@", "machinic_loop_mechandplayer", -1f, AnimationFlags.Loop);
                        break;
                        
                    case ActivityType.Vandalism:
                        JMCommonLib.PlayPedAnimation(suspect, "switch@franklin@chopshop", "checkshoe", -1f, AnimationFlags.Loop);
                        break;
                        
                    case ActivityType.Trespassing:
                        JMCommonLib.PlayPedAnimation(suspect, "amb@world_human_guard_patrol@male@idle_a", "idle_b", -1f, AnimationFlags.Loop);
                        break;
                        
                    case ActivityType.Stalking:
                        // Spawn a victim
                        Vector3 victimPos = spawnpoint.Around2D(15f);
                        victim = new Ped(victimPos);
                        victim.IsPersistent = true;
                        victim.BlockPermanentEvents = true;
                        victim.Tasks.Wander();
                        JMCommonLib.PlayPedAnimation(suspect, "amb@world_human_binoculars@male@idle_a", "idle_c", -1f, AnimationFlags.Loop);
                        break;
                        
                    case ActivityType.Prostitution:
                        // Setup prostitution scenario
                        SetupProstitutionScenario();
                        break;
                }
            }
            catch (Exception ex)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered]: Error setting up activity: {ex.Message}");
                    LoggingManager.Log($"JM Callouts Remastered [ERROR]: Activity setup error: {ex.Message}");
                }
            }
        }
        
        private void SetupProstitutionScenario()
        {
            try
            {
                // Prostitute models
                string[] prostitutePedModels = new string[] 
                { 
                    "s_f_y_hooker_01", 
                    "s_f_y_hooker_02", 
                    "s_f_y_hooker_03",
                    "mp_f_stripperlite",
                    "a_f_y_bevhills_01"
                };
                
                // Client models
                string[] clientPedModels = new string[]
                {
                    "a_m_m_business_01",
                    "a_m_y_business_01",
                    "g_m_y_salvagoon_01",
                    "a_m_m_beach_01",
                    "a_m_y_genstreet_01"
                };
                
                // Vehicle models
                string[] vehicleModels = new string[]
                {
                    "ORACLE",
                    "ORACLE2",
                    "FUGITIVE",
                    "WASHINGTON",
                    "TAILGATER",
                    "SCHAFTER2",
                    "COGNOSCENTI",
                    "PREMIER"
                };
                
                // Spawn vehicle at a discreet location
                Vector3 vehicleSpawn = World.GetNextPositionOnStreet(spawnpoint);
                clientVehicle = new Vehicle(vehicleModels[random.Next(vehicleModels.Length)], vehicleSpawn);
                clientVehicle.IsPersistent = true;
                clientVehicle.IsSirenOn = false;
                clientVehicle.IsSirenSilent = true;
                
                // Spawn client in driver seat
                client = new Ped(clientPedModels[random.Next(clientPedModels.Length)], clientVehicle.GetOffsetPositionFront(2f), 0f);
                client.IsPersistent = true;
                client.BlockPermanentEvents = true;
                client.WarpIntoVehicle(clientVehicle, -1);
                
                // Delete original suspect and respawn as prostitute
                if (suspect != null && suspect.Exists())
                {
                    suspect.Delete();
                }
                
                // Spawn prostitute near vehicle
                suspect = new Ped(prostitutePedModels[random.Next(prostitutePedModels.Length)], vehicleSpawn.Around2D(2.5f), 0f);
                suspect.IsPersistent = true;
                suspect.BlockPermanentEvents = true;
                
                // Prostitute gets into passenger seat
                suspect.Tasks.EnterVehicle(clientVehicle, 8000, 0);
                
                // Update blip to vehicle
                vehicleBlip = clientVehicle.AttachBlip();
                vehicleBlip.Color = System.Drawing.Color.Purple;
                vehicleBlip.IsRouteEnabled = true;
                
                // Start cruising behavior
                GameFiber.Sleep(3000); // Wait for prostitute to get in
                
                if (suspect.IsInVehicle(clientVehicle, false))
                {
                    vehicleIsCruising = true;
                    StartCruising();
                }
                
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Prostitution scenario setup complete - vehicle is cruising");
                    LoggingManager.Log("JM Callouts Remastered Log: Prostitution scenario - cruising started");
                }
            }
            catch (Exception ex)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered]: Error setting up prostitution scenario: {ex.Message}");
                    LoggingManager.Log($"JM Callouts Remastered [ERROR]: Prostitution setup error: {ex.Message}");
                }
            }
        }
        
        private void StartCruising()
        {
            cruisingFiber = GameFiber.StartNew(delegate
            {
                try
                {
                    while (vehicleIsCruising && clientVehicle.Exists() && client.Exists())
                    {
                        if (client.IsInVehicle(clientVehicle, false))
                        {
                            // Drive around randomly at slow speed
                            client.Tasks.CruiseWithVehicle(clientVehicle, 15f, VehicleDrivingFlags.Normal);
                            
                            // Add random animations for realism
                            if (random.Next(0, 100) < 10) // 10% chance per cycle
                            {
                                JMCommonLib.PlayPedAnimation(suspect, "mini@strip_club@idles@stripper", "stripper_idle_02", 3000, AnimationFlags.UpperBodyOnly);
                            }
                        }
                        
                        GameFiber.Sleep(8000); // Update every 8 seconds
                    }
                }
                catch (Exception ex)
                {
                    if (Settings.EnableDebugLogging)
                    {
                        Game.LogTrivial($"[JM Callouts Remastered]: Error in cruising fiber: {ex.Message}");
                    }
                }
            });
        }
        
        public override void OnCalloutNotAccepted()
        {
            Cleanup();
            base.OnCalloutNotAccepted();
        }
        
        public override void Process()
        {
            base.Process();
            
            if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }
            
            // For prostitution scenario, check distance to vehicle
            if (activity == ActivityType.Prostitution)
            {
                if (clientVehicle != null && clientVehicle.Exists())
                {
                    float distance = MainPlayer.DistanceTo(clientVehicle);
                    
                    // Display help text when close
                    if (distance <= 30f && distance > 15f && vehicleIsCruising)
                    {
                        Game.DisplayHelp("~y~Suspicious vehicle spotted~w~. Pull them over to investigate.", 100);
                    }
                    
                    // Check if player initiates traffic stop
                    if (distance <= 15f)
                    {
                        // Stop vehicle when player gets close
                        if (vehicleIsCruising && client.Exists())
                        {
                            vehicleIsCruising = false;
                            client.Tasks.CruiseWithVehicle(clientVehicle, 0f, VehicleDrivingFlags.StopAtDestination);
                            GameFiber.Sleep(1000);
                            
                            if (client.Exists() && clientVehicle.Exists())
                            {
                                NativeFunction.Natives.TASK_VEHICLE_TEMP_ACTION(client, clientVehicle, 27, 5000); // Stop and park
                            }
                            
                            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~y~Vehicle has stopped. Approach to investigate.");
                        }
                        
                        // Allow dialog when stopped and close
                        if (!vehicleIsCruising && distance <= 10f && Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                        {
                            counter++;
                            ProcessProstitutionDialog();
                        }
                    }
                }
            }
            else
            {
                // Original logic for other activities
                if (suspect != null && MainPlayer.DistanceTo(suspect) <= 10f)
                {
                    if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                    {
                        counter++;
                        
                        try
                        {
                            ProcessDialog();
                        }
                        catch (Exception ex)
                        {
                            if (Settings.EnableDebugLogging)
                            {
                                Game.LogTrivial($"[JM Callouts Remastered]: Error in dialog: {ex.Message}");
                                LoggingManager.Log($"JM Callouts Remastered [ERROR]: Dialog error: {ex.Message}");
                            }
                        }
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
                End();
            }
            
            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }
        }
        
        private void ProcessProstitutionDialog()
        {
            try
            {
                if (counter == 1)
                {
                    Game.DisplaySubtitle("~b~You~w~: Good evening. License and registration, please.");
                }
                else if (counter == 2)
                {
                    if (client.Exists())
                    {
                        JMCommonLib.TurnPedToPlayer(client);
                        Game.DisplaySubtitle("~o~Client~w~: Uh... sure, officer. Is there a problem?");
                        JMCommonLib.PlayPedAnimation(client, "missheist_agency3aig_24", "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                    }
                }
                else if (counter == 3)
                {
                    Game.DisplaySubtitle("~b~You~w~: What are you two doing out here at this hour?");
                }
                else if (counter == 4)
                {
                    if (suspect.Exists())
                    {
                        Game.DisplaySubtitle("~y~Prostitute~w~: We're just... talking, officer. Nothing wrong with that.");
                        JMCommonLib.PlayPedAnimation(suspect, "anim@amb@casino@brawl@fights@argue@", "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.UpperBodyOnly);
                    }
                }
                else if (counter == 5)
                {
                    if (client.Exists())
                    {
                        Game.DisplaySubtitle("~o~Client~w~: Yeah, she's an old friend. Just catching up.");
                        JMCommonLib.PlayPedAnimation(client, "amb@world_human_cop_idles@male@idle_a", "idle_a", -1f, AnimationFlags.Loop);
                    }
                }
                else if (counter == 6)
                {
                    Game.DisplaySubtitle("~b~You~w~: Step out of the vehicle, both of you. We need to talk.");
                }
                else if (counter == 7)
                {
                    // Trigger outcome based on randomly selected type
                    TriggerProstitutionOutcome();
                }
            }
            catch (Exception ex)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered]: Error in prostitution dialog: {ex.Message}");
                    LoggingManager.Log($"JM Callouts Remastered [ERROR]: Prostitution dialog error: {ex.Message}");
                }
            }
        }
        
        private void TriggerProstitutionOutcome()
        {
            Game.DisplaySubtitle("Conversation ended. Deal with the situation as you see fit.");
            
            try
            {
                switch (outcome)
                {
                    case OutcomeType.Compliant:
                        // Both exit vehicle and comply
                        if (suspect.Exists())
                        {
                            suspect.Tasks.LeaveVehicle(LeaveVehicleFlags.None);
                        }
                        if (client.Exists())
                        {
                            client.Tasks.LeaveVehicle(LeaveVehicleFlags.None);
                        }
                        
                        GameFiber.Sleep(2000);
                        
                        if (suspect.Exists())
                        {
                            suspect.Tasks.PutHandsUp(10000, MainPlayer);
                        }
                        if (client.Exists())
                        {
                            client.Tasks.PutHandsUp(10000, MainPlayer);
                        }
                        
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~g~Both suspects are cooperating. Issue citations or make arrests.");
                        Game.DisplaySubtitle("~o~Client~w~: Okay, okay! We'll cooperate! Please don't arrest us!");
                        break;
                        
                    case OutcomeType.Nervous:
                        // Prostitute exits and flees on foot, client tries to drive away
                        if (suspect.Exists())
                        {
                            suspect.Tasks.LeaveVehicle(LeaveVehicleFlags.LeaveDoorOpen);
                            GameFiber.Sleep(1000);
                            Game.DisplaySubtitle("~y~Prostitute~w~: I'm not going back to jail!");
                            suspect.Tasks.ReactAndFlee(MainPlayer);
                            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuitHandle, suspect);
                        }
                        
                        GameFiber.Sleep(500);
                        
                        if (client.Exists() && clientVehicle.Exists())
                        {
                            Game.DisplaySubtitle("~o~Client~w~: I'm outta here!");
                            client.Tasks.CruiseWithVehicle(clientVehicle, 35f, VehicleDrivingFlags.Emergency);
                            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuitHandle, client);
                        }
                        
                        LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuitHandle, true);
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~r~Suspects are fleeing! Pursuit initiated!");
                        break;
                        
                    case OutcomeType.Defensive:
                        // Both exit and argue but eventually comply
                        if (suspect.Exists())
                        {
                            suspect.Tasks.LeaveVehicle(LeaveVehicleFlags.None);
                        }
                        if (client.Exists())
                        {
                            client.Tasks.LeaveVehicle(LeaveVehicleFlags.None);
                        }
                        
                        GameFiber.Sleep(2000);
                        
                        Game.DisplaySubtitle("~y~Prostitute~w~: This is harassment! You can't prove anything!");
                        if (suspect.Exists())
                        {
                            JMCommonLib.PlayPedAnimation(suspect, "anim@mp_player_intcelebrationmale@finger", "finger", -1f, AnimationFlags.Loop);
                        }
                        
                        GameFiber.Sleep(3000);
                        
                        Game.DisplaySubtitle("~o~Client~w~: Whatever, man. Just give us a ticket and let us go.");
                        
                        GameFiber.Sleep(2000);
                        
                        if (suspect.Exists())
                        {
                            suspect.Tasks.PutHandsUp(5000, MainPlayer);
                        }
                        if (client.Exists())
                        {
                            client.Tasks.PutHandsUp(5000, MainPlayer);
                        }
                        
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~y~Suspects are uncooperative but complying under protest.");
                        break;
                        
                    case OutcomeType.Flee:
                        // Client attempts to run player over, prostitute bails out
                        if (suspect.Exists())
                        {
                            suspect.Tasks.LeaveVehicle(LeaveVehicleFlags.LeaveDoorOpen | LeaveVehicleFlags.BailOut);
                            Game.DisplaySubtitle("~y~Prostitute~w~: Get us out of here!");
                        }
                        
                        if (client.Exists() && clientVehicle.Exists())
                        {
                            Game.DisplaySubtitle("~o~Client~w~: Get out of my way, cop!");
                            client.Tasks.CruiseWithVehicle(clientVehicle, 50f, VehicleDrivingFlags.Emergency | VehicleDrivingFlags.DriveAroundVehicles);
                            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuitHandle, client);
                        }
                        
                        GameFiber.Sleep(1500);
                        
                        if (suspect.Exists())
                        {
                            suspect.Tasks.ReactAndFlee(MainPlayer);
                            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuitHandle, suspect);
                        }
                        
                        LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuitHandle, true);
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~r~Vehicle pursuit initiated! Use caution!");
                        break;
                        
                    case OutcomeType.Aggressive:
                        // Client opens fire from vehicle, prostitute exits and attacks
                        Game.DisplaySubtitle("~o~Client~w~: You picked the wrong car, cop!");
                        
                        if (client.Exists())
                        {
                            client.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 500, true);
                            GameFiber.Sleep(500);
                            client.Tasks.FightAgainst(MainPlayer);
                            client.Armor = 200;
                        }
                        
                        GameFiber.Sleep(800);
                        
                        if (suspect.Exists())
                        {
                            suspect.Tasks.LeaveVehicle(LeaveVehicleFlags.LeaveDoorOpen);
                            GameFiber.Sleep(1000);
                            Game.DisplaySubtitle("~y~Prostitute~w~: I got your back, baby!");
                            suspect.Inventory.GiveNewWeapon(new string[] { "WEAPON_KNIFE", "WEAPON_PISTOL" }[random.Next(0, 2)], 200, true);
                            suspect.Tasks.FightAgainst(MainPlayer);
                            suspect.Armor = 150;
                        }
                        
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~r~Suspects are armed and hostile! Officer needs assistance!");
                        
                        // Auto-request backup
                        GameFiber.StartNew(delegate
                        {
                            GameFiber.Sleep(2000);
                            PolicingRedefined.API.BackupDispatchAPI.RequestCode3Backup();
                            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("ASSISTANCE_REQUIRED SHOTS_FIRED");
                        });
                        break;
                }
            }
            catch (Exception ex)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered]: Error triggering prostitution outcome: {ex.Message}");
                    LoggingManager.Log($"JM Callouts Remastered [ERROR]: Prostitution outcome error: {ex.Message}");
                }
            }
        }
        
        private void ProcessDialog()
        {
            if (counter == 1)
            {
                JMCommonLib.TurnPedToPlayer(suspect);
                Game.DisplaySubtitle($"~b~You~w~: Excuse me, {malefemale}. Can I speak with you for a moment?");
            }
            else if (counter == 2)
            {
                ShowActivitySpecificDialog();
            }
            else if (counter == 3)
            {
                JMCommonLib.PlayPedAnimation(suspect, "rcmjosh1", "idle", -1f, AnimationFlags.Loop);
                Game.DisplaySubtitle($"~b~You~w~: We received reports of suspicious activity in this area. What are you doing here?");
            }
            else if (counter == 4)
            {
                ShowOutcomeSpecificResponse();
            }
            else if (counter == 5)
            {
                TriggerOutcome();
            }
        }
        
        private void ShowActivitySpecificDialog()
        {
            switch (activity)
            {
                case ActivityType.Lookout:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_binoculars@male@idle_b"), "idle_f", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Oh! Officer! I'm just... bird watching.");
                    break;
                    
                case ActivityType.DrugDeal:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: I'm just meeting a friend, officer. Nothing illegal.");
                    break;
                    
                case ActivityType.CarTheft:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle("~y~Suspect~w~: This is my car, officer. I just locked my keys inside.");
                    break;
                    
                case ActivityType.Vandalism:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: I'm just checking out the area, officer. Is that a crime?");
                    break;
                    
                case ActivityType.Trespassing:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_guard_patrol@male@idle_a"), "idle_b", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: I'm waiting for someone. I didn't know I wasn't supposed to be here.");
                    break;
                    
                case ActivityType.Stalking:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle("~y~Suspect~w~: What? I'm not doing anything. Just walking around.");
                    break;
            }
        }
        
        private void ShowOutcomeSpecificResponse()
        {
            switch (outcome)
            {
                case OutcomeType.Compliant:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_cop_idles@male@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: I understand, officer. I'm sorry if I caused any concern. Here's my ID.");
                    break;
                    
                case OutcomeType.Nervous:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("mp_player_int_upper_face_palm"), "mp_player_int_face_palm", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Look, I... *nervous* I didn't mean any trouble. I'll leave, okay?");
                    break;
                    
                case OutcomeType.Defensive:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: This is harassment! I have rights! I'm not doing anything wrong!");
                    break;
                    
                case OutcomeType.Flee:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Oh shit! I gotta go!");
                    break;
                    
                case OutcomeType.Aggressive:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_02", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Back off, pig! You don't know who you're messing with!");
                    break;
            }
        }
        
        private void TriggerOutcome()
        {
            Game.DisplaySubtitle("Conversation ended. Deal with the situation as you see fit.");
            
            switch (outcome)
            {
                case OutcomeType.Compliant:
                    suspect.Tasks.PutHandsUp(10000, MainPlayer);
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~g~Suspect is cooperating. Run their information.");
                    break;
                    
                case OutcomeType.Nervous:
                    // 50/50 chance they might run or comply
                    if (random.Next(0, 2) == 0)
                    {
                        suspect.Tasks.PutHandsUp(5000, MainPlayer);
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~y~Suspect appears nervous but complying.");
                    }
                    else
                    {
                        GameFiber.Sleep(1000);
                        suspect.Tasks.ReactAndFlee(MainPlayer);
                        LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuitHandle, suspect);
                        LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuitHandle, true);
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~r~Suspect is fleeing!");
                    }
                    break;
                    
                case OutcomeType.Defensive:
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@mp_player_intcelebrationmale@finger"), "finger", -1f, AnimationFlags.Loop);
                    GameFiber.Sleep(2000);
                    suspect.Tasks.Wander();
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~y~Suspect is uncooperative but walking away.");
                    break;
                    
                case OutcomeType.Flee:
                    suspect.Tasks.ReactAndFlee(MainPlayer);
                    LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuitHandle, suspect);
                    LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuitHandle, true);
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~r~Suspect is fleeing on foot!");
                    
                    // Add contraband for realism
                    suspect.Inventory.GiveNewWeapon(new string[] { "WEAPON_KNIFE", "WEAPON_PISTOL" }[random.Next(0, 2)], 100, false);
                    break;
                    
                case OutcomeType.Aggressive:
                    suspect.Inventory.GiveNewWeapon(new string[] { "WEAPON_COMBATPISTOL", "WEAPON_KNIFE", "WEAPON_BAT" }[random.Next(0, 3)], 500, true);
                    suspect.Tasks.FightAgainst(MainPlayer);
                    suspect.Armor = 150;
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~r~Suspect is attacking! Take cover!");
                    
                    // Backup arrives if things go south
                    GameFiber.StartNew(delegate
                    {
                        GameFiber.Sleep(3000);
                        PolicingRedefined.API.BackupDispatchAPI.RequestCode3Backup();
                        LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("ASSISTANCE_REQUIRED");
                    });
                    break;
            }
        }
        
        public override void End()
        {
            Cleanup();
            
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Suspicious Activity", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            
            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspicious activity investigated.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Suspicious Activity is Code 4!");
                LoggingManager.Log("JM Callouts Remastered Log: Suspicious Activity - Code 4");
            }
            
            base.End();
        }
        
        private void Cleanup()
        {
            try
            {
                // Stop cruising fiber
                if (cruisingFiber != null && cruisingFiber.IsAlive)
                {
                    vehicleIsCruising = false;
                    cruisingFiber.Abort();
                }
                
                if (suspect != null && suspect.Exists()) suspect.Dismiss();
                if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();
                if (nearbyVehicle != null && nearbyVehicle.Exists()) nearbyVehicle.Dismiss();
                if (victim != null && victim.Exists()) victim.Dismiss();
                if (client != null && client.Exists()) client.Dismiss();
                if (clientVehicle != null && clientVehicle.Exists()) clientVehicle.Dismiss();
                if (vehicleBlip != null && vehicleBlip.Exists()) vehicleBlip.Delete();
            }
            catch (Exception ex)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered]: Error during cleanup: {ex.Message}");
                }
            }
        }
    }
}