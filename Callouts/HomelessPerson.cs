using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Homeless Person Loitering", CalloutProbability.Medium, "A homeless person loitering and refusing to leave", "CODE2", "LSPD")]

    public class HomelessPerson : Callout
    {

        private static Ped suspect;
        private static Blip susBlip;
        private static Vector3 spawnpoint;
        private static string malefemale;
        private static int counter;

        public override void OnCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(83.87f, -1400.55f, 29.42f),
                new(1190.65f, 2701.18f, 38.16f),
                new(-290.47f, 6266.16f, 31.49f),
                new(-35.51f, -141.44f, 57.15f),
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            // localized callout message and title
            CalloutInterfaceAPI.Functions.SendMessage(this, Utilities.LocalizationWrapper.T("HomelessPerson_Callout"));
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("SUSPICIOUS_PERSON", spawnpoint);
            CalloutMessage = Utilities.LocalizationWrapper.T("HomelessPerson_Title");
            CalloutPosition = spawnpoint;

            base.OnCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("[JM Callouts Remastered Log]: Homeless Person Loitering callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", Utilities.LocalizationWrapper.T("HomelessPerson_Title"), Utilities.LocalizationWrapper.T("Dispatch_Backup_Request"));


            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("UNITS_RESPOND_CODE_02_01");

            suspect = new Ped(spawnpoint)
            {
               IsPersistent = true,
               BlockPermanentEvents = true
            };
            suspect.IsValid();

            suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_leaning@male@wall@back@foot_up@idle_a"), "idle_a", -1f, AnimationFlags.Loop);

            susBlip = suspect.AttachBlip();
            suspect.Tasks.PutHandsUp(500, MainPlayer);
            susBlip.Color = System.Drawing.Color.Yellow;
            susBlip.IsRouteEnabled = true;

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
            if(susBlip) susBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", Utilities.LocalizationWrapper.T("HomelessPerson_Title"), Utilities.LocalizationWrapper.T("Dispatch_Backup_Request"));
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1);
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_drinking@coffee@male@idle_a"), "idle_c", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Utilities.LocalizationWrapper.SpeakerSubtitle("You", $"{malefemale}, Come talk to me for a minute."));
                        }
                        if (counter == 2)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Utilities.LocalizationWrapper.SpeakerSubtitle("Suspect", Utilities.LocalizationWrapper.T("Suspect_Response_Why")));
                        }
                        if (counter == 3)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_leaning@male@wall@back@foot_up@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Utilities.LocalizationWrapper.SpeakerSubtitle("You", Utilities.LocalizationWrapper.T("You_Loitering_Info")));
                        }
                        if (counter == 4)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Utilities.LocalizationWrapper.SpeakerSubtitle("Suspect", Utilities.LocalizationWrapper.T("Suspect_NotAware")));
                        }
                        if (counter == 5)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_leaning@male@wall@back@foot_up@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Utilities.LocalizationWrapper.SpeakerSubtitle("You", Utilities.LocalizationWrapper.T("You_Loitering_Legal")));
                        }
                        if (counter == 6)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Utilities.LocalizationWrapper.SpeakerSubtitle("Suspect", Utilities.LocalizationWrapper.T("Suspect_Spits")));
                        }
                        if (counter == 7)
                        { 
                            Game.DisplaySubtitle(Utilities.LocalizationWrapper.T("Dispatch_Pursuit"));
                            suspect.Tasks.ReactAndFlee(suspect);
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("[JM Callouts Remastered Log]: Exception in Homeless Person callout: " + ex.Message);
                        Game.LogTrivial("[JM Callouts Remastered Log]: Exception in Homeless Person callout: " + ex.StackTrace);
                        LoggingManager.Log("[JM Callouts Remastered Log]: Exception in Homeless Person callout: " + ex.Message);
                        LoggingManager.Log("[JM Callouts Remastered Log]: Exception in Homeless Person callout: " + ex.StackTrace);
                    }

                    LoggingManager.Log("[JM Callouts Remastered Log]: " + LogLevel.Info);
                    LoggingManager.Log("[JM Callouts Remastered Log]: " + LogLevel.Debug);
                }
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard(Utilities.LocalizationWrapper.T("MissionFailed_Title"), Utilities.LocalizationWrapper.T("MissionFailed_Subtitle"), RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black,5000);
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
            base.End();

            if (suspect) suspect.Dismiss();
            if (susBlip) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", Utilities.LocalizationWrapper.T("HomelessPerson_Title"), Utilities.LocalizationWrapper.T("Code4_Subtitle"));
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            bool missionMessages = Settings.MissionMessages;
            if (missionMessages == true)
            {

                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard(Utilities.LocalizationWrapper.T("Code4_Title"), Utilities.LocalizationWrapper.T("HomelessPerson_Code4_Subtitle"), RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black,5000);
            }
            else
            {
                return;
            }

            Game.LogTrivial("JM Callouts Remastered - Homeless Person is Code4!");
        }
    }
}
