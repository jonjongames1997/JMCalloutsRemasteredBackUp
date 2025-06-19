using CalloutInterfaceAPI;
using LSPD_First_Response.Engine;
using static RAGENativeUI.Elements.UIMenuStatsPanel;
using LSPDFR_.API;
using CalloutInterfaceAPI.Records;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Supervisor Requested", CalloutProbability.Medium, "An officer requesting supervisor", "Code 2", "LEO")]

    public class SupervisorRequested : Callout
    {
        private static Ped suspect;
        private static Ped cop1;
        private static Blip susBlip;
        private static Blip copBlip;
        private static Vehicle copVehicle;
        private static Vector3 spawnpoint;
        private static Vector3 spawnpoint2;
        private static Vector3 spawnpoint3;
        private static float susheading;
        private static float copheading;
        private static readonly string[] emergencyVehicleList = new string[] { "POLICE", "POLICE2", "POLICE3", "SHERIFF", "SHERIFF2", "POLICE4", "FBI", "FBI2", "POLICEB", "POLICET", "POLICEOLD1", "POLICEOLD2", "POLICET3", "POLIMPALER5", "POLIMAPLER6", "POLGAUNTLET", "POLICE5", "poldominator10", "poldorado", "polgreenwood", "polimpaler5", "polimpaler6", "polcaracara", "polcoquette4", "polfaction2", "polterminus" };
        private static readonly string[] copPedList = new string[] { "s_f_y_cop_01", "s_m_y_cop_01", "csb_cop", "s_f_y_sheriff_01", "s_m_y_sheriff_01", "s_m_y_hwaycop_01", };
        private static int counter;
        private static string malefemale;
        private static string copGender;
        private static int scenarioType;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new(78.29f, -1456.59f, 29.29f);
            susheading = 326.97f;
            spawnpoint2 = new(85.85f, -1447.46f, 29.25f);
            copheading = 158.83f;
            spawnpoint3 = new(88.62f, -1452.89f, 28.72f);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_SupervisorRequest_Callout_Audio_01", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "An officer requesting a supervisor");
            CalloutMessage = "An Officer Requesting a Supervisor";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("JMCallouts [LOG]: Supervisor Requested callout has been accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Supervisor Requested", "~b~Dispatch: ~w~The officier has been spotted. Respond ~r~Code 2~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            // Randomly select a scenario
            scenarioType = new Random().Next(1, 4); // 1, 2, or 3

            suspect = new Ped(spawnpoint, susheading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();

            // Scenario-specific setup
            switch (scenarioType)
            {
                case 1: // Impaired suspect
                    StopThePed.API.Functions.setPedAlcoholOverLimit(suspect, false);
                    break;
                case 2: // Aggressive suspect
                    suspect.Tasks.FightAgainst(MainPlayer);
                    break;
                case 3:
                    suspect.Tasks.ReactAndFlee(suspect);
                    suspect.Inventory.GiveNewWeapon("WEAPON_PISTOL", 9999, true);
                    GameFiber.Wait(1000); // Wait a moment to ensure the weapon is ready
                    suspect.Tasks.FightAgainst(MainPlayer);
                    suspect.Armor = 1500; // Set high armor for the suspect
                    break;
            }

            copVehicle = new Vehicle(emergencyVehicleList[new Random().Next((int)emergencyVehicleList.Length)], spawnpoint3, 0f);
            copVehicle.IsPersistent = true;
            copVehicle.IsValid();

            // Ensure the cop vehicle exists and is valid
            if (copVehicle != null && copVehicle.IsValid())
            {
                // Turn on emergency lights
                copVehicle.IsSirenOn = true; // Activates the siren and emergency lights
                copVehicle.IsSirenSilent = true; // Keeps the siren silent while lights are active (optional)
            }
            else
            {
                Game.LogTrivial("copVehicle is null or invalid. Cannot enable emergency lights.");
                LoggingManager.Log("copVehicle is null or invalid. Cannot enable emergency lights.");
            }

            cop1 = new Ped(copPedList[new Random().Next((int)copPedList.Length)], spawnpoint2, copheading);
            cop1.IsPersistent = true;
            cop1.BlockPermanentEvents = true;
            cop1.IsValid();

            susBlip = suspect.AttachBlip();
            susBlip.Color = System.Drawing.Color.Yellow;
            susBlip.IsRouteEnabled = true;

            copBlip = cop1.AttachBlip();
            copBlip.Color = System.Drawing.Color.Blue;

            if (suspect.IsMale)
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
            if (suspect) suspect.Delete();
            if (cop1) cop1.Delete();
            if (susBlip) susBlip.Delete();
            if (copBlip) copBlip.Delete();
            if (copVehicle) copVehicle.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (MainPlayer.DistanceTo(cop1) <= 10f)
            {
                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(cop1, MainPlayer, -1);
                            Game.DisplaySubtitle("~b~You~w~: Hello, what seems to be the issue here, officer?");
                        }
                        if (counter == 2)
                        {
                            switch (scenarioType)
                            {
                                case 1:
                                    cop1.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_cop_idles@female@idle_b"), "idle_e", -1f, AnimationFlags.Loop);
                                    Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: I stopped this guy for harassing people. He seems impaired.");
                                    break;
                                case 2:
                                    Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: The suspect became aggressive and threatened me.");
                                    break;
                                case 3:
                                    Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: I ran his name and he has an outstanding warrant.");
                                    break;
                            }
                        }
                        if (counter == 3)
                        {
                            Game.DisplaySubtitle("~b~You~w~: Ok. Did you notice anything else that I need to know?");
                        }
                        if (counter == 4)
                        {
                            switch (scenarioType)
                            {
                                case 1:
                                    Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: He refused to show me his I.D., " + Settings.Rank.ToString() + ".");
                                    break;
                                case 2:
                                    Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: He tried to attack me when I asked for his I.D.");
                                    break;
                                case 3:
                                    Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: He denied having a warrant and refused to cooperate.");
                                    break;
                            }
                        }
                        if (counter == 5)
                        {
                            Game.DisplaySubtitle("~b~You~w~: Ok, I will take over this from here. Stay right here just in case, he does anything stupid.");
                        }
                        if (counter == 6)
                        {
                            Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: 10-4, I got your back " + Settings.Rank.ToString() + ".");
                        }
                        if (counter == 7)
                        {
                            Game.DisplaySubtitle("Convo ended. Handle the situation as you see fit.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JMCallouts [LOG]: Exception in Supervisor Requested callout: " + ex.Message);
                    }
                }

                if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }
            }

            base.Process();
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (cop1) cop1.Dismiss();
            if (susBlip) susBlip.Delete();
            if (copBlip) copBlip.Delete();
            if (copVehicle) copVehicle.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Supervisor Requested", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Supervisor Requested is Code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            base.End();

            Game.LogTrivial("[LOG]: JM Callouts Remastered - Supervisor Requested is Code 4!");
        }
    }
}
