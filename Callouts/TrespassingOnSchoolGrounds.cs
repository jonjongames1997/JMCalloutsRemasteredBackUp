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
            if (Settings.DisableBlueLineDispatch == true)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Trespassing_On_School_Grounds_Callout_Audio_1");
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_TRESPASSING_01", spawnpoint);
            }
            CalloutInterfaceAPI.Functions.SendMessage(this, "An unknown individual trespassing on school property");
            CalloutMessage = "Suspicious Individual On School Grounds Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Trespassing On School Grounds callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On School Property", "~b~Dispatch~w~: Suspect has been spotted! Respond ~r~Code 2~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            scenario = (ScenarioType)new Random().Next(0, 3); // Randomly pick a scenario

            suspect = new Ped(spawnpoint);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();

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
            if (suspect) suspect.Delete();
            if (blip) blip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;

                    switch (scenario)
                    {
                        case ScenarioType.Compliant:
                            if (counter == 1)
                            {
                                NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1);
                                Game.DisplaySubtitle("~b~You~w~: Police Department. Stop where I can see you " + malefemale + ". I want to talk to you.");
                            }
                            if (counter == 2)
                            {
                                Game.DisplaySubtitle("~r~Suspect~w~: Sorry officer, I didn't mean any trouble.");
                            }
                            if (counter == 3)
                            {
                                Game.DisplaySubtitle("~b~You~w~: Please leave the premises and don't return without permission.");
                            }
                            if (counter == 4)
                            {
                                Game.DisplaySubtitle("~r~Suspect~w~: Understood, I'm leaving now.");
                                suspect.Tasks.Wander();
                                End();
                            }
                            break;

                        case ScenarioType.Aggressive:
                            if (counter == 1)
                            {
                                NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1);
                                Game.DisplaySubtitle("~b~You~w~: Police Department. Stop where I can see you " + malefemale + ". I want to talk to you.");
                            }
                            if (counter == 2)
                            {
                                Game.DisplaySubtitle("~r~Suspect~w~: What now?");
                            }
                            if (counter == 3)
                            {
                                Game.DisplaySubtitle("~b~You~w~: I have gotten reports of you trespassing on the school grounds without a visitor's pass. Why are you refusing a visitor's pass from the school staff?");
                            }
                            if (counter == 4)
                            {
                                Game.DisplaySubtitle("~r~Suspect~w~: I am a student here at ULSA. Why you come up with that malarkey?");
                            }
                            if (counter == 5)
                            {
                                Game.DisplaySubtitle("~b~You~w~: Are you sure? I will review the CCTV Footage, you better tell me the truth and be honest.");
                            }
                            if (counter == 6)
                            {
                                Game.DisplaySubtitle("~r~Suspect~w~: Shit! They know I am not a student here. Take your last breath of fresh air, Motherfucker!");
                                suspect.Inventory.GiveNewWeapon(wepList[new Random().Next(wepList.Length)], 500, true);
                                suspect.Tasks.FightAgainst(MainPlayer);
                            }
                            break;

                        case ScenarioType.Fleeing:
                            if (counter == 1)
                            {
                                NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(suspect, MainPlayer, -1);
                                Game.DisplaySubtitle("~b~You~w~: Police Department. Stop where I can see you " + malefemale + ". I want to talk to you.");
                            }
                            if (counter == 2)
                            {
                                Game.DisplaySubtitle("~r~Suspect~w~: I... I can't talk right now!");
                                suspect.Tasks.ReactAndFlee(MainPlayer);
                                End();
                            }
                            break;
                    }
                }

                base.Process();
            }

            else if (suspect.IsDead)
            {
                suspect.Dismiss();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On School Property", "~b~You~w~: Dispatch, we are ~r~CODE 4~w~. Show me back 10-8.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
                End();
            }
        }

        public override void End()
        {
            base.End();
            if (suspect) suspect.Dismiss();
            if (blip) blip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Trespassing On School Property", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Trespassing on School Property is under control", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            Game.LogTrivial("[JM Callouts Remastered Log]: Trespassing on School Property is code 4!");
        }
    }
}
