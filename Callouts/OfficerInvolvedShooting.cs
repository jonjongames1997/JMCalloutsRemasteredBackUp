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
        private static readonly string[] emergencyVehicleList = new string[] { "police", "police2", "police3", "police4", "sheriff", "sheriff2", "police5", "polgauntlet", "policeb", "fbi", "fbi2", "riot", "policeold1", "policeold2", "poldominator10", "poldorado", "polgreenwood", "polimpaler5", "polimpaler6", "polcaracara", "polcoquette4", "polfaction2", "polterminus" };
        private static Vector3 vehicleSpawn;
        private static Vehicle LawEnforcementVehicle;


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new(1115.81873f, -3115.11768f, 5.80089569f);
            heading = 267.799866f;
            suspectSpawn = new(1147.40564f, -3114.71729f, 5.8009f);
            susHeading = 110.051826f;
            vehicleSpawn = new(1101.583f, -3107.8103f, 5.900779f);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            if (Settings.BlueLineDispatch)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_SHOTS_FIRED_AT_AN_OFFICER_03", spawnpoint);
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("CRIME_SHOTS_FIRED_AT_AN_OFFICER_03 JMCallouts_Officer_Involved_Shooting_Audio_01");
            }
            CalloutInterfaceAPI.Functions.SendMessage(this, "Officer Involved Shooting Reported");
            CalloutMessage = "Shooting occurred";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("JM Callouts Remastered [Log]: First Amendment Auditor callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Officer Involved Shooting", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 3~w~.");

            Game.DisplayNotification("3dtextures", "mpgroundlogo_cops", "~b~Chief of Police", "Chief McChuckleson", "Lethal Force Is Authorized! Take him out, damn it!");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("LETHALFORCEISAUTHORIZED");

            cop = new Ped(copList[new Random().Next((int)copList.Length)], spawnpoint, 0f);
            cop.IsPersistent = true;
            cop.BlockPermanentEvents = true;

            cop.IsValid();

            suspect = new Ped(suspectSpawn, susHeading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();

            suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);

            suspect.Armor = 3500;

            LawEnforcementVehicle = new Vehicle(emergencyVehicleList[new Random().Next((int)emergencyVehicleList.Length)], vehicleSpawn, 0f)
            {
                IsPersistent = true
            };
            LawEnforcementVehicle.IsValid();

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
            if (cop) cop.Delete();
            if (copBlip) copBlip.Delete();
            if (LawEnforcementVehicle) LawEnforcementVehicle.Delete();
            if (vehicleBlip) vehicleBlip.Delete();
            if (suspect) suspect.Delete();
            if (suspectBlip) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
            {
                LSPD_First_Response.Mod.API.Functions.RequestBackup(MainPlayer.Position, LSPD_First_Response.EBackupResponseType.Code2, LSPD_First_Response.EBackupUnitType.LocalUnit);
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Officer Involved Sooting", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (MainPlayer.DistanceTo(cop) <= 300f)
            {

                cop.Tasks.FightAgainst(suspect);
                cop.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);
                cop.Armor = 3500;

                suspect.Tasks.FightAgainst(MainPlayer);
                suspect.Tasks.FightAgainst(cop);

                if (Game.IsKeyDown(Settings.CallAmbulanceKey))
                {
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Call_Ambulance_Audio");
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~b~Dispatch Center~w~", "~b~Dispatch~w~: An ambulance has been called to the scene.");
                }

                if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }
            }

        }

        public override void End()
        {
            if (cop) cop.Dismiss();
            if (copBlip) copBlip.Delete();
            if (LawEnforcementVehicle) LawEnforcementVehicle.Delete();
            if (vehicleBlip) vehicleBlip.Delete();
            if (suspect) suspect.Dismiss();
            if (suspectBlip) suspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Officer Involved Shooting", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect Neutralized!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            Game.LogTrivial("[LOG]: JM Callouts Remastered - Officer Involved Shooting is Code 4!");

            base.End();
        }

    }
}
