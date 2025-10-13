using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Stalking", CalloutProbability.Medium, "Reports of stalking by an unknown suspect", "Code 2", "LSPD")]
    public class Stalking : Callout
    {
        // Instance Variables
        private static Ped suspect;
        private static Blip susBlip;
        private static Vector3 spawnpoint;
        private static int counter;
        private static string malefemale;

        public override bool OnBeforeCalloutDisplayed()
        {
            var locations = new List<Vector3>
            {
                new(-1106.97f, -1359.91f, 5.04f),
                new(-1227.50f, -1446.35f, 4.19f),
                new(2013.07f, 3779.35f, 32.18f),
                new(1575.31f, 3597.65f, 35.37f),
                new(1193.34f, 2715.13f, 38.23f),
                new(-43.31f, 6505.73f, 31.52f),
                new(-294.99f, 6258.98f, 31.49f),
                new(1254.27f, -668.40f, 67.61f),
                new(132.272614f, -1905.56909f, 23.3135319f),
                new(1323.41772f, -1745.984f, 54.3503761f)
            };

            spawnpoint = LocationChooser.ChooseNearestLocation(locations);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Reports of an unknown individual harassing another citizen");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Stalking_Callout_Audio_1", spawnpoint);
            CalloutMessage = "Reports of stalking.";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered [LOG]: Stalking callout has been accepted!");
                LoggingManager.Log("JM Callouts Remastered [LOG]: Stalking callout has been accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stalking", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.");
            }
            else
            {
                Settings.ConsoleCommandHelp = false;
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            suspect = new Ped(spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };

            if (suspect.IsValid())
            {
                suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", 1f, AnimationFlags.Loop);
                susBlip = suspect.AttachBlip();
                susBlip.Color = System.Drawing.Color.Yellow;
                susBlip.IsRouteEnabled = true;

                if (suspect.IsMale)
                    malefemale = "Sir";
                else
                    malefemale = "Ma'am";
                counter = 0;
            }

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            Cleanup();
            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (suspect != null && MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    HandleDialog();
                }
            }

            if (MainPlayer.IsDead)
            {
                ShowMissionFailedMessage();
                End();
            }
        }

        private void HandleDialog()
        {
            counter++;

            switch (counter)
            {
                case 1:
                    TurnSuspectToPlayer();
                    Game.DisplaySubtitle("~b~You~w~: Police! Stop right there. Don't reach for anything. If you reach for anything, you'll be shot.");
                    break;
                case 2:
                    PlaySuspectAnimation("anim@amb@casino@brawl@fights@argue@", "arguement_loop_mp_m_brawler_01");
                    Game.DisplaySubtitle("~r~Suspect~w~: What you want, you motherfucker, you!");
                    break;
                case 3:
                    PlaySuspectAnimation("rcmjosh1", "idle");
                    Game.DisplaySubtitle("~b~You~w~: We've gotten reports of you stalking someone. Why you stalking? That's just plain creepy.");
                    break;
                case 4:
                    PlaySuspectAnimation("anim@amb@casino@brawl@fights@argue@", "arguement_loop_mp_m_brawler_01");
                    Game.DisplaySubtitle("~r~Suspect~w~: Why you even give a fuck?");
                    break;
                case 5:
                    PlaySuspectAnimation("rcmjosh1", "idle");
                    Game.DisplaySubtitle("~b~You~w~: I am concerned for the victim's safety. You can't stalk anybody, it's against the law which you can be arrested for.");
                    break;
                case 6:
                    PlaySuspectAnimation("anim@amb@casino@brawl@fights@argue@", "arguement_loop_mp_m_brawler_01");
                    Game.DisplaySubtitle("~r~Suspect~w~: Fuck you, motherfucker, you! *spits on you*");
                    break;
                case 7:
                    Game.DisplaySubtitle("Convo ended.");
                    suspect.Tasks.ReactAndFlee(suspect);
                    break;
            }
        }

        private void TurnSuspectToPlayer()
        {
            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1f);
        }

        private void PlaySuspectAnimation(string dictionary, string animation)
        {
            suspect.Tasks.PlayAnimation(new AnimationDictionary(dictionary), animation, 1f, AnimationFlags.Loop);
        }

        private void ShowMissionFailedMessage()
        {
            var bigMessage = new BigMessageThread();
            bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
        }

        public override void End()
        {
            Cleanup();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stalking", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Stalking is Code 4!");
                LoggingManager.Log("JM Callouts Remastered [LOG]: Stalking is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            var bigMessage = new BigMessageThread();
            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect Arrested!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            base.End();
        }

        private void Cleanup()
        {
            suspect.Dismiss();
            susBlip.Delete();
        }
    }
}
