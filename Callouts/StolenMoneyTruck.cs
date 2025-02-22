using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Stolen Money Truck [BETA]", CalloutProbability.Medium, "Reports of a stolen money truck", "Code 3", "SAHP")]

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
            Game.LogTrivial("[JM Callouts Remastered Log]: Stolen Money Truck callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stolen Money Truck", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 3~w~.");

            if (Settings.HelpMessages == true)
            {
                Game.DisplayHelp("Press ~y~" + Settings.EndCall + "~w~ at anytime to end the callout");
            }
            else
            {
                Settings.HelpMessages = false;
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
            suspect1.Tasks.FightAgainst(MainPlayer);

            suspect2 = new Ped(spawnpoint);
            suspect2.IsValid();
            suspect2.WarpIntoVehicle(BankTruck, -2);
            suspect2.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 500, true);
            suspect2.IsPersistent = true;
            suspect2.BlockPermanentEvents = true;
            suspect2.Tasks.FightAgainst(MainPlayer);

            blip = suspect1.AttachBlip();
            blip.Color = System.Drawing.Color.Red;

            blip2 = suspect2.AttachBlip();
            blip2.Color = System.Drawing.Color.Red;

            VehicleBlip = BankTruck.AttachBlip();
            VehicleBlip.Color = System.Drawing.Color.Purple;

            pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect1);
            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect2);
            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
            pursuitCreated = true;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect1) suspect1.Delete();
            if (suspect2) suspect2.Delete();
            if (BankTruck) BankTruck.Delete();
            if (blip) blip.Delete();
            if (blip2) blip2.Delete();
            if (VehicleBlip) VehicleBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (MainPlayer.IsDead)
            {
                End();
            }

            if (Game.IsKeyDown(Settings.EndCall))
            {
                End();
            }

            base.Process();
        }

        public override void End()
        {
            bool flag = LSPD_First_Response.Mod.API.Functions.IsPedArrested(suspect1);
            if (flag)
            {
                Settings.Arrests++;
                Settings.Stats.SelectSingleNode("Stats/Arrest").InnerText = Settings.Arrests.ToString();
                Settings.Stats.Save(Settings.statsXMLPath);
            }
            bool flag2 = LSPD_First_Response.Mod.API.Functions.IsPedArrested(suspect2);
            if (flag2)
            {
                Settings.Arrests++;
                Settings.Stats.SelectSingleNode("Stats/Arrest").InnerText = Settings.Arrests.ToString();
                Settings.Stats.Save(Settings.statsXMLPath);
            }
            StatsManager.StatsDisplayUI();
            if (suspect1) suspect1.Dismiss();
            if (suspect2) suspect2.Dismiss();
            if (BankTruck) BankTruck.Dismiss();
            if (VehicleBlip) VehicleBlip.Delete();
            if (blip) blip.Delete();
            if (blip2) blip2.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stolen Money Truck", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            base.End();

            Game.LogTrivial("[JM Callouts Remastered Log]: Stolen Money Truck is Code 4!");
        }
    }
}
