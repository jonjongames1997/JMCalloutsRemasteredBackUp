using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Domestic Disturbance - Paleto Bay", CalloutProbability.Medium, "A couple of people arguing", "Code 2", "PBPD")]

    public class DomesticDisturbancePaletoBay : Callout
    {
        private static Ped victim;
        private static Ped suspect;
        private static Blip vicBlip;
        private static Blip susBlip;
        private static Vector3 spawnPoint;
        private static Vector3 suspectSpawnpoint;
        private static float suspectHeading;
        private static float heading;
        private static int counter;
        private static string malefemale;
        private static string pronoun;
        private static string pronoun2;
        private static string copGender;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnPoint = new(-364.55f, 6340.62f, 29.84f);
            heading = 37.34f;
            suspectSpawnpoint = new(-357.98f, 6347.29f, 29.75f);
            suspectHeading = 290.51f;
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, 100f);
            if (Settings.DisableBlueLineDispatch == true)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_DomesticDisturbance_Paleto_Bay_Callout_Audio_1", spawnPoint);
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_DISTURBANCE_03", spawnPoint);
            }
            CalloutInterfaceAPI.Functions.SendMessage(this, "A neighbor's reporting a loud argument next door.");
            CalloutMessage = "Reports of a domestic disturbance";
            CalloutPosition = spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Domestic Disturbance - Paleto Bay callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance - Grapeseed", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            victim = new Ped(spawnPoint, heading);
            victim.IsPersistent = true;
            victim.BlockPermanentEvents = true;
            victim.IsValid();

            suspect = new Ped(suspectSpawnpoint, heading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.KeepTasks = true;
            suspect.IsValid();
            susBlip = suspect.AttachBlip();
            susBlip.Color = System.Drawing.Color.Red;

            vicBlip = suspect.AttachBlip();
            vicBlip.Color = System.Drawing.Color.Yellow;
            vicBlip.IsRouteEnabled = true;

            if (victim.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (suspect.IsMale)
                pronoun = "he";
            else
                pronoun = "she";

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (MainPlayer.IsMale)
                copGender = "Sir";
            else
                copGender = "Ma'am";

            if (victim.IsMale)
                pronoun2 = "He";
            else
                pronoun2 = "She";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect) suspect.Delete();
            if (susBlip) susBlip.Delete();
            if (victim) victim.Delete();
            if (vicBlip) vicBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();


            if (MainPlayer.DistanceTo(victim) <= 10f)
            {

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(victim, MainPlayer, -1);
                            Game.DisplaySubtitle("~b~You~w~: Blaine County Sheriff's Office. Hello, there " + malefemale + ". How are you? and what's seems to be the problem? I have gotten a call from your neighbor saying that you and another person were arguing.");
                        }
                        if (counter == 2)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~o~Victim~w~: Hello, Officer. I am doing fine.... well, kinda. I'm trying to kick my buddy out from my house cause he's refusing to pay his rent.");
                        }
                        if (counter == 3)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: I see. How much does " + pronoun + " owe you?");
                        }
                        if (counter == 4)
                        {
                            Game.DisplaySubtitle("~o~Victim~w~: $2,500.89. That's what I charge every month cause I'm trying to pay my mortgage and other bills.");
                        }
                        if (counter == 5)
                        {
                            Game.DisplaySubtitle("~b~You~w~: Ok, I'll see what I can do.");
                        }
                        if (counter == 6)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~o~Victim~w~: Thank you, Officer.");
                        }
                        if (counter == 7)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("Conversation Ended. Talk to the ~r~Suspect~w~.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("[LOG]: JM Callouts Remastered - Domestic Disturbance - Paleto Bay callout error: " + ex.Message);
                        Game.LogTrivial("[LOG]: JM Callouts Remastered - Domestic Disturbance - Paleto Bay callout error: " + ex.StackTrace);
                        LoggingManager.Log("[LOG]: JM Callouts Remastered - Domestic Disturbance - Paleto Bay callout error: " + ex.Message);
                        LoggingManager.Log("[LOG]: JM Callouts Remastered - Domestic Disturbance - Paleto Bay callout error: " + ex.StackTrace);
                    }
                }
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
                    return;
                }
                
                End();
            }

        }

        public override void End()
        {
            if (victim) victim.Dismiss();
            if (suspect) suspect.Dismiss();
            if (vicBlip) vicBlip.Delete();
            if (susBlip) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance - Grapeseed", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            base.End();

            bool missionMessages = Settings.MissionMessages;
            if (missionMessages == true)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Domestic Disturbance in Paleto Bay is Code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                return;
            }

            Game.LogTrivial("[LOG]: JM Callouts Remastered - Domestic Disturbance - Paleto Bay is Code 4!");
        }
    }
}
