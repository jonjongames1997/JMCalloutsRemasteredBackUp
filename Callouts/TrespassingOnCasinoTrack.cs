using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] - Trespassing On Casino Track", CalloutProbability.Medium, "Reports of trespassing on the casino track.", "CODE 2", "LSPD")]

    public class TrespassingOnCasinoTrack : Callout
    {
        private static Ped suspect;
        private static Blip suspectBlip;
        private static Vector3 spawnPoint;
        private static string maleFemale;
        private static int counter;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(1115.55151f, 180.291992f, 82.02775f),
                new(1095.92053f, 52.4296837f, 80.89086f),
                new(1172.16125f, 73.5915146f, 81.89058f),
                new(1232.21265f, 215.890228f, 79.4986649f),
            };
            spawnPoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Trespassing_On_Casino_Track_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "A citizen reporting a trespasser on the casino track.");
            CalloutMessage = "Trespasser on Casino Track Reported";
            CalloutPosition = spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Trespassing On Casino Track Callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On Casino Track", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_2_Response_Audio");

            suspect = new Ped(spawnPoint);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();

            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);

            suspectBlip = suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.Yellow;
            suspectBlip.IsRouteEnabled = true;

            if (suspect.IsMale)
                maleFemale = "sir";
            else
                maleFemale = "ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect) suspect.Dismiss();
            if (suspectBlip) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if(MainPlayer.DistanceTo(suspect) <= 10f)
            {
                bool helpMessages = Settings.HelpMessages;
                if (helpMessages)
                {
                    Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~~w~ to talk to Suspect. ~y~Approach with caution~w~.");
                    LoggingManager.Logging("JMCallouts [LOG]: Help messages are enabled in the settings.");
                }
                else
                {
                    helpMessages = false;
                    LoggingManager.Logging("JMCallouts [LOG]: Help messages are disabled in the settings.");
                    return;
                }

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;
                    try 
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1);
                            Game.DisplaySubtitle("~b~Player~w~: Excuse me, " + maleFemale + ". Can you come talk to me for a minute?");
                        }
                        if (counter == 2)
                        {
                            Game.DisplaySubtitle("~b~Player~w~: I need to ask you a few questions.");
                        }
                        if (counter == 3)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: What do you want? I'm filming here.");
                        }
                        if (counter == 4)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: You can't be on casino property. It's against the law. Are you an employee of the casino?");
                        }
                        if (counter == 5)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: No, I'm not. I just wanted to film here.");
                        }
                        if (counter == 6)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: You need to leave the area immediately.");
                        }
                        if (counter == 7)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Okay, I'm leaving.");
                        }
                        if (counter == 8)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Thank you for your cooperation.");
                        }
                        if (counter == 9)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: No problem.");
                        }
                        if (counter == 10)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Have a nice day.");
                        }
                        if (counter == 11)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: You too.");
                        }
                        if (counter == 12)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@peds@"), "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: You are free to go.");
                        }
                        if (counter == 13)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Thank you.");
                        }
                        if (counter == 14)
                        {
                            Game.DisplaySubtitle("Conversation Ended!");
                            suspect.Tasks.Wander();
                        }
                        LoggingManager.Logging("JMCallouts [LOG]: Dialog conversation");
                    }
                    catch (Exception ex)
                    {
                        LoggingManager.Logging("[JM Callouts Remastered Log]: Exception: " + ex.Message);
                        LoggingManager.Logging("[JM Callouts Remastered Log]: Exception: " + ex.StackTrace);
                        Game.LogTrivial("[JM Callouts Remastered Log]: Exception: " + ex.Message);
                        Game.LogTrivial("[JM Callouts Remastered Log]: Exception: " + ex.StackTrace);
                    }
                }

                if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }
            }

            base.Process();
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (suspectBlip) suspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On Casino Track", "~b~You~w~: Dispatch, We are ~g~Code 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            Game.LogTrivial("[JM Callouts Remastered Log]: Trespassing On Casino Track Callout ended!");

            LoggingManager.Logging("Trespassing On Casino Track Callout ended!");

            base.End();
        }
    }
}
