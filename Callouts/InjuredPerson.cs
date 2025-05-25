using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{


    [CalloutInterface("[JM Callouts] Injured Person - BETA", CalloutProbability.Medium, "Reports of an injured civilian", "CODE 3", "LSPD")]

    public class InjuredPerson : Callout
    {

        private static Ped victim;
        private static Ped suspect;
        private static Vector3 spawnpoint;
        private static Vector3 suspectSpawn;
        private static Blip vicBlip;
        private static Blip suspectBlip;
        private static string malefemale;
        private static int counter;
        private static float vicHeading;
        private static float suspectHeading;
        private static Vector3 vehicleSpawn;
        private static Vehicle suspectVehicle;
        private static LHandle pursuitHandle;
        private static bool isPursuitEnabled = false;

        // Scenario support
        private enum ScenarioType
        {
            HitAndRun,
            DomesticDispute,
            RobberyGoneWrong
        }
        private ScenarioType selectedScenario;
        private static Random rng = new Random();

        public override bool OnBeforeCalloutDisplayed()
        {
            // Randomly select a scenario
            selectedScenario = (ScenarioType)rng.Next(Enum.GetValues(typeof(ScenarioType)).Length);

            spawnpoint = new(98.48f, -1331.91f, 29.31f);
            vicHeading = 93.56f;
            suspectSpawn = new(113.21f, -1343.09f, 29.25f);
            suspectHeading = 126.79f;
            vehicleSpawn = new(105.19f, -1345.49f, 29.31f);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Injured_Person_Audio_1", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A civilian injured by a attacker.");
            CalloutMessage = "Injured Person Reported";
            CalloutPosition = spawnpoint;

            switch (selectedScenario)
            {
                case ScenarioType.HitAndRun:
                    spawnpoint = new Vector3(98.48f, -1331.91f, 29.31f);
                    vicHeading = 93.56f;
                    suspectSpawn = new Vector3(113.21f, -1343.09f, 29.25f);
                    suspectHeading = 126.79f;
                    vehicleSpawn = new Vector3(105.19f, -1345.49f, 29.31f);
                    CalloutMessage = "Injured Person: Possible Hit and Run";
                    break;
                case ScenarioType.DomesticDispute:
                    spawnpoint = new Vector3(250.12f, -1450.55f, 29.35f);
                    vicHeading = 180.0f;
                    suspectSpawn = new Vector3(252.00f, -1452.00f, 29.35f);
                    suspectHeading = 0.0f;
                    vehicleSpawn = Vector3.Zero; // No vehicle
                    CalloutMessage = "Injured Person: Domestic Dispute";
                    break;
                case ScenarioType.RobberyGoneWrong:
                    spawnpoint = new Vector3(400.00f, -980.00f, 29.43f);
                    vicHeading = 270.0f;
                    suspectSpawn = new Vector3(402.00f, -982.00f, 29.43f);
                    suspectHeading = 90.0f;
                    vehicleSpawn = Vector3.Zero; // No vehicle
                    CalloutMessage = "Injured Person: Robbery Gone Wrong";
                    break;
            }

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("JM Callouts Remastered [LOG]: Injured Person callout is accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Injured Person", "~b~Dispatch~w~: Victim and Suspect has been spotted. Respond Code 2.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Injured_Person_Audio_2");

            victim = new Ped(spawnpoint, vicHeading);
            victim.IsPersistent = true;
            victim.BlockPermanentEvents = true;

            victim.IsValid();

            vicBlip = new Blip(victim);
            vicBlip.Color = System.Drawing.Color.Blue;
            vicBlip.IsRouteEnabled = true;

            vicBlip = victim.AttachBlip();

            suspect = new Ped(suspectSpawn, suspectHeading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;

            suspect.IsValid();

            NativeFunction.Natives.SET_PED_INJURED_ON_GROUND_BEHAVIOUR(victim, -1);
            NativeFunction.Natives.IS_PED_INJURED(victim, true);

            victim.Tasks.PlayAnimation(new AnimationDictionary("misschinese2_crystalmaze"), "2int_loop_a_taocheng", -1f, AnimationFlags.Loop);

            suspect.KeepTasks = true;
            suspect.Tasks.PlayAnimation(new AnimationDictionary("missarmenian2"), "standing_idle_loop_drunk", -1f, AnimationFlags.Loop);

            suspectBlip = new Blip(suspect);
            suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.DarkRed;

            suspectVehicle = new Vehicle(vehicleSpawn);
            suspectVehicle.IsPersistent = true;

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            // Scenario-specific setup
            switch (selectedScenario)
            {
                case ScenarioType.HitAndRun:
                    suspectVehicle = new Vehicle(vehicleSpawn);
                    suspectVehicle.IsPersistent = true;
                    NativeFunction.Natives.SET_PED_INJURED_ON_GROUND_BEHAVIOUR(victim, -1);
                    victim.Tasks.PlayAnimation(new AnimationDictionary("misschinese2_crystalmaze"), "2int_loop_a_taocheng", -1f, AnimationFlags.Loop);
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("missarmenian2"), "standing_idle_loop_drunk", -1f, AnimationFlags.Loop);
                    break;
                case ScenarioType.DomesticDispute:
                    NativeFunction.Natives.SET_PED_INJURED_ON_GROUND_BEHAVIOUR(victim, -1);
                    victim.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_bum_standing@drunk@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_hang_out_street@male_b@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                    break;
                case ScenarioType.RobberyGoneWrong:
                    NativeFunction.Natives.SET_PED_INJURED_ON_GROUND_BEHAVIOUR(victim, -1);
                    victim.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_bum_standing@drunk@idle_a"), "idle_a", -1f, AnimationFlags.Loop);
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("random@arrests"), "idle_2_hands_up", -1f, AnimationFlags.Loop);
                    break;
            }

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (victim) victim.Delete();
            if (vicBlip) vicBlip.Delete();
            if (suspect) suspect.Delete();
            if (suspectBlip) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();


            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;
                    try
                    {
                        switch (selectedScenario)
                        {
                            case ScenarioType.HitAndRun:
                                if (counter == 1)
                                    Game.DisplaySubtitle("~b~You~w~: " + malefemale + ", tell me what happened.");
                                else if (counter == 2)
                                    Game.DisplaySubtitle("~y~Suspect~w~: I was driving and someone ran in front of my car!");
                                else if (counter == 3)
                                    Game.DisplaySubtitle("~b~You~w~: Did you stop to help?");
                                else if (counter == 4)
                                    Game.DisplaySubtitle("~y~Suspect~w~: I panicked and stopped here.");
                                else if (counter == 5)
                                    suspect.WarpIntoVehicle(suspectVehicle, -1);
                                    suspect.RandomizeVariation();
                                    pursuitHandle = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
                                    LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuitHandle, true);
                                    LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuitHandle, suspect);
                                    isPursuitEnabled = true;
                                break;
                            case ScenarioType.DomesticDispute:
                                if (counter == 1)
                                    Game.DisplaySubtitle("~b~You~w~: " + malefemale + ", what happened here?");
                                else if (counter == 2)
                                    Game.DisplaySubtitle("~y~Suspect~w~: We had an argument, things got out of hand.");
                                else if (counter == 3)
                                    Game.DisplaySubtitle("~b~You~w~: Did you hurt anyone?");
                                else if (counter == 4)
                                    Game.DisplaySubtitle("~y~Suspect~w~: I didn't mean to, it was an accident.");
                                else if (counter == 5)
                                    Game.DisplaySubtitle("Conversation Ended. Deal the situation as you see fit");
                                break;
                            case ScenarioType.RobberyGoneWrong:
                                if (counter == 1)
                                    Game.DisplaySubtitle("~b~You~w~: " + malefemale + ", what's going on?");
                                else if (counter == 2)
                                    Game.DisplaySubtitle("~y~Suspect~w~: I tried to rob them, but it went wrong.");
                                else if (counter == 3)
                                    Game.DisplaySubtitle("~b~You~w~: Are you armed?");
                                else if (counter == 4)
                                    Game.DisplaySubtitle("~y~Suspect~w~: No, I dropped my weapon.");
                                else if (counter == 5)
                                    Game.DisplaySubtitle("Conversation Ended");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JM Callouts Remastered [LOG]: Exception in Injured Person callout: " + ex.Message);
                        Game.LogTrivial("JM Callouts Remastered [LOG]: Exception in Injured Person callout: " + ex.StackTrace);
                    }
                }
            }
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (victim) victim.Dismiss();
            if (suspectVehicle) suspectVehicle.Delete();
            if (suspectBlip) suspectBlip.Delete();
            if (vicBlip) vicBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Injured Person", "~b~you~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Injured Person callout is code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            Game.LogTrivial("JM Callouts Remastered [LOG]: Injured Person callout is code 4!");

            base.End();
        }
    }
}
