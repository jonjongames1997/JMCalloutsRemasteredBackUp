using CalloutInterfaceAPI;
using GTA.Native;
using System.Threading;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Stolen Military Equipment", CalloutProbability.Medium, "Reports of stolen Military Equipment", "Code 3", "SWAT")]


    public class StolenMilitaryEquipment : Callout
    {
        private static readonly string[] militaryVehicles = new string[] { "APC", "BARRACKS", "BARRACKS2", "BARRACKS3", "BARRAGE", "CHERNOBOG", "CRUSADER", "HALFTRACK", "KHANJALI", "MINITANK", "RHINO", "SCARAB", "SCARAB2", "SCARAB3", "THRUSTER", "VETIR", "TRAILERSMALL2" };
        private static Vehicle militaryVehicle;
        private static Ped suspect;
        private static Vector3 spawnpoint;
        private static Blip blip;
        private static LHandle pursuit;
        private static bool pursuitCreated = false;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(500f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Stolen_Military_Vehicle_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "Reports of stolen military equipment");
            CalloutMessage = "Reports of stolen military equipment. Respond Code 3.";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Stolen Military Equipment callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stolen Military Equipment", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 3~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_3_Audio");

            militaryVehicle = new Vehicle(militaryVehicles[new Random().Next((int)militaryVehicles.Length)], spawnpoint)
            {
                IsPersistent = true,
            };
            militaryVehicle.IsValid();

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Dispatch", "Loading ~g~Information~w~ of the ~o~LSPD Database~w~...");
            LSPD_First_Response.Mod.API.Functions.DisplayVehicleRecord(militaryVehicle, true);

            suspect = new Ped(spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.WarpIntoVehicle(militaryVehicle, -1);
            suspect.Inventory.GiveNewWeapon("WEAPON_PISTOL_MK2", 500, true);
            suspect.IsValid();

            blip = suspect.AttachBlip();

            pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect);
            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
            pursuitCreated = true;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (militaryVehicle) militaryVehicle.Delete();
            if (suspect) suspect.Delete();
            if (blip) blip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                LSPD_First_Response.Mod.API.Functions.ForceEndPursuit(pursuit);
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }
        }

        public override void End()
        {
            base.End();
            if (suspect) suspect.Dismiss();
            if (militaryVehicle) militaryVehicle.Dismiss();
            if (blip) blip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stolen Construction Equipment", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "All units return to patrol", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            Game.LogTrivial("[JM Callouts Remastered Log]: Stolen Military Equipment is CODE 4!");
        }
    }
}
