using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{


    [CalloutInterface("[JM Callouts] Domestic Disturbance - Harmony", CalloutProbability.Medium, "A couple of people arguing", "Code 3", "BCSO")]

    public class DomesticDisturbanceHarmony : Callout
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

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnPoint = new(975.77f, 2649.64f, 40.06f);
            heading = 286.12f;
            suspectSpawnpoint = new(982.19f, 2648.61f, 40.16f);
            suspectHeading = 73.00f;
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_DISTURBANCE_02", spawnPoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A neighbor's reporting a loud argument next door.");
            CalloutMessage = "Domestic Disturbance Reported in Harmony";
            CalloutPosition = spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Domestic Disturbance - Harmony callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance - Grapeseed", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("UNITS_RESPOND_CODE_02_01", spawnPoint);
           

            victim = new Ped(spawnPoint, heading)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            victim.IsValid();
            victim.Exists();

            suspect = new Ped(suspectSpawnpoint, heading)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.KeepTasks = true;
            suspect.IsValid();
            susBlip = suspect.AttachBlip();
            susBlip.Color = System.Drawing.Color.Red;
            suspect.Exists();

            vicBlip = suspect.AttachBlip();
            vicBlip.Color = System.Drawing.Color.Yellow;
            vicBlip.IsRouteEnabled = true;

            if (victim.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();
            if (victim != null && victim.Exists()) victim.Delete();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
            }


            if (MainPlayer.DistanceTo(victim) <= 10f)
            {

                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            JMCommonLib.TurnPedToPlayer(victim);
                            Game.DisplaySubtitle("~b~You~w~: Blaine County Sheriff's Office. Hello, there " + malefemale + ". How are you? and what's seems to be the problem? I have gotten a call from your neighbor saying that you and another person were arguing.");
                        }
                        if (counter == 2)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~o~Victim~w~: Hello, Officer. I am doing fine.... well, kinda. We are having an argument about the loud music that my buddy was playing. I told them to turn it down. They refuse and I told them to leave my house now.");
                        }
                        if (counter == 3)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: I see. Anything else I should know about?");
                        }
                        if (counter == 4)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~o~Victim~w~: No, officer.");
                        }
                        if (counter == 5)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Did you threatened anybody?");
                        }
                        if (counter == 6)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~o~Victim~w~: No. Why would ask such a thing?");
                        }
                        if (counter == 7)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: I have gotten a tip that you and your buddy might have a weapon on your person.");
                        }
                        if (counter == 8)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~o~Victim~w~: The fuck? Who called and said that?");
                        }
                        if (counter == 9)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: I don't know, " + malefemale + ". All I know is a couple of people arguing and threatening each other with weapons.");
                        }
                        if (counter == 10)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~o~Victim~w~: I bet it was my fucking Karen ass neighbor again. I told that motherfucker to stop eavesdropping on my business.");
                        }
                        if (counter == 11)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: " + malefemale + ", calm down. We'll take care of it. I need you to calm down.");
                        }
                        if (counter == 12)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~o~Victim~w~: I'm done talking to you.");
                        }
                        if (counter == 13)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("Conversation ended!");
                            suspect.Tasks.FightAgainst(victim);
                            suspect.Inventory.GiveNewWeapon("WEAPON_PISTOL", 500, true);
                            victim.Tasks.FightAgainst(suspect);
                            victim.Inventory.GiveNewWeapon("WEAPON_COMBATMG", 500, true);
                            victim.Armor = 500;
                            suspect.Armor = 500;
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("[LOG]: JM Callouts Remastered - Domestic Disturbance - Harmony: " + ex.Message);
                        Game.LogTrivial("[LOG]: JM Callouts Remastered - Domestic Disturbance - Harmony: " + ex.StackTrace);
                        LoggingManager.Log("[LOG]: JM Callouts Remastered - Domestic Disturbance - Harmony: " + ex.Message);
                        LoggingManager.Log("[LOG]: JM Callouts Remastered - Domestic Disturbance - Harmony: " + ex.StackTrace);
                    }
                }
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.MissionMessages = false;
                }

                End();
            }

        }

        public override void End()
        {
            if (victim != null && victim.Exists()) victim.Dismiss();
            if (suspect != null && suspect.Exists()) suspect.Dismiss();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance - Harmony", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            base.End();

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "No further units required.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Domestic Disturbance - Grapeseed is Code 4!");
            }
        }

    }
}
