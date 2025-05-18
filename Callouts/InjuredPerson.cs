using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{


    [CalloutInterface("[JM Callouts] Injured Person - BETA", CalloutProbability.Medium, "Reports of an injured civilian", "CODE 3", "LSPD")]

    public class InjuredPerson : Callout
    {

        private static Ped victim;
        private static Ped suspect;
        private static Vector3 spawnpoint;
        private static Vector3 suspectSpawn;
        private static Blip vicBlip;
        private static Blip suspectBlip;
        private static string malefemale;
        private static int counter;
        private static float vicHeading;
        private static float suspectHeading;
        private static Vector3 vehicleSpawn;
        private static Vehicle suspectVehicle;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new(98.48f, -1331.91f, 29.31f);
            vicHeading = 93.56f;
            suspectSpawn = new(113.21f, -1343.09f, 29.25f);
            suspectHeading = 126.79f;
            vehicleSpawn = new(105.19f, -1345.49f, 29.31f);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Injured_Person_Audio_1", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A civilian injured by a attacker.");
            CalloutMessage = "Injured Person Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("JM Callouts Remastered [LOG]: Injured Person callout is accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Injured Person", "~b~Dispatch~w~: Victim and Suspect has been spotted. Respond Code 2.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.KeysConfig.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Injured_Person_Audio_2");

            victim = new Ped(spawnpoint, vicHeading);
            victim.IsPersistent = true;
            victim.BlockPermanentEvents = true;

            victim.IsValid();

            vicBlip = new Blip(victim);
            vicBlip.Color = System.Drawing.Color.Blue;
            vicBlip.IsRouteEnabled = true;

            vicBlip = victim.AttachBlip();

            suspect = new Ped(suspectSpawn, suspectHeading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;

            suspect.IsValid();

            NativeFunction.Natives.SET_PED_INJURED_ON_GROUND_BEHAVIOUR(victim, -1);
            NativeFunction.Natives.IS_PED_INJURED(victim, true);

            victim.Tasks.PlayAnimation(new AnimationDictionary("misschinese2_crystalmaze"), "2int_loop_a_taocheng", -1f, AnimationFlags.Loop);

            suspect.KeepTasks = true;
            suspect.Tasks.PlayAnimation(new AnimationDictionary("missarmenian2"), "standing_idle_loop_drunk", -1f, AnimationFlags.Loop);

            suspectBlip = new Blip(suspect);
            suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.DarkRed;

            suspectVehicle = new Vehicle(vehicleSpawn);
            suspectVehicle.IsPersistent = true;

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (victim) victim.Delete();
            if (vicBlip) vicBlip.Delete();
            if (suspect) suspect.Delete();
            if (suspectBlip) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();


            if(MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (Game.IsKeyDown(Settings.KeysConfig.Dialog))
                {
                    counter++;

                    try
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1);
                            Game.DisplaySubtitle("~b~You~w~: " + malefemale + ", tell me what happened and how did this occurred.");
                        }
                        if (counter == 2)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_bum_standing@drunk@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: I was driving to Jon Boy's Towing Services to apply for a job. (1/2)");
                        }
                        if (counter == 3)
                        {
                            Game.DisplaySubtitle("~y~Suspect~w~: The light was green in my favor then this jackass decided to cross the street. They even have the right of way. I have witnesses. (2/2)");
                        }
                        if (counter == 4)
                        {
                            Game.DisplaySubtitle("~b~You~w~: Ok, I will talk to the witnesses and we'll go from there. Sit tight for me.");
                        }
                        if (counter == 5)
                        {
                            Game.DisplaySubtitle("~y~Suspect~w~: Ok, offiker.....offipisser....i mean....officer.");
                        }
                        if (counter == 6)
                        {
                            Game.DisplaySubtitle("Conversation Ended. Talk to the victim. *RP it out* and Deal with the situation you may see fit.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JM Callouts Remastered [LOG]: Exception in Injured Person callout: " + ex.Message);
                        Game.LogTrivial("JM Callouts Remastered [LOG]: Exception in Injured Person callout: " + ex.StackTrace);
                    }
                }
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.KeysConfig.EndCall))
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (victim) victim.Dismiss();
            if (suspectVehicle) suspectVehicle.Delete();
            if (suspectBlip) suspectBlip.Delete();
            if (vicBlip) vicBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Injured Person", "~b~you~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Injured Person callout is code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            Game.LogTrivial("JM Callouts Remastered [LOG]: Injured Person callout is code 4!");

            base.End();
        }
    }
}
