using CalloutInterfaceAPI;


namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Stolen Construction Equipment", CalloutProbability.Medium, "Reports of stolen construction equipment.", "Code 3", "LSPD")]


    public class StolenConstructionEquipment : Callout
    {
        private static readonly string[] constructionVehicles = new string[] { "BULLDOZER", "CUTTER", "DUMP", "MIXER", "MIXER2", "HANDLER", "RUBBLE", "TIPTRUCK", "TIPTRUCK2", "BISON3", "SCRAP" };
        private static Vehicle constructionVehicle;
        private static Ped suspect;
        private static Vector3 spawnpoint;
        private static Blip blip;
        private static LHandle pursuit;
        private static bool pursuitCreated = false;
        private enum ScenarioType
        {
            FleeInVehicle,
            Surrender,
            ArmedFight,
            MultipleSuspects
        }
        private ScenarioType scenario;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(100f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Stolen_Construction_Equipment_Callout_Audio_1");
            CalloutInterfaceAPI.Functions.SendMessage(this, "Mulitple reports of a stolen construction equipment");
            CalloutMessage = "Construction Equipment Stolen Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Stolen Construction Equipment callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stolen Construction Equipment", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 3~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.KeysConfig.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_3_Audio");

            constructionVehicle = new Vehicle(constructionVehicles[new Random().Next((int)constructionVehicles.Length)], spawnpoint)
            {
                IsPersistent = true
            };
            constructionVehicle.IsValid();

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Dispatch", "Loading ~g~Information~w~ of the ~o~LSPD Database~w~...");
            LSPD_First_Response.Mod.API.Functions.DisplayVehicleRecord(constructionVehicle, true);

            scenario = (ScenarioType)new Random().Next(Enum.GetValues(typeof(ScenarioType)).Length);

            suspect = new Ped(spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.WarpIntoVehicle(constructionVehicle, -1);
            suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 500, true);
            suspect.IsValid();

            blip = suspect.AttachBlip();

            pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect);
            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
            pursuitCreated = true;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (blip) blip.Delete();
            if (constructionVehicle) constructionVehicle.Delete();
            if (suspect) suspect.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            switch (scenario)
            {
                case ScenarioType.FleeInVehicle:
                    // Default: suspect flees in vehicle (already set up)
                    break;
                case ScenarioType.Surrender:
                    suspect.Tasks.LeaveVehicle(constructionVehicle, LeaveVehicleFlags.BailOut);
                    suspect.Tasks.PutHandsUp(-1, MainPlayer);
                    break;
                case ScenarioType.ArmedFight:
                    suspect.Inventory.GiveNewWeapon("WEAPON_ASSAULTRIFLE", 100, true);
                    suspect.Tasks.FightAgainst(MainPlayer);
                    break;
                case ScenarioType.MultipleSuspects:
                    // Add a second suspect
                    Ped suspect2 = new Ped(spawnpoint.Around(3f))
                    {
                        IsPersistent = true,
                        BlockPermanentEvents = true
                    };
                    suspect2.WarpIntoVehicle(constructionVehicle, -2);
                    suspect2.Inventory.GiveNewWeapon("WEAPON_PISTOL", 100, true);
                    suspect2.IsValid();
                    LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect2);
                    break;
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.KeysConfig.EndCall))
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }


            base.Process();
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (constructionVehicle) constructionVehicle.Dismiss();
            if (blip) blip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Stolen Construction Equipment", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            base.End();

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "All units return to patrol!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            Game.LogTrivial("[JM Callouts Remastered Log]: Stolen Police Vehicle is Code 4!");
        }
    }
}
