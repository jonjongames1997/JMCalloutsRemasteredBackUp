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
        private static Vector3 spawnpoint4;
        private static float susheading;
        private static float copheading;
        private static float leovehicleHeading;
        private static float susVehicleHeading;
        private static readonly string[] emergencyVehicleList = new string[] { "POLICE", "POLICE2", "POLICE3", "SHERIFF", "SHERIFF2", "POLICE4", "FBI", "FBI2", "POLICEB", "PBUS", "PRANGER", "POLICET", "RIOT", "RIOT2", "LGUARD", "POLICEOLD1", "POLICEOLD2", "POLICET3", "POLIMPALER5", "POLIMAPLER6", "POLGAUNTLET", "POLICE5", "poldominator10", "poldorado", "polgreenwood", "polimpaler5", "polimpaler6", "polcaracara", "polcoquette4", "polfaction2", "polterminus" };
        private static readonly string[] copPedList = new string[] { "s_f_y_cop_01", "s_m_y_cop_01", "csb_cop", "s_f_y_sheriff_01", "s_m_y_sheriff_01", "s_m_y_hwaycop_01", };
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
            susVehicle = new();
            susVehicleHeading = 168.89f;
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_SupervisorRequested_Callout_Audio_01", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "An officer requesting a supervisor");
            CalloutMessage = "An Officer Requesting a Supervisor";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("JMCallouts [LOG]: Supervisor Requested callout has been accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Supervisor Requested", "~b~Dispatch: ~w~The officier has been spotted. Respond ~r~Code 2~w~.");

            if (Settings.HelpMessages == true)
            {
                Game.DisplayHelp("Press ~y~" + Settings.EndCall + "~w~ at anytime to end the callout");
                Game.LogTrivial("JM Callouts [LOG]: Help Messages still enabled! You can turn it off in the JMCalloutsRemastered.ini");
            }
            else
            {
                Settings.HelpMessages = false;
                Game.LogTrivial("JM Callouts [LOG]: Help Messages have been disabled! You can turn it on in the JMCalloutsRemastered.ini");
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            suspect = new Ped(spawnpoint, susheading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();

            cop1 = new Ped(copPedList[new Random().Next((int)copPedList.Length)], spawnpoint2, copheading);
            cop1.IsPersistent = true;
            cop1.BlockPermanentEvents = true;
            cop1.IsValid();

            copVehicle = new Vehicle(emergencyVehicleList[new Random().Next((int)emergencyVehicleList.Length)], spawnpoint3, leovehicleHeading);
            copVehicle.IsPersistent = true;
            copVehicle.IsValid();

            susVehicle = new Vehicle(spawnpoint4, susVehicleHeading);
            susVehicle.IsPersistent= true;
            susVehicle.IsValid();

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (MainPlayer.IsMale)
                copGender = "Sir";
            else
                copGender = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect) suspect.Delete();
            if (cop1) cop1.Delete();
            if (susVehicle) susVehicle.Delete();
            if (copVehicle) copVehicle.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {


            base.Process();
        }
    }
}
