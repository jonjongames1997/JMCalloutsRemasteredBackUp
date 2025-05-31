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
        private int negotiationStep = 0;
        private bool negotiationActive = false;
        private bool negotiationResolved = false;

        private enum SuspectScenario 
        { 
            Attack, 
            Flee, 
            Surrender,
            Negotiate
        }
        private static SuspectScenario currentScenario;


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(500f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Person_Carrying_An_Explosive_Weapon_Audio_1", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Explosive Weapon Reported");
            CalloutMessage = "Person With An Explosive Weapon Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("JM Callouts Remastered [LOG]: Person Carrying An Explosive Weapon has been accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Person Carrying An Explosive Weapon", "~b~Dispatch~w~: Suspect has been spotted! Respond ~r~Code 3~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_3_Audio", spawnpoint);

            var rand = new Random();
            currentScenario = (SuspectScenario)rand.Next(0, 4);
            Game.LogTrivial($"[DEBUG] Scenario: {currentScenario}");

            suspect = new Ped(spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.IsValid();

            suspect.Inventory.GiveNewWeapon(wepList[new Random().Next((int)wepList.Length)], 500, true);

            suspect.AttachBlip();
            suspectBlip.Color = Color.Red;
            suspectBlip.IsRouteEnabled = true;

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
            if (suspectBlip) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (currentScenario == SuspectScenario.Negotiate && !negotiationResolved)
                {
                    if (!negotiationActive)
                    {
                        Game.DisplaySubtitle("~b~You~w~: Let's talk this out. You don't have to do this.");
                        negotiationActive = true;
                        negotiationStep = 1;
                    }
                    else if (Game.IsKeyDown(Settings.Dialog))
                    {
                        negotiationStep++;
                        switch (negotiationStep)
                        {
                            case 2:
                                Game.DisplaySubtitle("~r~Suspect~w~: Stay back! I don't want to hurt anyone, but I will!");
                                break;
                            case 3:
                                Game.DisplaySubtitle("~b~You~w~: I understand you're upset. Let me help you. Put the weapon down and we can talk.");
                                break;
                            case 4:
                                Game.DisplaySubtitle("~r~Suspect~w~: ...You promise I won't get hurt?");
                                break;
                            case 5:
                                // Random chance of success/failure
                                var rand = new Random();
                                if (rand.NextDouble() < 0.6) // 60% chance to surrender
                                {
                                    Game.DisplaySubtitle("~r~Suspect~w~: Okay... I'm putting it down.");
                                    suspect.Tasks.PutHandsUp(-1, MainPlayer);
                                    negotiationResolved = true;
                                }
                                else
                                {
                                    Game.DisplaySubtitle("~r~Suspect~w~: No! I can't trust you!");
                                    suspect.Tasks.FightAgainst(MainPlayer);
                                    suspect.Inventory.GiveNewWeapon(wepList[new Random().Next(wepList.Length)], 500, true);
                                    suspect.Armor = 1500;
                                    negotiationResolved = true;
                                }
                                break;
                        }
                    }
                }
                else if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;

                    if (counter == 1)
                    {
                        Game.DisplaySubtitle("~b~You~w~: Police! Drop that weapon right now!");
                    }
                    if (counter == 2)
                    {
                        Game.DisplaySubtitle("~r~Suspect~w~: No. Back off! I will use this!");
                    }
                    if (counter == 3)
                    {
                        Game.DisplaySubtitle("~b~You~w~: If you aim that weapon at us, we will shoot you graveyard dead.");
                    }
                    if (counter == 4)
                    {
                        Game.DisplaySubtitle("~r~Suspect~w~: BET!");
                    }
                    if (counter == 5)
                    {
                        Game.DisplaySubtitle("~b~You~w~: " + malefemale + ", Don't do it!");
                    }
                    if (counter == 6)
                    {
                        Game.DisplaySubtitle("~r~Suspect~w~: I said, 'BET!'. What part of that don't you understand? You speak English?");
                    }
                    if (counter == 7)
                    {
                        switch (currentScenario)
                        {
                            case SuspectScenario.Attack:
                                suspect.Tasks.FightAgainst(MainPlayer);
                                suspect.Inventory.GiveNewWeapon(wepList[new Random().Next(wepList.Length)], 500, true);
                                suspect.Armor = 1500;
                                break;
                            case SuspectScenario.Flee:
                                suspect.Tasks.ReactAndFlee(MainPlayer);
                                break;
                            case SuspectScenario.Surrender:
                                suspect.Tasks.PutHandsUp(-1, MainPlayer);
                                break;
                        }
                    }
                }
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (suspectBlip) suspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Person Carrying An Explosive Weapon", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            Game.LogTrivial("JM Callouts Remastered [LOG]: Person Carrying An Explosive Weapon callout is Code 4!");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect Neutralized!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            base.End();
        }
    }
}
