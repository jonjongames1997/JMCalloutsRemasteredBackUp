using CalloutInterfaceAPI;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Public Ordinance - Streamer Easter Egg 2", CalloutProbability.Medium, "A Twitch streamer yelling and screaming 'You're Banned'", "CODE 2", "LSPD")]

    internal class PublicOrdinanceEasterEgg2 : Callout
    {
        private static readonly string[] pedList = new string[] { "a_m_m_afriamer_01", "a_m_y_downtown_01", "a_m_m_farmer_01", "a_m_m_fatlatin_01", "a_f_m_fatcult_01", "a_f_m_fatwhite_01", "a_m_m_genfat_01" };
        private static readonly Random rng = new Random(Environment.TickCount);

        private static Vector3 spawnpoint;
        private static Blip susBlip;
        private static Ped suspect;
        private static int counter;
        private static string malefemale;
        private static string copMaleFemale;
        // used to detect a single press of the dialog key
        private static bool dialogKeyHeld;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(-802.29f, 172.75f, 72.84f), // Michael's House
                new(-7.00f, 515.00f, 174.64f), // Franklin's House in Vinewood
            };

            // choose the nearest location to the player
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_TwitchStreamer01_Crime", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "");
            CalloutMessage = "Streamer_Loud_Title";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }


        public override bool OnCalloutAccepted()
        {

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts LOG]: Public Ordinance Easter Egg 2 callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Public Ordinance Easter Egg 2", "Dispatch_Backup_Request");

            if (Settings.HelpMessages)
            {
                Game.DisplayHelp("Press ~y~" + Settings.EndCall.ToString() + "~w~ to end the call. Press ~y~" + Settings.Dialog.ToString() + "~w~ to interact.", 7000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            // create the suspect with a better random seed
            suspect = new Ped(pedList[rng.Next(pedList.Length)], spawnpoint, 0f)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };

            // start with the streamer dancing
            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@lazlow@hi_dancefloor@"), "dancecrowd_li_11_hu_shimmy_laz", -1f, AnimationFlags.Loop);

            susBlip = suspect.AttachBlip();
            susBlip.Color = Color.Yellow;
            susBlip.Alpha = 0.75f;
            susBlip.IsRouteEnabled = true;

            malefemale = suspect.IsMale ? "sir" : "ma'am";
            copMaleFemale = MainPlayer.IsMale ? "Sir" : "Ma'am";

            counter = 0;
            dialogKeyHeld = false;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup(MainPlayer.Position);
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "Streamer_Loud_Title", "Dispatch_Backup_Request");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Requesting_Code_2_Backup_Audio");
            }

            // ensure suspect is valid before trying to use it
            if (suspect.IsValid())
            {
                if (MainPlayer.DistanceTo(suspect) <= 10f)
                {
                    // dialog key: trigger once per key press
                    if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                    {
                        if (!dialogKeyHeld)
                        {
                            dialogKeyHeld = true;
                            counter++;
                            
                            // Play audio and display streamer shouting
                            Utilities.AudioManager.PlayAudioFromFolder("StreamerEasterEgg2", "youre_banned.wav", 0.8f);
                            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~y~Streamer", "~w~You're banned!", "CHAR_SOCIAL_CLUB");
                            
                            // Make the streamer react with an angry gesture
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_no_way", 2.0f, AnimationFlags.None);
                            
                            if (Settings.EnableDebugLogging)
                            {
                                Game.LogTrivial($"[JM Callouts LOG]: Streamer interaction #{counter}");
                            }
                        }
                    }
                    else
                    {
                        dialogKeyHeld = false;

                        // Resume dancing animation after gesture completes
                        if (!IsPedPlayingAnimation(suspect, "anim@amb@nightclub@lazlow@hi_dancefloor@", "dancecrowd_li_11_hu_shimmy_laz"))
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@nightclub@lazlow@hi_dancefloor@"), "dancecrowd_li_11_hu_shimmy_laz", -1f, AnimationFlags.Loop);
                        }
                    }

                    if (MainPlayer.IsDead)
                    {
                        if (Settings.MissionMessages)
                        {
                            BigMessageThread bigMessage = new BigMessageThread();
                            bigMessage.MessageInstance.ShowColoredShard("Mission Failed!", "You'll get 'em next time mah boi!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                        }

                        End();
                    }
                }

                if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
                {

                    if (Settings.MissionMessages)
                    {
                        BigMessageThread bigMessage = new BigMessageThread();
                        bigMessage.MessageInstance.ShowColoredShard("Mission Complete!", "Situation under control.", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    }

                    End();
                }
            }

            base.Process();
        }

        public override void End()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "Streamer_Loud_Title", "Code4_Subtitle");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Public Ordinance Easter Egg 2 is Code 4!");
            }

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("Code 4!", "Situation under control", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black,5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }


            base.End();

        }

        private static bool IsPedPlayingAnimation(Ped ped, string animDict, string animName)
        {
            // This is a common pattern for checking if a ped is playing an animation in RAGEPluginHook
            return NativeFunction.CallByName<bool>("IS_ENTITY_PLAYING_ANIM", ped, animDict, animName, 3);
        }
    }
}
