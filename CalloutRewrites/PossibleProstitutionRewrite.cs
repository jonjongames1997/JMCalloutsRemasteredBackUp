using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.CalloutRewrites
{
    public class PossibleProstitutionRewrite : Callout
    {
        public static string[] pedList = new string[] { "S_F_Y_HOOKER_01", "S_F_Y_HOOKER_02", "S_F_Y_HOOKER_03", "IG_ABIGAIL", "IG_AMANDATOWNLEY", "G_F_Y_BALLAS_01", "S_F_Y_BARTENDER_01", "A_F_M_BEACH_01", "IG_MARYANN", "IG_MOLLY", "A_F_Y_RURMETH_01", "A_F_Y_EASTSA_03", "MP_F_MISTY_01", "s_f_y_baywatch_01", "a_f_y_beach_01", "a_f_m_bevhills_01", "a_f_y_bevhills_01", "a_f_y_bevhills_02", "a_f_y_bevhills_03", "a_f_y_bevhills_04", "a_f_y_genhot_01" };
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;

        public override bool OnBeforeCalloutDisplayed()
        {
            Spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(500f));
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 50f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Possible_Prostitution_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "A prostitute on the streets");
            CalloutMessage = "Possible Prostitute reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("[JM Callouts Remastered Log]: Possible Prostitution callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Possible Prostitution", "~b~Dispatch:~w~ Suspect has been spotted. Respond ~r~Code 2.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", Spawnpoint);

            Suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], Spawnpoint, 0f);
            Suspect.IsPersistent = true;
            Suspect.BlockPermanentEvents = true;
            Suspect.IsValid();

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.Yellow;
            SuspectBlip.IsRouteEnabled = true;

            Suspect.Tasks.PlayAnimation(new AnimationDictionary("switch@michael@prostitute"), "base_hooker", -1f, AnimationFlags.Loop);

            if (Suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (Suspect) Suspect.Delete();
            if (SuspectBlip) SuspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(Settings.Dialog))
            {
                counter++;

                if (counter == 1)
                {
                    NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Suspect, MainPlayer, -1f);
                    Game.DisplaySubtitle("~b~You~w~: Hello " + malefemale + ", Can I ask you some questions?");
                }

                if(counter == 2)
                {
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Of course, Officer. What's going on?");
                }

                if(counter == 3)
                {
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~b~You~w~: We've had reports of possible solicitation. Is that true?");
                }

                if(counter == 4)
                {
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Yes, I admit it. I just need the money.");
                }

                if(counter == 5)
                {
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~b~You~w~: Thank you for your honesty. Let me check your information and we'll go from there.");
                }

                if(counter == 6)
                {
                    Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: I understand, Officer.");
                }

                if(counter == 7)
                {

                }
            }
        }

    }
}
