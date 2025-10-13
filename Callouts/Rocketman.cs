using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{


    [CalloutInterface("[JM Callouts] Rocketman", CalloutProbability.Medium, "Reports of a civilian carrying an explosive weapon", "Code 3", "SWAT")]

    public class Rocketman : Callout
    {
        private static readonly string[] pedList = new string[] { "ig_abigail", "u_m_y_abner", "a_m_o_acult_02", "a_m_m_afriamer_01", "ig_mp_agent14", "ig_amandatownley", "csb_anita", "ig_ashley", "g_m_y_ballaorig_01", "g_f_y_ballas_01", "ig_wendy", "ig_luchadora", "ig_agatha", "ig_georginacheng", "ig_mason_duggan", "ig_imani" };
        private static readonly string[] wepList = new string[] { "WEAPON_RPG", "WEAPON_HOMINGLAUNCHER", "WEAPON_FIREWORK" };
        private static Ped suspect;
        private static Blip susBlip;
        private static Vector3 spawnpoint;
        private static int counter;
        private static string malefemale;
        private static readonly int armorCount = 4700;
        private static string pedGender;


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(1000f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_BRANDISHING_WEAPON_02", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Citizen's reporting a individual carrying an explosive weapon.");
            CalloutMessage = "Rocketman Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered Log: Rocketman callout accepted!");
                LoggingManager.Log("JMCallouts Remastered Log: Rocketman callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Rocketman", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 3~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            else
            {
                Settings.ConsoleCommandHelp = false;
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_3_Audio Here_Comes_Rocketman");


            suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], spawnpoint, 0f)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.IsValid();

            suspect.Inventory.GiveNewWeapon(wepList[new Random().Next((int)wepList.Length)], 500, true);

            susBlip = suspect.AttachBlip();
            susBlip.Color = System.Drawing.Color.Red;
            susBlip.IsRouteEnabled = true;

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (suspect.IsMale)
                pedGender = "he";
            else
                pedGender = "she";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect) suspect.Delete();
            if (susBlip) susBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1f);
                            Game.DisplaySubtitle("~b~You~w~: POLICE! Drop the weapon or you'll be fucking shot!");
                        }
                        if (counter == 2)
                        {
                            Game.DisplaySubtitle("~r~Suspect~w~: What goin' on?");
                        }
                        if (counter == 3)
                        {
                            Game.DisplaySubtitle("~b~You~w~: DROP THE WEAPON, NOW " + malefemale + "!");
                        }
                        if (counter == 4)
                        {
                            Game.DisplaySubtitle("~r~Suspect~w~: Not until you tell me what's goin' on.");
                        }
                        if (counter == 5)
                        {
                            Game.DisplaySubtitle("~b~You~w~: We've gotten reports of you threatening people with that explosive weapon. Drop it now, I'm not gonna say it again, " + malefemale + ".");
                        }
                        if (counter == 6)
                        {
                            Game.DisplaySubtitle("~r~Suspect~w~: Go fuck yourself, PO PO!");
                        }
                        if (counter == 7)
                        {
                            Game.DisplaySubtitle("~b~You~w~: Chief, suspect is not complying with commands and not dropping the weapon.");
                        }
                        if (counter == 8)
                        {
                            Game.DisplaySubtitle("~b~Chief~w~: If " + malefemale + " points the weapon at you, ~r~LETHAL FORCE~w~ is authorized.");
                        }
                        if (counter == 9)
                        {
                            Game.DisplaySubtitle("~b~You~w~: 10-4, Chief.");
                        }
                        if (counter == 10)
                        {
                            Game.DisplaySubtitle("~b~You~w~: " + malefemale + ", Just drop the weapon, we don't want to shoot you. It's not worth it. Do you have kids?");
                        }
                        if (counter == 11)
                        {
                            Game.DisplaySubtitle("~r~Suspect~w~: Fuck you!");
                        }
                        if(counter == 12)
                        {
                            suspect.Tasks.FightAgainst(MainPlayer);
                            suspect.Armor = armorCount;
                            MainPlayer.Armor = 4500;
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JM Callouts [LOG]: Error located in Rocketman callout: " + ex.StackTrace);
                        Game.LogTrivial("JM Callouts [LOG]: Error located in Rocketman callout: " + ex.Message);
                        LoggingManager.Log("JM Callouts [LOG]: Error located in Rocketman callout: " + ex.Message);
                        LoggingManager.Log("JM Callouts [LOG]: Error located in Rocketman callout: " + ex.StackTrace);
                        Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JMCallouts Remastered", "~r~Error", "An error has occurred while executing Rocketman callout. See JMCalloutsRemastered.log and RagePluginHook.log for details. Report to dev.");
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
                    return;
                }

                End();
            }

            if (Game.IsKeyDown(Settings.EndCall))
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CALLOUT COMPLETE!", "Return to patrol.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);

                End();
            }

        }


        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (susBlip) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Rocketman", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            
            
            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Rocketman callout is now clear.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
                return;
            }

            base.End();

            Game.LogTrivial("JM Callouts Remastered [LOG]: Rocketman callout is Code 4!");
        }

    }
}