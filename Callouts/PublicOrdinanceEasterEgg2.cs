using CalloutInterfaceAPI;
using System.Collections.Generic;
using System.Drawing;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Public Ordinance - Streamer Easter Egg 2", CalloutProbability.Medium, "A Twitch streamer yelling and screaming 'You're Banned'", "CODE 2", "LSPD")]

    internal class PublicOrdinanceEasterEgg2 : Callout
    {
        private static readonly string[] pedList = new string[] { "a_m_m_afriamer_01", "a_m_y_downtown_01", "a_m_m_farmer_01", "a_m_m_fatlatin_01", "a_f_m_fatcult_01", "a_f_m_fatwhite_01", "a_m_m_genfat_01" };
        private static Vector3 spawnpoint;
        private static Blip susBlip;
        private static Ped suspect;
        private static int counter;
        private static string malefemale;
        private static string copMaleFemale;


        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(-802.29f, 172.75f, 72.84f), // Michael's House
                new(-7.00f, 515.00f, 174.64f), // Franklin's House in Vinewood
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_DISTURBANCE_02", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Streamer_Loud_Callout");
            CalloutMessage = "Streamer_Loud_Title";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }


        public override bool OnCalloutAccepted()
        { 
            Game.LogTrivial("[JM Callouts LOG]: Public Ordinance Easter Egg 2 callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Public Ordinance Easter Egg 2", "Dispatch_Backup_Request");

            Game.DisplayHelp("Dialog_Help_Message" + Settings.EndCall.ToString(),5000);

             LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");


            suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], spawnpoint, 0f)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.IsValid();

            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@lazlow@hi_dancefloor@"), "dancecrowd_li_11_hu_shimmy_laz", -1f, AnimationFlags.Loop);

            susBlip = suspect.AttachBlip();
            susBlip.Color = Color.Yellow;
            susBlip.Alpha = 0.75f;
            susBlip.IsRouteEnabled = true;

            if (suspect.IsMale)
                malefemale = "sir";
            else
                malefemale = "ma'am";

            if (MainPlayer.IsMale)
                copMaleFemale = "Sir";
            else
                copMaleFemale = "Ma'am";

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

            if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup(MainPlayer.Position);
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "Streamer_Loud_Title", "Dispatch_Backup_Request");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Requesting_Code_2_Backup_Audio");
            }

            if(MainPlayer.DistanceTo(suspect) <= 10f)
            {

                if (Game.IsKeyDown(Settings.Dialog))
                {
                  
                }

                if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
                {
                    if (Settings.MissionMessages)
                    {
                        BigMessageThread bigMessage = new BigMessageThread();
                        bigMessage.MessageInstance.ShowColoredShard("MissionFailed_Title", "MissionFailed_Subtitle", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black,5000);
                    }
                    else
                    {
                        Settings.MissionMessages = false;
                        return;
                    }

                    End();
                }
            } 

            base.Process();
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if(susBlip) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "Streamer_Loud_Title", "Code4_Subtitle");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            Game.LogTrivial("[LOG]: JM Callouts Remastered - Public Ordinance Easter Egg 2 is Code 4!");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("Code4_Title", "Streamer_Code4_Subtitle", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black,5000);
            }
            else
            {
                Settings.MissionMessages = false;
                return;
            }


            base.End();

        }
    }
}
