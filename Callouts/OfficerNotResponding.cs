using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Officer Not Responding", CalloutProbability.Medium, "Offier Not Responding to radio calls", "Code 2", "LSPD")]

    public class OfficerNotResponding : Callout
    {
        private static readonly string[] theCop = new string[] { "s_m_y_cop_01" };
        private static readonly string[] policeVehicle = new string[] { "police", "police2", "police3", "police4", "police5", "sheriff", "sheriff2" };
        private static Vector3 copSpawn;
        private static Vector3 vehicleSpawn;
        private static float copHeading;
        private static float vehicleHeading;



        public override bool OnBeforeCalloutDisplayed()
        {
            copSpawn = new();
            copHeading = 0f;
            vehicleSpawn = new();
            vehicleHeading = 0f;
            ShowCalloutAreaBlipBeforeAccepting(copSpawn, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JM_Callouts_Officer_Not_Responding", copSpawn);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A police officer is not responding to radio calls. Please check on their status.");
            CalloutMessage = "Officer Not Responding";
            CalloutPosition = copSpawn;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {


            return base.OnCalloutAccepted();
        }
    }
}
