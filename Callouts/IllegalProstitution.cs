using CalloutInterfaceAPI;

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
            
            Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JM Callouts Remastered Warning", "Illegal Prostitution Warning", "Some players may find this callout Disturbing/offensive. Player Discretion is advised.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Code_2_01", Spawnpoint);


            // move spawn slightly to the side of the road so the ped appears on the sidewalk/roadside
            var dirX = Spawnpoint.X - MainPlayer.Position.X;
            var dirY = Spawnpoint.Y - MainPlayer.Position.Y;
            var mag = (float)System.Math.Sqrt(dirX * dirX + dirY * dirY);
            if (mag == 0f) mag = 1f;
            dirX /= mag; dirY /= mag;
            // perpendicular vector (2D)
            var perpX = -dirY;
            var perpY = dirX;
            const float sideOffset = 2.5f; // meters to the side of the road
            var sideSpawn = new Vector3(Spawnpoint.X + perpX * sideOffset, Spawnpoint.Y + perpY * sideOffset, Spawnpoint.Z);

            Suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], sideSpawn, 1f);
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
            if (Suspect) Suspect.Delete();
            if (SuspectBlip) SuspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {

            if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestFemaleCode2Backup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illgal Prostitution", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
            }

             if (MainPlayer.DistanceTo(Suspect) <= 10f)
             {

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;

                    try 
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_LOOK_AT_ENTITY(Suspect, MainPlayer, -1);
                            Game.DisplaySubtitle("~b~Player~w~: Excuse me, miss. Can I speak to you for a moment?");
                        }
                        if (counter == 2)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-11"), "cs_josh_dual-11", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: Of course, Officer. What's going on?");
                        }
                        if (counter == 3)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: We received a call about illegal prostitution activity in this area. Are you involved in that?");
                        }
                        if (counter == 4)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-11"), "cs_josh_dual-11", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: No, Officer. I'm just waiting for my boyfriend");
                        }
                        if (counter == 5)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1, AnimationFlags.Loop);
                            Game.DisplaySubtitle("Player--: I see. Can I have your ID, please? I need to check if you have any outstanding warrants or criminal records.");
                        }
                        if (counter == 6)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("mini@atm_femaleenter"), "enter", 1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Suspect~w~: Sure, here it is.");
                        }
                        if (counter == 7)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Yes, thank you. Just stand by for me, please.");
                        }
                        if (counter == 8)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-11"), "cs_josh_dual-11", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Suspect~w~: No problem, Officer. I'll be right here.");
                        }
                        if (counter == 9)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_stand_impatient@female@no_sign@base"), "base", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Thank you for your cooperation.");
                        }
                        if (counter == 10)
                        {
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

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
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

                base.Process();
            }
        }

        public override void End()
        {
            if (Suspect) Suspect.Dismiss();
            if (SuspectBlip) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Illegal Prostitution", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Illegal Prostitution is Code 4!");
                LoggingManager.Log("JM Callouts Remastered - Illegal Prostitution is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Illegal Prostitution is under control", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }
            else
            {
                Settings.MissionMessages = false;
            }
                base.End();
        }
    }
}
