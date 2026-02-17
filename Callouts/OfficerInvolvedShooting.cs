using CalloutInterfaceAPI;
using RAGENativeUI;
using RAGENativeUI.Elements;
using RAGENativeUI.PauseMenu;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Officer Involved Shooting", CalloutProbability.Medium, "Officer Involved Shooting Reported", "Code 3", "LSPD")]

    public class OfficerInvolvedShooting : Callout
    {

        private static readonly string[] copList = new string[] { "s_f_y_cop_01", "s_m_y_cop_01", "csb_cop", "s_f_y_sheriff_01", "s_m_y_sheriff_01" };
        private static Ped suspect;
        private static Ped cop;
        private static Vector3 spawnpoint;
        private static Vector3 suspectSpawn;
        private static float heading;
        private static float susHeading;
        private static Blip copBlip;
        private static Blip suspectBlip;
        private static Blip vehicleBlip;
        private static readonly string[] emergencyVehicleList = new string[] { "police", "police2", "police3", "police4", "sheriff", "sheriff2", "police5", "polgauntlet", "policeb", "fbi", "fbi2", "riot", "policeold1", "policeold2", "poldominator10", "poldorado", "polgreenwood", "polimpaler5", "polimpaler6", "polcaracara", "polcoquette4", "polfaction2", "polterminus", "policeb2" };
        private static Vector3 vehicleSpawn;
        private static Vehicle LawEnforcementVehicle;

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

            spawnpoint = new(1115.81873f, -3115.11768f, 5.80089569f);
            heading = 267.799866f;
            suspectSpawn = new(1147.40564f, -3114.71729f, 5.8009f);
            susHeading = 110.051826f;
            vehicleSpawn = new(1101.583f, -3107.8103f, 5.900779f);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_ShotsFired", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Officer Involved Shooting Reported");
            CalloutMessage = "Officer Involved Shooting Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered [Log]: Officer Involved Shooting callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Officer Involved Shooting", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 3~w~.");

            Game.DisplayNotification("3dtextures", "mpgroundlogo_cops", "~b~Chief of Police", "Chief McChuckleson", "Lethal Force Is Authorized! Take him out, damn it!");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("LETHALFORCEISAUTHORIZED");

            cop = new Ped(copList[new Random().Next((int)copList.Length)], spawnpoint, 0f);
            cop.IsPersistent = true;
            cop.BlockPermanentEvents = true;

            cop.IsValid();
            cop.Exists();

            suspect = new Ped(suspectSpawn, susHeading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();
            suspect.Exists();

            suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);

            suspect.Armor = 3500;

            LawEnforcementVehicle = new Vehicle(emergencyVehicleList[new Random().Next((int)emergencyVehicleList.Length)], vehicleSpawn, 0f)
            {
                IsPersistent = true
            };
            LawEnforcementVehicle.IsValid();
            LawEnforcementVehicle.Exists();

            if(LawEnforcementVehicle != null && LawEnforcementVehicle.IsValid())
            {
                LawEnforcementVehicle.IsSirenOn = true;
                LawEnforcementVehicle.IsSirenSilent = true;
            }
            else
            {
                Game.LogTrivial("LawEnforcementVehicle is null or invalid. Cannot enable emergency lights.");
                LoggingManager.Log("LawEnforcementVehicle is null or invalid. Cannot enable emergency lights.");
            }

            copBlip = cop.AttachBlip();
            copBlip.Color = System.Drawing.Color.Blue;
            copBlip.IsFriendly = true;
            copBlip.IsRouteEnabled = true;

            suspectBlip = suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.Red;

            vehicleBlip = LawEnforcementVehicle.AttachBlip();
            vehicleBlip.Color = System.Drawing.Color.LightBlue;


            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (cop != null && cop.Exists()) cop.Delete();
            if (copBlip != null && copBlip.Exists()) copBlip.Delete();
            if (LawEnforcementVehicle != null && LawEnforcementVehicle.Exists()) LawEnforcementVehicle.Delete();
            if (vehicleBlip != null && vehicleBlip.Exists()) vehicleBlip.Delete();
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestPanicBackup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Officer Involved Sooting", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (MainPlayer.DistanceTo(cop) <= 3500f)
            {

                cop.Tasks.FightAgainst(suspect);
                cop.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);
                cop.Armor = 3500;

                suspect.Tasks.FightAgainst(MainPlayer);
                suspect.Tasks.FightAgainst(cop);

                if (Game.IsKeyDown(Settings.CallAmbulanceKey))
                {
                    PolicingRedefined.API.BackupDispatchAPI.RequestEMSCode3Backup();
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Call_Ambulance_Audio");
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~b~Dispatch Center~w~", "~b~Dispatch~w~: An ambulance has been called to the scene.");
                }

                if (MainPlayer.IsDead)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }

                if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
                {
                    if (Settings.MissionMessages)
                    {
                        BigMessageThread bigMessage = new BigMessageThread();
                        bigMessage.MessageInstance.ShowColoredShard("CALLOUT COMPLETE!", "Return to patrol the skreets!", RAGENativeUI.HudColor.Yellow, RAGENativeUI.HudColor.Black, 5000);
                        NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
                    }
                    else
                    {
                        Settings.MissionMessages = false;
                    }

                    if (Settings.EnableDebugLogging)
                    {
                        Game.LogTrivial("[LOG]: JM Callouts Remastered - Officer Involved Shooting has been ended by the player.");
                        LoggingManager.Log("Officer Involved Shooting has been ended by the player.");
                    }
                    else
                    {
                       EnableDebugLogging = false;
                    }
                    End();
                }
            }

        }

        public override void End()
        {
            if (cop != null && cop.Exists()) cop.Delete();
            if (copBlip != null && copBlip.Exists()) copBlip.Delete();
            if (LawEnforcementVehicle != null && LawEnforcementVehicle.Exists()) LawEnforcementVehicle.Delete();
            if (vehicleBlip != null && vehicleBlip.Exists()) vehicleBlip.Delete();
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Officer Involved Shooting", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {

                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect Neutralized!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Officer Involved Shooting is Code 4!");
            }
            else
            {
                EnableDebugLogging = false;
            }

            base.End();
        }

    }
}
