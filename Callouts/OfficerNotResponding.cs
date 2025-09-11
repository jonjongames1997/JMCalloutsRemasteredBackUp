using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Officer Not Responding", CalloutProbability.Medium, "Offier Not Responding to radio calls", "Code 2", "LSPD")]

    public class OfficerNotResponding : Callout
    {
        private static readonly string[] pedList = { "s_m_y_cop_01", "s_f_y_cop_01", "csb_cop", "s_f_y_sheriff_01", "s_m_y_sheriff_01" };
        private static readonly string[] policeVehicle = { "police", "police2", "police3", "sheriff", "sheriff2"};
        private static Vector3 Spawnpoint;
        private static Vector3 copSpawn;
        private static Vector3 vehicleSpawn;
        private static float copHeading;
        private static float vehicleHeading;
        private static Ped theCop;
        private static Vehicle copVehicle;
        private static Blip copBlip;
        private static Blip vehicleBlip;
        private static Ped suspect;
        private static Blip suspectBlip;
        private static Vehicle suspectVehicle;
        private static Blip suspectVehicleBlip;
        private static Vector3 SuspectSpawn;
        private static Vector3 SuspectVehicleSpawn;
        private static float suspectHeading;
        private static float suspectVehicleHeading;
        private static LHandle Pursuit;
        private static bool pursuitActive = false;


        public override bool OnBeforeCalloutDisplayed()
        {
            Spawnpoint = new(570.12f, -1756.44f, 29.17f);
            copSpawn = new(570.12f, -1756.44f, 29.17f);
            copHeading = 356.94f;
            vehicleSpawn = new(572.64f, -1735.24f, 29.24f);
            vehicleHeading = 243.26f;
            SuspectSpawn = new(536.48f, -1783.37f, 28.62f);
            suspectHeading = 21.27f;
            SuspectVehicleSpawn = new(536.48f, -1783.37f, 28.62f);
            suspectVehicleHeading = 21.27f;
            ShowCalloutAreaBlipBeforeAccepting(copSpawn, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_OFFICER_DOWN_05", copSpawn);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A police officer is not responding to radio calls. Please check on their status.");
            CalloutMessage = "Officer Not Responding";
            CalloutPosition = copSpawn;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("JMCallouts [LOG]: Officer Not Responding callout accepted.");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~y~Officer Not Responding~w~", "~b~Dispatch~w~: A police officer is not responding to radio calls. Please check on their status.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JM_Callouts_Officer_Not_Responding_Audio", copSpawn);

            suspect = new Ped("ig_agatha", SuspectSpawn, suspectHeading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();
            suspect.WarpIntoVehicle(suspectVehicle, -1);
            suspect.Tasks.CruiseWithVehicle(suspectVehicle, 60f, VehicleDrivingFlags.Emergency);

            theCop = new Ped(pedList[new Random().Next((int)pedList.Length)], copSpawn, 0f);
            theCop.BlockPermanentEvents = true;
            theCop.IsPersistent = true;
            theCop.IsValid();

            NativeFunction.Natives.APPLY_PED_DAMAGE_PACK(theCop, "RunOverByVehicle", 1f, 1f);
            theCop.Kill();
            theCop.IsPersistent = true;
            theCop.IsValid();
            theCop.BlockPermanentEvents = true;

            theCop.AttachBlip();
            copBlip.IsRouteEnabled = true;


            // Ensure the cop vehicle exists and is valid
            if (copVehicle != null && copVehicle.IsValid())
            {
                // Turn on emergency lights
                copVehicle.IsSirenOn = true; // Activates the siren and emergency lights
                copVehicle.IsSirenSilent = true; // Keeps the siren silent while lights are active (optional)
            }
            else
            {
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~r~ERROR~w~", "Cop Vehicle is null or invalid. Cannot enable emergency lights. Check JMCalloutsRemastered.log for details.");
                Game.LogTrivial("copVehicle is null or invalid. Cannot enable emergency lights.");
                LoggingManager.Log("copVehicle is null or invalid. Cannot enable emergency lights.");
            }

            copVehicle = new Vehicle(policeVehicle[new Random().Next((int)policeVehicle.Length)], vehicleSpawn, 0f);
            copVehicle.IsPersistent = true;

            vehicleBlip = copVehicle.AttachBlip();
            vehicleBlip.Color = System.Drawing.Color.Blue;

            copBlip = theCop.AttachBlip();
            copBlip.Color = System.Drawing.Color.LightBlue;

            suspectBlip = suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.Red;



            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if(theCop)
            {
                theCop.Delete();
            }
            if (copVehicle)
            {
                copVehicle.Delete();
            }
            if (copBlip)
            {
                copBlip.Delete();
            }
            if (vehicleBlip)
            {
                vehicleBlip.Delete();
            }

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            Game.LogTrivial("JMCallouts [LOG]: Officer Not Responding callout accepted.");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~y~Officer Not Responding~w~", "~b~Dispatch~w~: A police officer is not responding to radio calls. Please check on their status.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_3_Audio", copSpawn);

            if (Game.IsKeyDown(Settings.CallAmbulanceKey))
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Call_Ambulance_Audio");
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~b~Dispatch Center~w~", "~b~Dispatch~w~: An ambulance has been called to the scene.");
            }

            if (Game.IsKeyDown(Settings.CallCoronerKey))
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Call_Coroner_Audio");
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~b~Dispatch Center~w~", "~b~Dispatch~w~: A coroner has been called to the scene.");
            }
            try
            {
                if (MainPlayer.DistanceTo(theCop) < 10f)
                {
                    Game.DisplayHelp("Press ~y~" + Settings.CallAmbulanceKey.ToString() + "~w~ to call for an ambulance or press " + Settings.CallCoronerKey.ToString() + "to call a coroner.", 5000);
                }
                if (pursuitActive == false)
                {
                    LSPD_First_Response.Mod.API.Functions.CreatePursuit();
                    LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(Pursuit, suspect);
                    LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(Pursuit, true);
                    pursuitActive = true;
                    LSPD_First_Response.Mod.API.Functions.IsPursuitTacticsModeEnabled(Pursuit);
                    LSPD_First_Response.Mod.API.Functions.RequestBackup(Spawnpoint, LSPD_First_Response.EBackupResponseType.Pursuit, LSPD_First_Response.EBackupUnitType.LocalUnit);
                    LSPD_First_Response.Mod.API.Functions.RequestBackup(Spawnpoint, LSPD_First_Response.EBackupResponseType.Pursuit, LSPD_First_Response.EBackupUnitType.StateUnit);
                    LSPD_First_Response.Mod.API.Functions.RequestBackup(Spawnpoint, LSPD_First_Response.EBackupResponseType.Pursuit, LSPD_First_Response.EBackupUnitType.AirUnit);
                }
            }
            catch (Exception ex)
            {
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JM Callouts Remastered", "~r~ERROR~w~", "An error occurred while trying to start the pursuit. Check JMCalloutsRemastered.log for details.");
                Game.LogTrivial("JMCallouts [ERROR]: An error occurred while trying to start the pursuit. " + ex.Message);
                LoggingManager.Log("An error occurred while trying to start the pursuit. " + ex.Message, LoggingManager.LogLevel.Error);
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                bool missionMessages = Settings.MissionMessages;
                if (missionMessages == true)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    missionMessages = false;
                    return;
                }
                
                End();
            }


            base.Process();
        }

        public override void End()
        {
            if(theCop)
            {
                theCop.Delete();
            }
            if (copVehicle)
            {
                copVehicle.Delete();
            }
            if (copBlip)
            {
                copBlip.Delete();
            }
            if (vehicleBlip)
            {
                vehicleBlip.Delete();
            }

            Game.LogTrivial("JMCallouts [LOG]: Officer Not Responding callout ended.");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~y~Officer Not Responding~w~", "~b~You~w~: Dispatch, show me back 10-8.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();
            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Return back to patrol.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            base.End();
        }
    }
}
