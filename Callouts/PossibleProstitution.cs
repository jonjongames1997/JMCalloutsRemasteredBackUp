 using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Possible Prostitution", CalloutProbability.Medium, "A female possibly selling her body for money", "Code 2", "LCSO")]

    public class PossibleProstitution : Callout
    {

        // General Variables //
        private static readonly string[] pedList = new string[] { "S_F_Y_HOOKER_01", "S_F_Y_HOOKER_02", "S_F_Y_HOOKER_03", "IG_ABIGAIL", "IG_AMANDATOWNLEY", "G_F_Y_BALLAS_01", "S_F_Y_BARTENDER_01", "A_F_M_BEACH_01", "IG_MARYANN", "IG_MOLLY", "A_F_Y_RURMETH_01", "A_F_Y_EASTSA_03", "MP_F_MISTY_01", "s_f_y_baywatch_01", "a_f_y_beach_01", "a_f_m_bevhills_01", "a_f_y_bevhills_01", "a_f_y_bevhills_02", "a_f_y_bevhills_03", "a_f_y_bevhills_04", "a_f_y_genhot_01" };
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;

        // Add at the top of the class
        private enum ProstitutionScenario
        {
            Cooperative,
            Hostile,
            Fleeing
        }
        private ProstitutionScenario currentScenario;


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

            currentScenario = (ProstitutionScenario)new Random().Next(0, 3);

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

                switch (currentScenario)
                {
                    case ProstitutionScenario.Cooperative:
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Suspect, MainPlayer, -1f);
                            Game.DisplaySubtitle("~b~You~w~: Hello " + malefemale + ", Can I ask you some questions?");
                        }
                        else if (counter == 2)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Of course, Officer. What's going on?");
                        }
                        else if (counter == 3)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: We've had reports of possible solicitation. Is that true?");
                        }
                        else if (counter == 4)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Yes, I admit it. I just need the money.");
                        }
                        else if (counter == 5)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Thank you for your honesty. Please turn around, you're under arrest.");
                        }
                        else if (counter == 6)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: I understand, Officer.");
                        }
                        else if (counter == 7)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("Conversation ended.");
                        }
                        break;

                    case ProstitutionScenario.Hostile:
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Suspect, MainPlayer, -1f);
                            Game.DisplaySubtitle("~b~You~w~: Hello " + malefemale + ", Can I ask you some questions?");
                        }
                        else if (counter == 2)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: What do you want, cop?");
                        }
                        else if (counter == 3)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: We've had reports of possible solicitation. Is that true?");
                        }
                        else if (counter == 4)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Mind your own business!");
                        }
                        else if (counter == 5)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: I'm going to need you to cooperate.");
                        }
                        else if (counter == 6)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Not a chance!");
                        }
                        else if (counter == 7)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Last warning.");
                        }
                        else if (counter == 8)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Screw you!");
                        }
                        else if (counter == 9)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Alright, you're under arrest for solicitation.");
                            GameFiber.Wait(3000);
                            Suspect.Tasks.FightAgainst(MainPlayer);
                            Suspect.PlayAmbientSpeech("CHALLENGE_ACCEPTED_GENERIC_01", false);
                            Game.DisplaySubtitle("Conversation ended.");
                        }
                        break;

                    case ProstitutionScenario.Fleeing:
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Suspect, MainPlayer, -1f);
                            Game.DisplaySubtitle("~b~You~w~: Excuse me, can I talk to you for a moment?");
                        }
                        else if (counter == 2)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Uh... I have to go!");
                            Suspect.Tasks.ReactAndFlee(Suspect);
                        }
                        else if (counter == 3)
                        {
                            Suspect.Tasks.ReactAndFlee(Suspect);
                            Game.DisplaySubtitle("The suspect is fleeing!");
                        }
                        break;
                }
                
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }

        }

        public override void End()
        {
            base.End();

            if (Suspect) Suspect.Dismiss();
            if (SuspectBlip) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Possible Prostitution", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "No further assistance required.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            Game.LogTrivial("JM Callouts Remastered - Possible Prostitution is Code 4!");
        }
    }
}
