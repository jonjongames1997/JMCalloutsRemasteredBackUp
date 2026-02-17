using CalloutInterfaceAPI;

namespace JMCalloutsRemastered
{


    [CalloutInterface("[JM Callouts] Person Carrying An Explosive Weapon", CalloutProbability.Medium, "Citizen's report of an individual carrying an explosive weapon", "CODE 3", "SWAT")]

    public class PersonCarryingAnExplosiveWeapon : Callout
    {

        private static readonly string[] wepList = new string[] { "WEAPON_RPG", "WEAPON_GRENADELAUNCHER", "WEAPON_GRENADELAUNCHER_SMOKE", "WEAPON_HOMINGLAUNCHER", "WEAPON_COMPACTLAUNCHER", "WEAPON_GRENADE", "WEAPON_MOLOTOV", "WEAPON_STICKYBOMB", "WEAPON_PROXMINE", "WEAPON_PIPEBOMB" };
        private static Ped suspect;
        private static Vector3 spawnpoint;
        private static Blip suspectBlip;
        private static int counter;
        private static string malefemale;


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(500f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JM_PersonCarryingAnExplosiveWeapon_Crime", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Explosive Weapon Reported");
            CalloutMessage = "Person With An Explosive Weapon Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered [LOG]: Person Carrying An Explosive Weapon has been accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Person Carrying An Explosive Weapon", "~b~Dispatch~w~: Suspect has been spotted! Respond ~r~Code 3~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_3_Audio", spawnpoint);

            suspect = new Ped(spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.IsValid();
            suspect.Exists();

            suspect.Inventory.GiveNewWeapon(wepList[new Random().Next((int)wepList.Length)], 10, true);

            suspectBlip = suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.Red;
            suspectBlip.Exists();

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
            }

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {
                counter++;

                try
                {
                    if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                    {
                        if (counter == 1)
                        {
                            JMCommonLib.TurnPedToPlayer(suspect);
                            Game.DisplaySubtitle("~b~Player~w~: Excuse me, citizen. Can I speak to you for a moment?");
                        }
                        if (counter == 2)
                        {
                            Game.DisplaySubtitle("~b~Player~w~: Excuse me, citizen. Can I speak to you for a moment?");
                        }
                        if (counter == 3)
                        {
                            Game.DisplaySubtitle("~y~Suspect~w~: Stay back! I warn you. I will harm somone!");
                        }
                        if (counter == 4)
                        {
                            Game.DisplaySubtitle("~b~Player~w~: I understand you are carrying an explosive weapon. Please put it down and we can talk about this.");
                        }
                        if (counter == 5)
                        {
                            Game.DisplaySubtitle("~y~Suspect~w~: I don't want to hurt anyone, but I need to get out of here!");
                        }
                        if (counter == 6)
                        {
                            Game.DisplaySubtitle("~b~Player~w~: I understand, but we need to resolve this peacefully. Please put down the weapon and we can talk about it.");
                        }
                        if (counter == 7)
                        {
                            Game.DisplaySubtitle("~y~Suspect~w~: Okay, okay. I'll put it down. Just don't hurt me.");
                        }
                        if (counter == 8)
                        {
                            Game.DisplaySubtitle("~b~Player~w~: Thank you for cooperating. Let's talk about what we can do to help you.");
                        }
                        if (counter == 9)
                        {
                            suspect.Tasks.FightAgainst(MainPlayer);
                            suspect.Armor = 1500;
                            suspect.Health = 1500;
                            MainPlayer.Armor = 1500;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Game.LogTrivial($"[ERROR]: {ex.Message}");
                    LoggingManager.Log($"[JMCallouts ERROR]: {ex.Message}");
                    Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered Error", "~r~An error occurred while processing the callout.", "Please check the game console for more details.");
                }
            }

            if (MainPlayer.IsDead)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }
        }

        public override void End()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Person Carrying An Explosive Weapon", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered [LOG]: Person Carrying An Explosive Weapon callout is Code 4!");
            }

            
            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect Neutralized!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }
            base.End();
        }
    }
}
