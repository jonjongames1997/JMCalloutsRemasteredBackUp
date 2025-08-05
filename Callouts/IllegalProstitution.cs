using CalloutInterfaceAPI;
using RAGENativeUI.Elements;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Illegal Prostitution", CalloutProbability.Medium, "A female selling her body for money", "Code 2", "SAHP")]

    public class IllegalProstitution : Callout
    {

        // General Variables //
        private static readonly string[] pedList = new string[] { "IG_AMANDATOWNLEY", "CSB_ANITA", "S_F_Y_BARTENDER_01", "S_F_Y_BAYWATCH_01", "A_F_M_BEACH_01", "A_F_Y_BEACH01", "U_F_Y_BIKERCHIC", "S_F_Y_HOOKER_01", "S_F_Y_HOOKER_02", "S_F_Y_HOOKER_03", "IG_MOLLY", "A_F_Y_TOPLESS_01", "IG_TRACEYDISANTO", "cs_debra", "a_f_y_eastsa_03", "a_f_y_eastsa_02", "g_f_y_families_01", "a_f_m_bevhills_01", "a_f_y_bevhills_01", "mp_f_boatstaff_01", "u_f_y_comjane", "s_f_y_airhostess_01", "ig_ashley", "g_f_y_ballas_01", "a_f_y_beach_01", "ig_agatha", "ig_luchadora" };
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;

        public override bool OnBeforeCalloutDisplayed()
        {
            Spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(100f));
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            if (Settings.BlueLineDispatch)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_SOLICITATION_01", Spawnpoint);
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Illegal_Prostitution_Audio_1");
            }
            CalloutInterfaceAPI.Functions.SendMessage(this, "Illegal Prostitution In Progress");
            CalloutMessage = "Illegal Prostitution Reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("JM Callouts Remastered Log: Illegal Prostitution callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Prostitution", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");
            Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JM Callouts Remastered Warning", "Illegal Prostitution Warning", "Some players may find this callout Disturbing/offensive. Player Discretion is advised.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            if (Settings.BlueLineDispatch)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("UNITS_RESPOND_CODE_02_01", Spawnpoint);
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");
            }

            Suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], Spawnpoint, 0f);
            Suspect.IsPersistent = true;
            Suspect.BlockPermanentEvents = true;
            Suspect.IsValid();

            Suspect.Tasks.PlayAnimation(new AnimationDictionary("mp_safehouse"), "lap_dance_girl", -1f, AnimationFlags.Loop);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.DeepPink;
            SuspectBlip.IsRouteEnabled = true;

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

            if (MainPlayer.DistanceTo(Suspect) <= 10f)
            {

                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_LOOK_AT_ENTITY(Suspect, MainPlayer, -1);
                            Game.DisplaySubtitle("~b~Player~w~: Excuse me, miss. Can I speak to you for a moment?");
                        }
                        if(counter == 2)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-11"), "cs_josh_dual-11", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Of course, Officer. What's going on?");
                        }
                        if(counter == 3)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: We received a call about illegal prostitution activity in this area. Are you involved in that?");
                        }
                        if(counter == 4)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-11"), "cs_josh_dual-11", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: No, Officer. I'm just waiting for my boyfriend");
                        }
                        if(counter == 5)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1, AnimationFlags.Loop);
                            Game.DisplaySubtitle("b~Player~w~: Alright, well, I just wanted to check it out. Can I see your ID?");
                        }
                        if(counter == 6)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("mini@atm_femaleenter"), "enter", 1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Suspect~w~: Sure, here it is.");
                        }
                        if(counter == 7)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Yes, thank you. Just stand by for me, please.");
                        }
                        if(counter == 8)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-11"), "cs_josh_dual-11", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: No problem, Officer. I'll be right here.");
                        }
                        if(counter == 9)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Thank you for your cooperation.");
                        }
                        if(counter == 10)
                        {
                            Game.DisplaySubtitle("Conversation Ended.");
                            Suspect.Tasks.ReactAndFlee(Suspect);
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial($"[ERROR]: {ex.Message}");
                        Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered", "~r~ERROR", "An error occurred while processing the callout. Please check the game console for more details.");
                        LoggingManager.Log("[ERROR]: Illegal Prostitution: " + ex.Message);
                        LoggingManager.Log("[ERROR]: Illegal Prostitution: " + ex.StackTrace);
                    }
                }

                if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
                {
                    LSPD_First_Response.Mod.API.Functions.RequestBackup(MainPlayer.Position, LSPD_First_Response.EBackupResponseType.Code2, LSPD_First_Response.EBackupUnitType.LocalUnit);
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illgal Prostitution", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
                }
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                bool missionMessages = Settings.MissionMessages;
                if (missionMessages == true)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("~r~Callout Failed!", "~w~You'll get 'em next time, bro.", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    missionMessages = false;
                }
                    
                End();
            }
        }

        public override void End()
        {
            if (Suspect) Suspect.Dismiss();
            if (SuspectBlip) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Prostitution", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            Game.LogTrivial("[LOG]: JM Callouts Remastered - Illegal Prostitution is Code 4!");

            bool missionMessages = Settings.MissionMessages;
            if (missionMessages == true)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Illegal Prostitution is under control", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                missionMessages = false;
            }
                base.End();
        }
    }
}
