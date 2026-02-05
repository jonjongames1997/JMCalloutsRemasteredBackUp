using CalloutInterfaceAPI;
using JMCalloutsRemastered.Stuff;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Abandoned Vehicle On RailRoad Tracks", CalloutProbability.Medium, "Reports of an abandoned vehicle on tracks", "Code 2", "LSPD")]

    public class AbandonedCarOnRailroadTracks : Callout
    {
        private static Vehicle vehicle;
        private static Blip vehicleBlip;
        private static Vector3 spawnpoint;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(222.25f, -2401.46f, 8.10f), // Place Place
                new(456.48f, -1648.28f, 28.56f), // Innocence Blvd
                new(547.26f, -1423.92f, 28.65f), // Capital Blvd
                new(2719.48f, 3900.61f, 43.06f), // Near Maude's House
                new(2839.44f, 4436.06f, 48.93f),
                new(3012.24f, 4154.55f, 58.57f),
                new(1937.51f, 1971.20f, 66.44f),
                new(2662.52f, 284.24f, 94.59f),
                new(-231.55f, -1431.56f, 31.37f),
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Reports of an abandoned vehicle on train tracks.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Abandoned_Vehicle_On_Railroad_Tracks", spawnpoint);
            CalloutMessage = "Abandoned Vehicle Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Trespassing On Railroad Property callout accepted!");
                LoggingManager.Log("JM Callouts Remastered [LOG]: Abandoned Vehicle On Railroad Tracks callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "Abandoned Vehicle On Railroad Tracks", "~b~Dispatch~w~: Vehicle Spotted. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", spawnpoint);


            vehicle = new Vehicle(spawnpoint)
            {
                IsPersistent = true,
                IsStolen = false,
            };
            vehicle.IsValid();
            vehicle.Exists();

            vehicleBlip = vehicle.AttachBlip();
            vehicleBlip.Color = System.Drawing.Color.Chocolate;
            vehicleBlip.IsRouteEnabled = true;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (vehicle != null && vehicle.Exists()) vehicle.Delete();
            if (vehicleBlip != null && vehicleBlip.Exists()) vehicleBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (Game.IsKeyDown(System.Windows.Forms.Keys.Multiply))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestTowServiceBackup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Abandoned Vehicle On Railroad Tracks", "~b~You~w~: Dispatch, I have inspected the vehicle. Requesting a tow truck to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Tow_Truck_Audio");
                if (Settings.EnableDebugLogging)
                {
                    LoggingManager.Log("JMCallouts Remastered [LOG]: Tow truck requested");
                }
                else
                {
                    Settings.EnableDebugLogging = false;
                }
            }

            if(MainPlayer.DistanceTo(vehicle) <= 10f)
            {
                if (Settings.HelpMessages)
                {
                    Game.DisplayHelp("Inspect the vehicle then call a tow.");
                }
                else
                {
                    Settings.HelpMessages = false;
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
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Abandoned Vehicle On Railroad Tracks callout ended by player.");
                    LoggingManager.Log("JM Callouts Remastered [LOG]: Abandoned Vehicle On Railroad Tracks callout ended by player.");
                }
                else
                {
                    Settings.EnableDebugLogging = false;
                }

                End();
            }

            if (Settings.EndCalloutAutomatically)
            {
                End();
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("Callout Ended Automatically. Callout: [JM Callouts] Abandoned Car On Railroad Tracks");
                    LoggingManager.Log("[LOG]: JM Callouts - Callout Ended Automatically. You can disable this in the ini.");
                }
                else
                {
                    Settings.EnableDebugLogging = false;
                }
            }
            else
            {
                Settings.EndCalloutAutomatically = false;
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("To enable this feature [End Callout Automatically], You need to enable it in the ini.");
                    LoggingManager.Log("[LOG]: To enable this feature [End Callout Automatically], You need to enable it in the ini.");
                }
                else
                {
                    Settings.EnableDebugLogging = false;
                }
            }

            base.Process();
        }

        public override void End()
        {
            base.End();
            if (vehicle != null && vehicle.Exists()) vehicle.Delete();
            if (vehicleBlip != null && vehicleBlip.Exists()) vehicleBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Abandoned Vehicle On Railroad Tracks", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            
            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Abandoned Vehicle On Railroad Tracks is code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Abandoned Vehicle On Railroad Tracks is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }

    }
}
