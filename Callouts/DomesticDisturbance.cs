using CalloutInterfaceAPI;
using RAGENativeUI.Elements;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Domestic Disturbance - Franklin's Old Crib", CalloutProbability.Medium, "Reports of a domestic disturbance", "Code 2", "LSPD")]

    public class DomesticDisturbance : Callout
    {
        // General Variables //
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
        private static string[] weaponList = new string[] { "weapon_crowbar", "weapon_pistol", "weapon_combatpistol", "weapon_doubleaction", "weapon_knife", "weapon_battleaxe", "weapon_switchblade" };

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnPoint = new(-9.02f, -1440.39f, 31.10f);
            heading = 204.81f;
            suspectSpawnpoint = new(-18.09f, -1432.39f, 31.10f);
            suspectHeading = 236.09f;
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_DomesticDisturbance_Callout_Audio_1", spawnPoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A Domestic Disturbance In Progress");
            CalloutMessage = "Reports of a domestic disturbance";
            CalloutPosition = spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("[JM Callouts Remastered Log]: Domestic Disturbance callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            victim = new Ped(spawnPoint, heading)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            victim.IsValid();

            victim.Tasks.PlayAnimation(new AnimationDictionary("friends@frj@ig_1"), "wave_a", -1f, AnimationFlags.Loop);

            StopThePed.API.Functions.setPedUnderDrugsInfluence(suspect, true);

            suspect = new Ped(suspectSpawnpoint, suspectHeading)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.KeepTasks = true;
            suspect.IsValid();
            susBlip = suspect.AttachBlip();
            susBlip.Color = System.Drawing.Color.Red;

            vicBlip = victim.AttachBlip();
            vicBlip.Color = System.Drawing.Color.DodgerBlue;
            vicBlip.IsRouteEnabled = true;

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect) suspect.Delete();
            if (susBlip) susBlip.Delete();
            if (victim) victim.Delete();
            if (vicBlip) vicBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if(MainPlayer.DistanceTo(victim) <= 10f)
            {
                Game.DisplayHelp("Call for back up at anytime by pressing ~y~" + Settings.CallBackUpUnitKey.ToString() + "~w~.", 5000);

                if(Game.IsKeyDown(Settings.CallBackUpUnitKey))
                {
                    LSPD_First_Response.Mod.API.Functions.RequestBackup(MainPlayer.Position, LSPD_First_Response.EBackupResponseType.Code2, LSPD_First_Response.EBackupUnitType.LocalUnit);
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance", "~b~You~w~: Dispatch, I have a ~g~Code 2~w~ Domestic Disturbance in progress. Requesting backup.");
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
                }

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(victim, MainPlayer, -1);
                            Game.DisplaySubtitle(Localization.Translate("DomesticDisturbance_Callout_Intro"));
                        }
                        if (counter == 2)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("DomesticDisturbance_Callout_Response1"));
                        }
                        if (counter == 3)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("DomesticDisturbance_Callout_OfficerResponse1"));
                        }
                        if (counter == 4)
                        {
                            Game.DisplaySubtitle(Localization.Translate("DomesticDisturbance_Callout_Response2"));
                        }
                        if (counter == 5)
                        {
                            Game.DisplaySubtitle(Localization.Translate("DomesticDisturbance_Callout_OfficerResponse2"));
                        }
                        if (counter == 6)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("DomesticDisturbance_Callout_Response3"));
                        }
                        if (counter == 7)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("DomesticDisturbance_Callout_OfficerResponse3"));
                        }
                        if(counter == 8)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("josh_1_int-5"), "cs_josh_dual-5", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("DomesticDisturbance_Callout_Response4"));
                        }
                        if(counter == 9)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("DomesticDisturbance_Callout_OfficerResponse4"));
                        }
                        if(counter == 10)
                        {
                            GameFiber.Wait(1000);
                            suspect.Tasks.FightAgainst(MainPlayer);
                            suspect.Inventory.GiveNewWeapon(weaponList[new Random().Next(weaponList.Length)], 500, true);
                            suspect.Armor = 1500;
                            MainPlayer.Armor = 1500;
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("[JM Callouts Remastered Log]: Exception in Domestic Disturbance callout: " + ex.Message);
                        Game.LogTrivial("[JM Callouts Remastered Log]: Exception in Domestic Disturbance callout: " + ex.StackTrace);
                        LoggingManager.Log("[JM Callouts Remastered Log]: Exception in Domestic Disturbance callout: " + ex.Message);
                        LoggingManager.Log("[JM Callouts Remastered Log]: Exception in Domestic Disturbance callout: " + ex.StackTrace);
                    }
                }
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {

                bool missionMessages = Settings.MissionMessages;
                if (missionMessages == true)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard(Localization.Translate("MISSION_FAILED_CALLOUT1"), Localization.Translate("MISSION_FAILED_CALLOUT2"), RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    missionMessages = false;
                    return;
                }

                End();
            }
        }

        public override void End()
        {
            if (victim) victim.Dismiss();
            if (suspect) suspect.Dismiss();
            if (vicBlip) vicBlip.Delete();
            if (susBlip) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Domestic Disturbance", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();
            bigMessage.MessageInstance.ShowColoredShard(Localization.Translate("MISSION_PASSED_Callout_Completed"), Localization.Translate("MISSION_PASSED_Callout_Completed2"), RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            base.End();

            Game.LogTrivial("[LOG]: JM Callouts Remastered - Domestic Disturbance is Code 4!");
        }
    }
}
