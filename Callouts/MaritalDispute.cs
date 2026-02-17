using CalloutInterfaceAPI;
using JMCalloutsRemastered.Stuff; // Add this using statement

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Marital Dispute - Mirror Park", CalloutProbability.Medium, "A marital dispute in progress", "Code 2", "LSPD")]

    public class MaritalDispute : Callout
    {
        // General Variables //
        private static readonly string[] malePedList = new string[] { "u_m_y_abner", "a_m_o_acult_02", "a_m_m_afriamer_01", "u_m_m_aldinapoli", "s_m_y_ammucity_01", "s_m_m_ammucountry" };
        private static readonly string[] femalePedList = new string[] { "ig_abigail", "csb_anita", "cs_denise", "a_f_m_fatcult_01", "ig_magenta", "ig_tonya" };
        private static Ped victim;
        private static Ped victim2;
        private static Vector3 spawnpoint;
        private static Vector3 spawnpoint2;
        private static Blip blip1;
        private static Blip blip2;
        private static float vicHeading1;
        private static float vicHeading2;
        private static string malefemale;
        private static string copGender;
        private static int counter;


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new(1254.27f, -668.40f, 67.61f);
            vicHeading1 = 317.27f;
            spawnpoint2 = new(1249.22f, -654.97f, 67.72f);
            vicHeading2 = 209.94f;
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 1000f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Marital_Dispute_Crime", spawnpoint);
            
            // Play custom sound when callout is displayed
            AudioManager.PlayAudio("callout_alert.mp3");
            
            CalloutInterfaceAPI.Functions.SendMessage(this, "Marital Dispute in progress");
            CalloutMessage = "Marital Dispute In Progress";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }


        public override bool OnCalloutAccepted()
        {

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Marital Dispute callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Marital Dispute", "~b~Dispatch: ~w~Victim has been spotted. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            victim = new Ped(malePedList[new Random().Next((int)malePedList.Length)], spawnpoint, vicHeading1);

            victim.IsPersistent = true;
            victim.BlockPermanentEvents = true;

            victim.IsValid();
            victim.Exists();

            victim2 = new Ped(femalePedList[new Random().Next((int)femalePedList.Length)], spawnpoint2, vicHeading2);
            victim2.IsPersistent = true;
            victim2.BlockPermanentEvents = true;
            victim2.IsValid();
            victim2.Exists();

            blip1 = victim.AttachBlip();
            blip1.Color = System.Drawing.Color.Yellow;
            blip1.IsRouteEnabled = true;
            blip1.Exists();

            blip2 = victim2.AttachBlip();
            blip2.Color = System.Drawing.Color.Yellow;
            blip2.Exists();

            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@waving@male"), "ground_wave", -1f, AnimationFlags.Loop);

            if (victim.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (MainPlayer.IsMale)
                copGender = "Sir";
            else
                copGender = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (victim != null && victim.Exists()) victim.Delete();
            if (victim2 != null && victim2.Exists()) victim2.Delete();
            if (blip1 != null && blip1.Exists()) blip1.Delete();
            if (blip2 != null && blip2.Exists()) blip2.Delete();
            
            // Stop audio when callout is not accepted
            AudioManager.StopAudio();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Marital Dispute", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (MainPlayer.DistanceTo(victim) <= 10f)
            {
                try
                {
                    if (Game.IsKeyDown(Settings.Dialog))
                    {
                        counter++;

                        if (counter == 1)
                        {
                            JMCommonLib.TurnPedToPlayer(victim);
                            Game.DisplaySubtitle("~b~You~w~: Hello, what's seems to be the issue?");
                        }
                        if (counter == 2)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Victim~w~: The wife and I were arguing about how I keep coming home late drunk and shit. I told her that I'm having a boys night out.");
                        }
                        if (counter == 3)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Ok. Go on.");
                        }
                        if (counter == 4)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Victim~w~: Then she grabbed her chancla and threw punches at me. I got a few bruises here and there but I'm fine.");
                        }
                        if (counter == 5)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Would you like to press charges against her?");
                        }
                        if (counter == 6)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Vicim~w~: HELL YEAH! That woman is psycho crazy.");
                        }
                        if (counter == 7)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Ok, I will take it from here. Stay stay tight and we'll go from here.");
                        }
                        if (counter == 8)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Victim~w~: Ok. No worries, " + Settings.Rank + ".");
                        }
                        if (counter == 9)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("Convo ended. Deal with the situation you may see fit.");
                        }
                        if (counter == 10)
                        {
                            // Play dramatic sound when suspect pulls weapon
                            AudioManager.PlayAudio("weapon_drawn.wav");
                            
                            victim2.Inventory.GiveNewWeapon("WEAPON_GUSENBERG", 9999, true);
                            Game.DisplaySubtitle("~r~Suspect~w~: Say hello to my wittle fwiend!");
                            AudioManager.PlayAudio("scarface.wav");
                            victim2.Tasks.FightAgainst(victim);
                            victim2.Armor = 1000;
                            victim.Tasks.Cower(5000);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Game.LogTrivial("[LOG]: JM Callouts Remastered - Marital Dispute callout error: " + ex.Message);
                    Game.LogTrivial("[LOG]: JM Callouts Remastered - Marital Dispute callout error: " + ex.StackTrace);
                    LoggingManager.Log("[LOG]: JM Callouts Remastered - Marital Dispute callout error: " + ex.Message);
                    LoggingManager.Log("[LOG]: JM Callouts Remastered - Marital Dispute callout error: " + ex.StackTrace);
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
                    }

                    End();
                }
            }

               base.Process();
        }

        public override void End()
        {
            if (victim != null && victim.Exists()) victim.Delete();
            if (victim2 != null && victim2.Exists()) victim2.Delete();
            if (blip1 != null && blip1.Exists()) blip1.Delete();
            if (blip2 != null && blip2.Exists()) blip2.Delete();
            
            // Stop any playing audio when callout ends
            AudioManager.StopAudio();
            
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Marital Dispute", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "You have resolved the situation.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            base.End();

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Marital Dispute is Code 4!");
            }
        }
    }
}
