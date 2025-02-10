using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Marital Dispute - Mirror Park", CalloutProbability.Medium, "A marital dispute in progress", "Code 2", "LSPD")]

    public class MaritalDispute : Callout
    {
        // General Variables //
        private static readonly string[] malePedList = new string[] { "u_m_y_abner", "a_m_o_acult_02", "a_m_m_afriamer_01", "u_m_m_aldinapoli", "s_m_y_ammucity_01", "s_m_m_ammucountry" };
        private static readonly string[] femalePedList = new string[] { "ig_abigail", "csb_anita", "cs_denise", "a_f_m_fatcult_01", "ig_magenta", "ig_tonya" };
        private static Ped victim;
        private static Ped victim2;
        private static Vector3 spawnpoint;
        private static Vector3 spawnpoint2;
        private static Blip blip1;
        private static Blip blip2;
        private static float vicHeading1;
        private static float vicHeading2;
        private static string malefemale;
        private static string copGender;
        private static int counter;


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new(1254.27f, -668.40f, 67.61f);
            vicHeading1 = 317.27f;
            spawnpoint2 = new(1249.22f, -654.97f, 67.72f);
            vicHeading2 = 209.94f;
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 1000f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_MaritalDispute_Audio_01", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Marital Dispute in progress");
            CalloutMessage = "A couple arguing loudly non-stop.";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }


        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Marital Dispute callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Marital Dispute", "~b~Dispatch: ~w~Victim has been spotted. Respond ~r~Code 2~w~.");

            if (Settings.HelpMessages == true)
            {
                Game.DisplayHelp("Press ~y~" + Settings.EndCall + "~w~ at anytime to end the callout");
                Game.LogTrivial("JM Callouts Remastered [LOG]: Help Messages still enabled! You can turn it off in the JMCalloutsRemastered.ini");
            }
            else
            {
                Settings.HelpMessages = false;
                Game.LogTrivial("JM Callouts Remastered [LOG]: Help Messages have been disabled! You can turn it on in the JMCalloutsRemastered.ini");
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            victim = new Ped(malePedList[new Random().Next((int)malePedList.Length)], spawnpoint, vicHeading1);
            victim.IsPersistent = true;
            victim.BlockPermanentEvents = true;
            victim.IsValid();

            victim2 = new Ped(femalePedList[new Random().Next((int)femalePedList.Length)], spawnpoint2, vicHeading2);
            victim2.IsPersistent = true;
            victim2.BlockPermanentEvents = true;
            victim2.IsValid();

            blip1 = victim.AttachBlip();
            blip1.Color = System.Drawing.Color.Yellow;
            blip1.IsRouteEnabled = true;

            blip2 = victim2.AttachBlip();
            blip2.Color = System.Drawing.Color.Yellow;

            if (victim.IsMale)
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
            if (victim) victim.Delete();
            if (victim2) victim2.Delete();
            if (blip1) blip1.Delete();
            if (blip2) blip2.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {



            base.Process();
        }
    }
}
