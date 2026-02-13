using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Stolen Money Truck", CalloutProbability.High, "Reports of a stolen money truck", "Code 3", "SAHP")]

    public class StolenMoneyTruck : Callout
    {
        private static readonly string[] moneyTruck = new string[] { "STOCKADE", "STOCKADE3" };
        private static Vehicle BankTruck;
        private static Ped suspect1;
        private static Ped suspect2;
        private static Vector3 spawnpoint;
        private static Blip blip;
        private static Blip blip2;
        private static Blip VehicleBlip;
        private static LHandle pursuit;
        private static bool pursuitCreated = false;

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
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_3_Audio");

            BankTruck = new Vehicle(moneyTruck[new Random().Next((int)moneyTruck.Length)], spawnpoint);
            BankTruck.IsPersistent = true;
            BankTruck.IsValid();
            BankTruck.IsStolen = true;
            BankTruck.FuelTankHealth = 100;
            

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Dispatch", "Loading ~g~Information~w~ of the ~o~LSPD Database~w~...");
            
            LSPD_First_Response.Mod.API.Functions.DisplayVehicleRecord(BankTruck, true);
            suspect1 = new Ped(spawnpoint);
            suspect1.IsValid();
            suspect1.WarpIntoVehicle(BankTruck, -1);
            suspect1.Inventory.GiveNewWeapon("WEAPON_PISTOL", 500, true);
            suspect1.IsPersistent = true;
            suspect1.BlockPermanentEvents = true;
            suspect1.Tasks.CruiseWithVehicle(BankTruck, 30f, VehicleDrivingFlags.FollowTraffic | VehicleDrivingFlags.AllowWrongWay);

            suspect2 = new Ped(spawnpoint);
            suspect2.IsValid();
            suspect2.WarpIntoVehicle(BankTruck, 0);
            suspect2.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 500, true);
            suspect2.IsPersistent = true;
            suspect2.BlockPermanentEvents = true;

            blip = suspect1.AttachBlip();
            blip.Color = System.Drawing.Color.Red;

            blip2 = suspect2.AttachBlip();
            blip2.Color = System.Drawing.Color.Red;

            VehicleBlip = BankTruck.AttachBlip();
            VehicleBlip.Color = System.Drawing.Color.Purple;
            VehicleBlip.IsRouteEnabled = true; // Enable GPS route to the vehicle

            pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect1);
            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect2);
            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
            pursuitCreated = true;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect1.Exists()) suspect1.Delete();
            if (suspect2.Exists()) suspect2.Delete();
            if (BankTruck.Exists()) BankTruck.Delete();
            if (blip.Exists()) blip.Delete();
            if (blip2.Exists()) blip2.Delete();
            if (VehicleBlip.Exists()) VehicleBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            // Update GPS route in real-time to track the moving vehicle
            if (VehicleBlip != null && VehicleBlip.Exists() && BankTruck != null && BankTruck.Exists())
            {
                // Continuously re-enable the GPS route to keep it active
                // and update the blip position to track the vehicle dynamically
                VehicleBlip.IsRouteEnabled = true;
                VehicleBlip.Position = BankTruck.Position;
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
            if (suspect1.Exists()) suspect1.Dismiss();
            if (suspect2.Exists()) suspect2.Dismiss();
            if (BankTruck.Exists()) BankTruck.Dismiss();
            if (VehicleBlip.Exists()) VehicleBlip.Delete();
            if (blip.Exists()) blip.Delete();
            if (blip2.Exists()) blip2.Delete();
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
    }
}
