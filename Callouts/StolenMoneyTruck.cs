using CalloutInterfaceAPI;
using System;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Stolen Money Truck", CalloutProbability.Medium, "Reports of a stolen money truck", "Code 3", "SAHP")]

    public class StolenMoneyTruck : Callout
    {
        private static readonly string[] moneyTruck = new string[] { "STOCKADE", "STOCKADE3" };
        private static readonly Random random = new Random(); // Reuse Random instance
        
        private Vehicle BankTruck;
        private Ped suspect1;
        private Ped suspect2;
        private Vector3 spawnpoint;
        private Blip blip;
        private Blip blip2;
        private Blip VehicleBlip;
        private LHandle pursuit;
        private bool pursuitCreated = false;
        
        // GPS tracking optimization
        private Vector3 lastTrackedPosition;
        private const float GPS_UPDATE_THRESHOLD = 10f;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(1000f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Stolen_Money_Truck_Callout_Audio_01");
            CalloutInterfaceAPI.Functions.SendMessage(this, "Security guard panic button went off");
            CalloutMessage = "Security officers being hijacked";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Stolen Money Truck callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stolen Money Truck", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 3~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                string endCallKey = Settings.EndCall.ToString(); // Cache ToString() result
                Game.DisplayHelp($"If you are having issues with using the ~y~{endCallKey}~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_3_Audio");

            // Create bank truck with optimized random selection
            BankTruck = new Vehicle(moneyTruck[random.Next(moneyTruck.Length)], spawnpoint);
            if (!BankTruck.IsValid())
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Failed to create bank truck!");
                }
                return false;
            }
            
            BankTruck.IsPersistent = true;
            BankTruck.IsStolen = true;
            BankTruck.FuelTankHealth = 100;
            
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Dispatch", "Loading ~g~Information~w~ of the ~o~LSPD Database~w~...");
            
            LSPD_First_Response.Mod.API.Functions.DisplayVehicleRecord(BankTruck, true);
            
            // Create suspect 1 (driver)
            suspect1 = new Ped(spawnpoint);
            if (!suspect1.IsValid())
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Failed to create suspect1!");
                }
                CleanupEntities();
                return false;
            }
            
            suspect1.WarpIntoVehicle(BankTruck, -1);
            suspect1.Inventory.GiveNewWeapon("WEAPON_PISTOL", 500, true);
            suspect1.IsPersistent = true;
            suspect1.BlockPermanentEvents = true;
            suspect1.Tasks.CruiseWithVehicle(BankTruck, 30f, VehicleDrivingFlags.FollowTraffic | VehicleDrivingFlags.AllowWrongWay);

            // Create suspect 2 (passenger)
            suspect2 = new Ped(spawnpoint);
            if (!suspect2.IsValid())
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Failed to create suspect2!");
                }
                CleanupEntities();
                return false;
            }
            
            suspect2.WarpIntoVehicle(BankTruck, 0);
            suspect2.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 500, true);
            suspect2.IsPersistent = true;
            suspect2.BlockPermanentEvents = true;

            // Create blips
            blip = suspect1.AttachBlip();
            blip.Color = System.Drawing.Color.Red;

            blip2 = suspect2.AttachBlip();
            blip2.Color = System.Drawing.Color.Red;

            VehicleBlip = BankTruck.AttachBlip();
            VehicleBlip.Color = System.Drawing.Color.Purple;
            VehicleBlip.IsRouteEnabled = true;
            
            // Initialize GPS tracking
            lastTrackedPosition = BankTruck.Position;

            // Create pursuit
            pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect1);
            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect2);
            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
            pursuitCreated = true;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            CleanupEntities();
            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            // Optimized GPS route tracking - only update when vehicle moves significantly
            if (VehicleBlip != null && VehicleBlip.Exists() && BankTruck != null && BankTruck.Exists())
            {
                float distanceMoved = Vector3.Distance(lastTrackedPosition, BankTruck.Position);
                
                if (distanceMoved > GPS_UPDATE_THRESHOLD)
                {
                    VehicleBlip.Position = BankTruck.Position;
                    lastTrackedPosition = BankTruck.Position;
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

            base.Process();
        }

        public override void End()
        {
            CleanupEntities();
            
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stolen Money Truck", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Stolen Money Truck is Code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }

            base.End();

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Stolen Money Truck is Code 4!");
            }
        }
        
        /// <summary>
        /// Centralized cleanup method to avoid code duplication
        /// </summary>
        private void CleanupEntities()
        {
            if (suspect1 != null && suspect1.Exists()) suspect1.Dismiss();
            if (suspect2 != null && suspect2.Exists()) suspect2.Dismiss();
            if (BankTruck != null && BankTruck.Exists()) BankTruck.Dismiss();
            if (VehicleBlip != null && VehicleBlip.Exists()) VehicleBlip.Delete();
            if (blip != null && blip.Exists()) blip.Delete();
            if (blip2 != null && blip2.Exists()) blip2.Delete();
        }
    }
}
