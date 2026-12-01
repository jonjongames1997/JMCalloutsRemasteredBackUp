using CalloutInterfaceAPI;
using LSPD_First_Response.Engine;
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
        private static readonly string[] emergencyVehicleList = new string[] { "POLICE", "POLICE2", "POLICE3", "SHERIFF", "SHERIFF2", "POLICE4", "FBI", "FBI2", "POLICEB", "POLICET", "POLICEOLD1", "POLICEOLD2", "POLICET3", "POLIMPALER5", "POLIMAPLER6", "POLGAUNTLET", "POLICE5", "poldominator10", "poldorado", "polgreenwood", "polimpaler5", "polimpaler6", "polcaracara", "polcoquette4", "polfaction2", "polterminus", "policeb2" };
        private static readonly string[] copPedList = new string[] { "s_f_y_cop_01", "s_m_y_cop_01", "csb_cop", "s_f_y_sheriff_01", "s_m_y_sheriff_01", "s_m_y_hwaycop_01", };
        private static int counter;
        private static string malefemale;
        private static string copGender;
        private static bool _dialogKeyWasDown;

        public static bool IsDlcInstalled(uint dlcHash)
        {
            return NativeFunction.CallByName<bool>("IS_DLC_PRESENT", dlcHash);
        }

        public override bool OnBeforeCalloutDisplayed()
        {
            if (!DLCChecker.AreRequiredDLCsInstalled())
            {
                string missing = DLCChecker.GetMissingDLC();
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~r~DLC Missing", "~w~JMCallouts Remastered", $"Required DLC '{missing}' is not installed. This callout will not function properly.");
                Game.LogTrivial("JMCallouts [LOG]: Required DLC '" + missing + "' is not installed. This callout will not function properly.");
                LoggingManager.Log("JMCallouts [LOG]: Required DLC '" + missing + "' is not installed. This callout will not function properly.");
                return false;
            }

            spawnpoint = new(78.29f, -1456.59f, 29.29f);
            susheading = 326.97f;
            spawnpoint2 = new(85.85f, -1447.46f, 29.25f);
            copheading = 158.83f;
            spawnpoint3 = new(88.62f, -1452.89f, 28.72f);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Supervisor_Request_01", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "An officer requesting a supervisor");
            CalloutMessage = "An Officer Requesting a Supervisor";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JMCallouts [LOG]: Supervisor Requested callout has been accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }


            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Supervisor Requested", "~b~Dispatch: ~w~The officier has been spotted. Respond ~r~Code 2~w~.");


            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");


            suspect = new Ped(spawnpoint, susheading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();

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
            _dialogKeyWasDown = false;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect.Exists()) suspect.Delete();
            if (cop1.Exists()) cop1.Delete();
            if (susBlip.Exists()) susBlip.Delete();
            if (copBlip.Exists()) copBlip.Delete();
            if (copVehicle.Exists()) copVehicle.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            try
            {
                if (MainPlayer.DistanceTo(cop1) <= 10f)
                {
                    bool dialogKeyDown = Game.IsKeyDown(System.Windows.Forms.Keys.Y);
                    bool dialogKeyPressed = dialogKeyDown && !_dialogKeyWasDown;
                    _dialogKeyWasDown = dialogKeyDown;

                    if (dialogKeyPressed)
                    {
                        counter++;

                        if (counter == 1)
                        {
                            JMCommonLib.TurnPedToPlayer(cop1);
                            Game.DisplaySubtitle("~b~You~w~: Hello, what seems to be the issue here, officer?");
                        }
                        if (counter == 2)
                        {
                            JMCommonLib.PlayPedAnimation(cop1, "amb@world_human_cop_idles@female@idle_b", "idle_e", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: I stopped this guy for harassing people. He seems impaired.");
                        }
                        if (counter == 3)
                        {
                            JMCommonLib.PlayPedAnimation(cop1, "josh_1_int-11", "cs_josh_dual-11", -1, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Ok. Did you notice anything else that I need to know?");
                        }
                        if (counter == 4)
                        {
                            JMCommonLib.PlayPedAnimation(cop1, "amb@world_human_cop_idles@female@idle_b", "idle_e", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: He refused to show me his I.D., " + Settings.Rank.ToString() + ".");
                        }
                        if (counter == 5)
                        {
                            JMCommonLib.PlayPedAnimation(cop1, "josh_1_int-11", "cs_josh_dual-11", -1, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Ok, I will take over this from here. Stay right here just in case, he does anything stupid.");
                        }
                        if (counter == 6)
                        {
                            JMCommonLib.PlayPedAnimation(cop1, "amb@world_human_cop_idles@female@idle_b", "idle_e", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~" + Settings.AIOfficerName.ToString() + "~w~: 10-4, I got your back " + Settings.Rank.ToString() + ".");
                        }
                        if (counter == 7)
                        {
                            JMCommonLib.PlayPedAnimation(cop1, "josh_1_int-11", "cs_josh_dual-11", -1, AnimationFlags.Loop);
                            Game.DisplaySubtitle("Convo ended. Handle the situation as you see fit.");
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("JMCallouts [LOG]: Exception in Supervisor Requested callout: " + ex.Message);
                LoggingManager.Log("JMCallouts [LOG]: Exception in Supervisor Requested callout: " + ex.Message);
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
            if (suspect.Exists()) suspect.Dismiss();
            if (cop1.Exists()) cop1.Dismiss();
            if (susBlip.Exists()) susBlip.Delete();
            if (copBlip.Exists()) copBlip.Delete();
            if (copVehicle.Exists()) copVehicle.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Supervisor Requested", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Supervisor Requested is Code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }


            base.End();

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Supervisor Requested is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }
    }
}
