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

        // Dialog
        private static List<JMCommonLib.DialogLine> dialogLines = new();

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
                // idle animation will be triggered by dialog lines when appropriate
                susBlip = suspect.AttachBlip();
                susBlip.Color = System.Drawing.Color.Yellow;
                susBlip.IsRouteEnabled = true;
            }

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            // prepare dialog sequence
            dialogLines = new List<JMCommonLib.DialogLine>
            {
                new JMCommonLib.DialogLine("You", "Police! Stop right there. Don't reach for anything. If you reach for anything, you'll be shot.", "", ""),
                new JMCommonLib.DialogLine("Suspect", "What you want, you motherfucker, you!", "anim@amb@casino@brawl@fights@argue@", "arguement_loop_mp_m_brawler_01", AnimationFlags.Loop),
                new JMCommonLib.DialogLine("You", "We've gotten reports of you stalking someone. Why you stalking? That's just plain creepy.", "rcmjosh1", "idle", AnimationFlags.Loop),
                new JMCommonLib.DialogLine("Suspect", "Why you even give a fuck?", "anim@amb@casino@brawl@fights@argue@", "arguement_loop_mp_m_brawler_01", AnimationFlags.Loop),
                new JMCommonLib.DialogLine("You", "I am concerned for the victim's safety. You can't stalk anybody, it's against the law which you can be arrested for.", "rcmjosh1", "idle", AnimationFlags.Loop),
                new JMCommonLib.DialogLine("Suspect", "Fuck you, motherfucker, you! *spits on you*", "anim@amb@casino@brawl@fights@argue@", "arguement_loop_mp_m_brawler_01", AnimationFlags.Loop),
                new JMCommonLib.DialogLine("Narrator", "Convo ended.", "", "")
            };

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
                if (dialogLines != null && dialogLines.Count > 0)
                {
                    bool finished = JMCommonLib.AdvanceDialog(ref counter, dialogLines, suspect);
                    if (finished)
                    {
                        // conversation finished: make suspect flee
                        try
                        {
                            suspect.Tasks.ReactAndFlee(suspect);
                        }
                        catch { }

                        dialogLines = null;
                        counter = 0;
                    }
                }
            }

            if (MainPlayer.IsDead)
            {
                ShowMissionFailedMessage();
                End();
            }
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
