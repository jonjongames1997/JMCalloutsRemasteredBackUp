using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Supervisor Requested", CalloutProbability.Medium, "An officer requesting supervisor", "Code 2", "LEO")]

    public class SupervisorRequested : Callout
    {
        private static Ped suspect;
        private static Ped cop1;
        private static Vehicle susVehicle;
        private static Vehicle copVehicle;
        private static Vector3 spawnpoint;
        private static Vector3 spawnpoint2;
        private static Vector3 spawnpoint3;
        private static float susheading;
        private static float copheading;
        private static float leovehicleHeading;
        private static readonly string[] emergencyVehicleList = new string[] { "POLICE", "POLICE2", "POLICE3", "SHERIFF", "SHERIFF2", "POLICE4", "FBI", "FBI2", "POLICEB", "PBUS", "PRANGER", "POLICET", "RIOT", "RIOT2", "LGUARD", "POLICEOLD1", "POLICEOLD2", "POLICET3", "POLIMPALER5", "POLIMAPLER6", "POLGAUNTLET", "POLICE5", "poldominator10", "poldorado", "polgreenwood", "polimpaler5", "polimpaler6", "polcaracara", "polcoquette4", "polfaction2", "polterminus" };
        private static int counter;
        private static string malefemale;
        private static string copGender;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new();
            susheading = 179.65f;
            spawnpoint2 = new();
            copheading = 202.65f;
            spawnpoint3 = new();
            leovehicleHeading = 210.65f;
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_SupervisorRequested_Callout_Audio_01", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "An officer requesting a supervisor");
            CalloutMessage = "An Officer Requesting a Supervisor";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {


            return base.OnCalloutAccepted();
        }
    }
}
