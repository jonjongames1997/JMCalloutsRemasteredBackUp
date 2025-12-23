using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Trespassing On School Property", CalloutProbability.Medium, "An individual trespassing on school property", "Code 2", "LSPD")]

    public class TrespassingOnSchoolGrounds : Callout
    {
        private static readonly string[] wepList = new string[] { "WEAPON_PISTOL", "WEAPON_STUNGUN", "WEAPON_DAGGER", "WEAPON_KNIFE", "WEAPON_WRENCH", "WEAPON_RAYPISTOL", "WEAPON_AUTOSHOTGUN", "WEAPON_ASSAULTRIFLE", "WEAPON_CARBINERIFLE" };
        private static Vector3 spawnpoint;
        private static Blip blip;
        private static Ped suspect;
        private static int counter;
        private static string malefemale;
        private enum ScenarioType { Compliant, Aggressive, Fleeing }
        private static ScenarioType scenario;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(-1602.71f, 206.43f, 59.28f),
                new(-1730.87f, 142.48f, 64.37f),
                new(-1662.15f, 255.49f, 62.39f),
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JM_TrespassingSchool_Crime", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "An unknown individual trespassing on school property");
            CalloutMessage = "Suspicious Individual On School Grounds Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Trespassing On School Grounds callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On School Property", "~b~Dispatch~w~: Suspect has been spotted! Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            else
            {
                Settings.ConsoleCommandHelp = false;
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            scenario = (ScenarioType)new Random().Next(0, 3); // Randomly pick a scenario

            suspect = new Ped(spawnpoint);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();
            suspect.Exists();

            blip = suspect.AttachBlip();
            blip.Color = System.Drawing.Color.Red;
            blip.IsRouteEnabled = true;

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
            if (blip != null && blip.Exists()) blip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (suspect != null && suspect.Exists() && MainPlayer.DistanceTo(suspect) <= 10f)
            {

                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;
                    try
                    {
                        switch (scenario)
                        {
                            case ScenarioType.Compliant:
                                if (counter == 1)
                                {
                                    JMCommonLib.TurnPedToPlayer(suspect);
                                    Game.DisplaySubtitle("~b~You~w~: Police Department. Stop where I can see you " + malefemale + ". I want to talk to you.");
                                }
                                if (counter == 2)
                                {
                                    JMCommonLib.PlayPedAnimation(suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                    Game.DisplaySubtitle("~r~Suspect~w~: Sorry officer, I didn't mean any trouble.");
                                }
                                if (counter == 3)
                                {
                                    JMCommonLib.PlayPedAnimation(suspect, "rcmjosh1", "idle", -1, AnimationFlags.Loop);
                                    Game.DisplaySubtitle("~b~You~w~: Please leave the premises and don't return without permission.");
                                }
                                if (counter == 4)
                                {   
                                    JMCommonLib.PlayPedAnimation(suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                    Game.DisplaySubtitle("~r~Suspect~w~: Understood, I'm leaving now.");
                                    GameFiber.Yield();
                                    suspect.Tasks.Wander();
                                    End();
                                }
                                break;

                            case ScenarioType.Aggressive:
                                if (counter == 1)
                                {
                                    JMCommonLib.TurnPedToPlayer(suspect);
                                    Game.DisplaySubtitle("~b~You~w~: Police Department. Stop where I can see you " + malefemale + ". I want to talk to you.");
                                }
                                if (counter == 2)
                                {
                                    JMCommonLib.PlayPedAnimation(suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                    Game.DisplaySubtitle("~r~Suspect~w~: What now?");
                                }
                                if (counter == 3)
                                {
                                    JMCommonLib.PlayPedAnimation(suspect, "rcmjosh1", "idle", -1, AnimationFlags.Loop);
                                    Game.DisplaySubtitle("~b~You~w~: I have gotten reports of you trespassing on the school grounds without a visitor's pass. Why are you refusing a visitor's pass from the school staff?");
                                }
                                if (counter == 4)
                                {
                                    JMCommonLib.PlayPedAnimation(suspect, "josh_1_int-11", "enter", -1, AnimationFlags.Loop);
                                    Game.DisplaySubtitle("~r~Suspect~w~: I am a student here at ULSA. Why you come up with that malarkey?");
                                }
                                if (counter == 5)
                                {
                                    JMCommonLib.PlayPedAnimation(suspect, "rcmjosh1", "idle", -1, AnimationFlags.Loop);
                                    Game.DisplaySubtitle("~b~You~w~: Are you sure? I will review the CCTV Footage, you better tell me the truth and be honest.");
                                }
                                if (counter == 6)
                                {
                                    JMCommonLib.PlayPedAnimation(suspect, "josh_1_int-11", "enter", -1, AnimationFlags.UpperBodyOnly);
                                    Game.DisplaySubtitle("~r~Suspect~w~: Shit! They know I am not a student here. Take your last breath of fresh air, Motherfucker!");
                                    suspect.Inventory.GiveNewWeapon(wepList[new Random().Next(wepList.Length)], 500, true);
                                    suspect.Tasks.FightAgainst(MainPlayer);
                                }
                                break;

                            case ScenarioType.Fleeing:
                                if (counter == 1)
                                {
                                    JMCommonLib.TurnPedToPlayer(suspect);
                                    Game.DisplaySubtitle("~b~You~w~: Police Department. Stop where I can see you " + malefemale + ". I want to talk to you.");
                                }
                                if (counter == 2)
                                {
                                    JMCommonLib.PlayPedAnimation(suspect, "josh_1_int-11", "enter", -1, AnimationFlags.UpperBodyOnly);
                                    Game.DisplaySubtitle("~r~Suspect~w~: I... I can't talk right now!");
                                    GameFiber.Yield();
                                    suspect.Tasks.ReactAndFlee(MainPlayer);
                                    End();
                                }
                                break;
                        }
                    }
                    catch (Exception error)
                    {
                        Game.LogTrivial($"JM Callouts Remastered Error: {error.StackTrace}");
                        Game.LogTrivial($"JM Callouts Remastered Error: {error.Message}");
                        LoggingManager.Log($"JM Callouts Remastered Error: {error.StackTrace}");
                        LoggingManager.Log($"JM Callouts Remastered Error: {error.Message}");
                    }
                }


                base.Process();
            }

            if(MainPlayer.IsDead)
            {
                if (Settings.HelpMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.HelpMessages = false;
                }

                End();
            }

            if(Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                if (Settings.HelpMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Nice work, Officer!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.HelpMessages = false;
                }

                End();
            }
        }

        public override void End()
        {
            base.End();
            if (suspect != null && suspect.Exists()) suspect.Dismiss();
            if (blip != null && blip.Exists()) blip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On School Property", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Trespassing on School Property is under control", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);

            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Trespassing on School Property is code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }
    }
}
