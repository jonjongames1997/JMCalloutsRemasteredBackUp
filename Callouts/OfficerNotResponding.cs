using CalloutInterfaceAPI;
using LSPD_First_Response.Engine;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Officer Not Responding", CalloutProbability.Medium, "Offier Not Responding to radio calls", "Code 2", "LSPD")]

    public class OfficerNotResponding : Callout
    {
        private static readonly string[] pedList = new string[] { "s_m_y_cop_01", "s_f_y_cop_01", "csb_cop", "s_f_y_sheriff_01", "s_m_y_sheriff_01" };
        private static readonly string[] policeVehicle = new string[] { "police", "police2", "police3", "police4", "police5", "sheriff", "sheriff2" };
        private static Vector3 copSpawn;
        private static Vector3 vehicleSpawn;
        private static float copHeading;
        private static float vehicleHeading;
        private static Ped theCop;
        private static Vehicle copVehicle;
        private static Blip copBlip;
        private static Blip vehicleBlip;



        public override bool OnBeforeCalloutDisplayed()
        {
            copSpawn = new(567.35f, -1766.32f, 29.15f);
            copHeading = 151.18f;
            vehicleSpawn = new(564.11f, -1757.92f, 29.16f);
            vehicleHeading = 151.23f;
            ShowCalloutAreaBlipBeforeAccepting(copSpawn, 100f);
            if (Settings.BlueLineDispatch)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_OFFICER_DOWN_05", copSpawn);
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JM_Callouts_Officer_Not_Responding", copSpawn);
            }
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

            theCop = new Ped(pedList[new Random().Next((int)pedList.Length)], copSpawn, 0f);
            theCop.BlockPermanentEvents = true;
            theCop.IsPersistent = true;
            theCop.IsValid();

            NativeFunction.Natives.APPLY_PED_DAMAGE_PACK(theCop, "RunOverByVehicle", 1f, 1f);
            theCop.Kill();
            theCop.FatalInjuryHealthThreshold = 0.1f; // Set the health threshold for fatal injury
            theCop.IsPersistent = true;
            theCop.IsValid();
            theCop.BlockPermanentEvents = true;


            // Ensure the cop vehicle exists and is valid
            if (copVehicle != null && copVehicle.IsValid())
            {
                // Turn on emergency lights
                copVehicle.IsSirenOn = true; // Activates the siren and emergency lights
                copVehicle.IsSirenSilent = true; // Keeps the siren silent while lights are active (optional)
            }
            else
            {
                Game.LogTrivial("copVehicle is null or invalid. Cannot enable emergency lights.");
                LoggingManager.Log("copVehicle is null or invalid. Cannot enable emergency lights.");
            }

            copVehicle = new Vehicle(policeVehicle[new Random().Next((int)policeVehicle.Length)], copSpawn, 0f);
            copVehicle.IsPersistent = true;
            copVehicle.IsEngineOn = true; // Ensure the vehicle engine is on

            vehicleBlip = copVehicle.AttachBlip();
            vehicleBlip.Color = System.Drawing.Color.Blue;
            vehicleBlip.IsRouteEnabled = false; // Disable route for the vehicle blip
            vehicleBlip.Name = "Police Vehicle";

            copBlip = theCop.AttachBlip();
            copBlip.Color = System.Drawing.Color.LightBlue;
            copBlip.IsRouteEnabled = true; // Enable route for the cop blip
            copBlip.Name = "Officer";



            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if(theCop != null && theCop.IsValid())
            {
                theCop.Delete();
            }
            if (copVehicle != null && copVehicle.IsValid())
            {
                copVehicle.Delete();
            }
            if (copBlip != null && copBlip.IsValid())
            {
                copBlip.Delete();
            }
            if (vehicleBlip != null && vehicleBlip.IsValid())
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

            if(MainPlayer.DistanceTo(theCop) < 10f)
            {
                Game.DisplayHelp("Press ~y~" + Settings.CallAmbulanceKey.ToString() + "~w~ to call for an ambulance.", 5000);

                if (Game.IsKeyDown(Settings.CallAmbulanceKey))
                {
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Call_Ambulance_Audio");
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~b~Dispatch Center~w~", "~b~Dispatch~w~: An ambulance has been called to the scene.");
                }

                if (theCop.IsDead == true)
                {
                    Game.DisplayHelp("Press ~y~" + Settings.CallCoronerKey.ToString() + "~w~ to call for a coroner.", 5000);

                    if (Game.IsKeyDown(Settings.CallCoronerKey))
                    {
                        LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Call_Coroner_Audio");
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~b~Dispatch Center~w~", "~b~Dispatch~w~: A coroner has been called to the scene.");
                    }
                }
            }

            LoggingManager.Log("JMCallouts [LOG]: Officer Not Responding callout processing...");

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }


            base.Process();
        }

        public override void End()
        {
            if(theCop != null && theCop.IsValid())
            {
                theCop.Delete();
            }
            if (copVehicle != null && copVehicle.IsValid())
            {
                copVehicle.Delete();
            }
            if (copBlip != null && copBlip.IsValid())
            {
                copBlip.Delete();
            }
            if (vehicleBlip != null && vehicleBlip.IsValid())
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
