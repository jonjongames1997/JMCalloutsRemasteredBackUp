using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Illegal Prostitution", CalloutProbability.Medium, "A female selling her body for money", "Code 2", "SAHP")]

    public class IllegalProstitution : Callout
    {

        // General Variables //
        private static readonly string[] pedList = new string[] { "IG_AMANDATOWNLEY", "CSB_ANITA", "S_F_Y_BARTENDER_01", "S_F_Y_BAYWATCH_01", "A_F_M_BEACH_01", "A_F_Y_BEACH_01", "U_F_Y_BIKERCHIC", "S_F_Y_HOOKER_01", "S_F_Y_HOOKER_02", "S_F_Y_HOOKER_03", "IG_MOLLY", "A_F_Y_TOPLESS_01", "IG_TRACEYDISANTO", "CS_DEBRA", "A_F_Y_EASTSA_03", "A_F_Y_EASTSA_02", "G_F_Y_FAMILIES_01", "A_F_M_BEVHILLS_01", "A_F_Y_BEVHILLS_01", "MP_F_BOATSTAFF_01", "U_F_Y_COMJANE", "S_F_Y_AIRHOSTESS_01", "IG_ASHLEY", "G_F_Y_BALLAS_01", "A_F_Y_BEACH_01", "IG_AGATHA", "IG_LUCHADORA" };
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static readonly string malefemale;

        public override bool OnBeforeCalloutDisplayed()
        {
            Spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(100f));
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Illegal_Prostitution_Audio_1", Spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Illegal Prostitution In Progress");
            CalloutMessage = "Illegal Prostitution Reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered Log: Illegal Prostitution callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
            
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Prostitution", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");

            if (Settings.WarningDisclaimerShown)
            {
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JM Callouts Remastered Warning", "Illegal Prostitution Warning", "Some players may find this callout Disturbing/offensive. Player Discretion is advised.");
            }
            
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Code_2_01", Spawnpoint);

            // Load and validate the model before creating the ped
            string selectedModel = pedList[new Random().Next(pedList.Length)];
            Model pedModel = new Model(selectedModel);
            
            if (!pedModel.IsValid)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"JM Callouts Remastered: Invalid model {selectedModel}, using fallback model S_F_Y_HOOKER_01");
                }
                else
                {
                    Settings.EnableDebugLogging= false;
                }
                pedModel = new Model("S_F_Y_HOOKER_01");
            }
            
            pedModel.LoadAndWait();
            
            Suspect = new Ped(pedModel, Spawnpoint, 0f);
            Suspect.IsPersistent = true;
            Suspect.BlockPermanentEvents = true;
            Suspect.IsValid();
            Suspect.Exists();

            Suspect.Tasks.PlayAnimation(new AnimationDictionary("mp_safehouse"), "lap_dance_girl", -1f, AnimationFlags.Loop);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.DeepPink;
            SuspectBlip.IsRouteEnabled = true;

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (Suspect != null && Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestFemaleCode2Backup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illgal Prostitution", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
            }

             if (MainPlayer.DistanceTo(Suspect) <= 10f)
             {

                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;

                    try 
                    {
                        if (counter == 1)
                        {
                            JMCommonLib.TurnPedToPlayer(Suspect);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: Excuse me, miss. Can I speak to you for a moment?");
                            }

                            if (Settings.EnableGeminiTTS)
                            {
                                GeminiTTSManager.Speak("Excuse me, miss. Can I speak to you for a moment?", "Puck", 0.5f);
                            }
                        }
                        if (counter == 2)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-11"), "cs_josh_dual-11", -1f, AnimationFlags.Loop);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: Of course, Officer. What's going on?");
                            }

                            if (Settings.EnableGeminiTTS)
                            {
                                GeminiTTSManager.Speak("Of course, Officer. What's going on?", "", 0.5f);
                            }
                        }
                        if (counter == 3)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1, AnimationFlags.Loop);

                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: We received a call about illegal prostitution activity in this area. Are you involved in that?");
                            }

                            if (Settings.EnableGeminiTTS)
                            {
                                GeminiTTSManager.Speak("We received a call about illegal prostitution activity in this area. Are you involved in that?", "Puck", 0.5f);
                            }
                        }
                        if (counter == 4)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-11"), "cs_josh_dual-11", -1f, AnimationFlags.Loop);

                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: No, Officer. I'm just waiting for my boyfriend");
                            }

                            if (Settings.EnableGeminiTTS)
                            {
                                GeminiTTSManager.Speak("No, Officer. I'm just waiting for my boyfriend. Why would I be doing that? That's a such accusation.", "", 0.5f);
                            }
                        }
                        if (counter == 5)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1, AnimationFlags.Loop);

                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("Player--: I see. Can I have your ID, please? I need to check if you have any outstanding warrants or criminal records.");
                            }

                            if (Settings.EnableGeminiTTS)
                            {
                                GeminiTTSManager.Speak("I see. Can I have your ID, please? I need to check if you have any outstanding warrants or criminal records.", "Puck", 0.5f);
                            }
                        }
                        if (counter == 6)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("mini@atm_femaleenter"), "enter", 1f, AnimationFlags.UpperBodyOnly);

                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: Sure, here it is.");
                            }

                            if(Settings.EnableGeminiTTS)
                            {
                                GeminiTTSManager.Speak("Sure, here it is.");
                            }
                        }
                        if (counter == 7)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1f, AnimationFlags.Loop);

                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: Yes, thank you. Just stand by for me, please.");
                            }

                            if (Settings.EnableGeminiTTS)
                            {
                                GeminiTTSManager.Speak("Yes, thank you. Just stand by for me, please.");
                            }
                        }
                        if (counter == 8)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-11"), "cs_josh_dual-11", -1f, AnimationFlags.Loop);

                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~y~Suspect~w~: No problem, Officer. I'll be right here.");
                            }

                            if (Settings.EnableGeminiTTS)
                            {
                                GeminiTTSManager.Speak("No problem, Officer. I'll be right here.", "", 0.5f);
                            }
                        }
                        if (counter == 9)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1f, AnimationFlags.Loop);

                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle("~b~Player~w~: Thank you for your cooperation.");
                            }

                            if (Settings.EnableGeminiTTS)
                            {
                                GeminiTTSManager.Speak("Thank you for your cooperation.", "Puck", 0.5f);
                            }
                        }
                        if (counter == 10)
                        {
                            GeminiTTSManager.Stop();
                            Game.DisplaySubtitle("Conversation Ended.");
                            Suspect.Tasks.FightAgainst(MainPlayer);
                            Suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 999, true);
                            Suspect.Armor = 2500;
                            MainPlayer.Armor = 2500;
                        }
                    }
                    catch (Exception e)
                    {
                        Game.LogTrivial("[LOG]: JM Callouts Remastered - Illegal Prostitution callout error: " + e.Message);
                        LoggingManager.Log("[LOG]: JM Callouts Remastered - Illegal Prostitution callout error: " + e.Message);
                        LoggingManager.Log("[LOG]: JM Callouts Remastered - Illegal Prostitution callout error: " + e.StackTrace);
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JMCallouts Remastered", "~r~Error", "~w~An error occurred while processing the callout. Please check the log for details.");
                    }
                }
             }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("~r~Callout Failed!", "~w~You'll get 'em next time, bro.", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.MissionMessages = false;
                }
                    
                End();

               
            }

            if(Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }

            base.Process();
        }

        public override void End()
        {
            if (Suspect != null && Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Prostitution", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Illegal Prostitution is Code 4!");
                LoggingManager.Log("JM Callouts Remastered - Illegal Prostitution is Code 4!");
            }


            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Illegal Prostitution is under control", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }
                base.End();
        }
    }
}
