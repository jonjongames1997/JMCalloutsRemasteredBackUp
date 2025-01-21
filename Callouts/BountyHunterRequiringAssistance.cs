using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{


    [CalloutInterface("[JM Callouts] Bounty Hunter Requiring Assistance", CalloutProbability.Medium, "A bounty hunter requiring assistance", "CODE 2", "LSPD")]

    public class BountyHunterRequiringAssistance : Callout
    {

        // General Variables //
        private static Ped suspect;
        private static string[] pedList = new string[] { "g_m_y_strpunk_02", "u_m_o_taphillbilly", "s_m_y_xmech_02", "s_m_y_xmech_02_mp", "mp_m_weed_01", "mp_m_bogdangoon", "ig_helmsmanpavel", "s_m_m_highsec_04" };
        private static Vehicle bountyVehicle;
        private static Blip vehBlip;
        private static Vector3 vehicleSpawn;
        private static Vector3 spawnpoint;
        private static Blip susBlip;
        private static int counter;
        private static string malefemale;
        private static float heading;
        private static float VehicleHeading;


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new();
            heading = 178.9f;
            vehicleSpawn = new();
            VehicleHeading = 499.68f;
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("");
            CalloutInterfaceAPI.Functions.SendMessage(this, "A bounty hunter requiring asssitance");
            CalloutMessage = "A bounty hunter needing assistance with bringing a suspect into custody";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }


        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Bounty Hunter Requiring Assistance - Los Santos callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Bounty Hunter Requiring Assistance - Los Santos", "~b~Dispatch:~w~ Suspect has been spotted. Respond ~r~Code 3.");

            if (Settings.HelpMessages == true)
            {
                Game.DisplayHelp("Press ~y~" + Settings.EndCall + "~w~ at anytime to end the callout");
            }
            else
            {
                Settings.HelpMessages = false;
            }

            suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], spawnpoint, 0f);


            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect) suspect.Delete();
            if (susBlip) susBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if(MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (Settings.HelpMessages == true)
                {
                    Game.DisplayHelp("Press ~y~ " + Settings.Dialog + " ~w~ to interact with ~r~suspect~w~.");
                }
                else
                {
                    Settings.HelpMessages = false;
                }

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;

                }
            }

            if (MainPlayer.IsDead)
            {
                End();
            }

            if (Game.IsKeyDown(Settings.EndCall))
            {
                End();
            }
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (susBlip) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Bounty Hunter Requiring Assistance - Los Santos", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            base.End();

            Game.LogTrivial("JM Callouts Remastered [LOG]: Bounty Hunter Requiring Assistance - Los Santos is Code 4!");
        }

    }
}
