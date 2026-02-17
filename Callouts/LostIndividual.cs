using CalloutInterfaceAPI;


namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Lost Individual", CalloutProbability.Medium, "A citizen's report of a lost person", "Code 2", "LSPD")]

    public class LostIndividual : Callout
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
        private static string[] weplist = new string[] {"WEAPON_PISTOL", "WEAPON_COMBATPISTOL", "WEAPON_SNSPISTOL", "WEAPON_APPISTOL", "WEAPON_STUNGUN" };


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnPoint = new(-663.64f, -227.5f, 37.39f);
            heading = 70.58f;
            suspectSpawnpoint = new(-623.54f, -230.25f, 38.06f); // Second Suspect will spawn at this location 
            suspectHeading = 131.09f;
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Lost_Individual_Audio_1", spawnPoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Michael DeSanta reported his wife missing. Locate and help her get home safely, Officer.");
            CalloutMessage = "Lost Individual Reported";
            CalloutPosition = spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Lost Individual callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Lost Individual", "~b~Dispatch: ~w~Victim has been spotted. Respond ~r~Code 2.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Lost_Individual_Audio_2");



            // Amanda is a decoy in this situation //
            victim = new Ped("IG_AMANDATOWNLEY", spawnPoint, heading);
            victim.IsPersistent = true;
            victim.BlockPermanentEvents = true;
            victim.IsValid();
            victim.Exists();

            victim.Tasks.PlayAnimation(new AnimationDictionary("anim_heist@arcade@fortune@male@"), "reaction_confused", -1f, AnimationFlags.Loop);

            // Michael Spawns and equips a gun //
            suspect = new Ped("PLAYER_ZERO", suspectSpawnpoint, suspectHeading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.Exists();

            suspect.KeepTasks = true;
            suspect.Tasks.StandStill(3000);
            suspect.IsValid();

            vicBlip = victim.AttachBlip();
            vicBlip.Color = System.Drawing.Color.Yellow;
            vicBlip.IsRouteEnabled = true;
            vicBlip.Exists();

            susBlip = suspect.AttachBlip();
            susBlip.Color = System.Drawing.Color.DarkRed;
            susBlip.Exists();

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (victim != null && victim.Exists()) victim.Delete();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Lost Individual", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
            }

            try
            {
                if (MainPlayer.DistanceTo(victim) <= 10f)
                {

                    if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                    {
                        counter++;

                        if (counter == 1)
                        {
                            JMCommonLib.TurnPedToPlayer(victim);
                            victim.Tasks.PlayAnimation(new AnimationDictionary("special_ped@mani@trevor_1@trevor_1d"), "convo_trevor_whahellholaamigo_3", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Excuse me, citizen. Can you tell me what happened?");
                        }
                        if (counter == 2)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Victim~w~: Well, I was doing my grocery shopping for my family, somehow I managed to hit my head on a pole. I was knocked out for a few minutes. I don't remember the rest");
                        }
                        if (counter == 3)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("special_ped@mani@trevor_1@trevor_1d"), "convo_trevor_whahellholaamigo_3", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Okay. Do you need any medical attention?");
                        }
                        if (counter == 4)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~y~Victim~w~: No, I'll be fine. I'll just take some Tylenol and get some rest. I'll be okay.");
                        }
                        if (counter == 5)
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("special_ped@mani@trevor_1@trevor_1d"), "convo_trevor_whahellholaamigo_3", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("Conversation Ended!");
                        }
                        if (counter == 6)
                        {
                            suspect.Inventory.GiveNewWeapon(weplist[new Random().Next((int)weplist.Length)], 500, true);
                            suspect.Tasks.FightAgainstClosestHatedTarget(1000f);
                            victim.Tasks.FightAgainst(MainPlayer);
                            victim.Armor = 3500;
                            MainPlayer.Armor = 3500;
                            victim.Inventory.GiveNewWeapon(weplist[new Random().Next((int)weplist.Length)], 500, true);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Exception in Lost Individual callout: " + ex.Message);
                LoggingManager.Log("[JM Callouts Remastered Log]: Exception in Lost Individual callout: " + ex.Message);
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~r~JM Callouts Remastered", "~r~Error", "An error occurred during the Lost Individual callout. Check logs for details and report it to the developer ASAP.");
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

            base.Process();
        }

        public override void End()
        {
            if (suspect != null && suspect.Exists()) suspect.Dismiss();
            if (victim != null && victim.Exists()) victim.Dismiss();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Lost Individual", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Lost Individual is safe and sound.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered]: Lost Individual is CODE 4!");

                LoggingManager.Log("[JM Callouts Remastered]: Lost Individual is CODE 4!");
            }

            base.End();
        }
    }
}
