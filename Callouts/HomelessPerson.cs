using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Homeless Person Loitering", CalloutProbability.Medium, "A homeless person loitering and refusing to leave", "CODE 2", "LSPD")]

    public class HomelessPerson : Callout
    {

        private static Ped suspect;
        private static Blip susBlip;
        private static Vector3 spawnpoint;
        private static string malefemale;
        private static int counter;
        private static LHandle pursuit;
        private static bool isPursuitCreated = false;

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
            CalloutInterfaceAPI.Functions.SendMessage(this, "A homeless person loitering");
            if (Settings.BlueLineDispatch)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Homeless_Person_Callout_Audio_1", spawnpoint);
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("SUSPICIOUS_PERSON", spawnpoint);
            }
            CalloutMessage = "Homeless Person Reported";
            CalloutPosition = spawnpoint;

            base.OnCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("[JM Callouts Remastered Log]: Homeless Person Loitering callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Homeless Person Loitering", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");


            if (Settings.BlueLineDispatch)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("UNITS_RESPOND_CODE_02_01");
            }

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


            if(MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    LSPD_First_Response.Mod.API.Functions.RequestBackup(MainPlayer.Position, LSPD_First_Response.EBackupResponseType.Code2, LSPD_First_Response.EBackupUnitType.LocalUnit);
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Homeless Person", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
                }

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1);
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_drinking@coffee@male@idle_a"), "idle_c", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: " + malefemale + ", Come talk to me for a minute.");
                        }
                        if (counter == 2)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Suspect~w~: Why? I didn't do anything illegal.");
                        }
                        if (counter == 3)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_leaning@male@wall@back@foot_up@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: We have gotten reports of you loitering. You know it's against the law to loiter, right?");
                        }
                        if (counter == 4)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Suspect~w~: Not that I'm aware of, Officer.");
                        }
                        if (counter == 5)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_leaning@male@wall@back@foot_up@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Well, it is the law and can lead to a citation and/or an arrest.");
                        }
                        if (counter == 6)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Suspect~w~: I call bullshit on that. *spits on you*");
                        }
                        if (counter == 7)
                        { 
                            Game.DisplaySubtitle("~b~You~: Dispatch, suspect is on foot. He's fleeing from me. Show me in pursuit of that suspect.");
                            suspect.Tasks.ReactAndFlee(suspect);
                            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect);
                            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
                            isPursuitCreated = true;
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
            base.End();

            if (suspect) suspect.Dismiss();
            if (susBlip) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Homeless Person", "~b~You~w~: Dispatch, we are ~g~Code 4~w~! Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            bool missionMessages = Settings.MissionMessages;
            if (missionMessages == true)
            {

                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Homeless Person is Code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                return;
            }

            Game.LogTrivial("JM Callouts Remastered - Homeless Person is Code 4!");
        }
    }
}
