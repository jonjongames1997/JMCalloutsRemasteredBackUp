using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{



    [CalloutInterface("[JM Callouts] Person With A Knife 2", CalloutProbability.Medium, "Reports of a person with a knife", "Code 3", "LSPD")]

    public class PersonWithAKnife2 : Callout
    {
        private static string[] pedList = new string[] { "A_F_M_SouCent_01", "A_F_M_SouCent_02", "A_M_Y_Skater_01", "A_M_M_FatLatin_01", "A_M_M_EastSA_01", "A_M_Y_Latino_01", "G_M_Y_FamDNF_01", "G_M_Y_FamCA_01", "G_M_Y_BallaSout_01", "G_M_Y_BallaOrig_01", "G_M_Y_BallaEast_01", "G_M_Y_StrPunk_02", "S_M_Y_Dealer_01", "A_M_M_RurMeth_01", "A_M_M_Skidrow_01", "A_M_Y_MexThug_01", "G_M_Y_MexGoon_03", "G_M_Y_MexGoon_02", "G_M_Y_MexGoon_01", "G_M_Y_SalvaGoon_01", "G_M_Y_SalvaGoon_02", "G_M_Y_SalvaGoon_03", "G_M_Y_Korean_01", "G_M_Y_Korean_02", "G_M_Y_StrPunk_01" };
        private static Ped suspect;
        private static Vector3 spawnpoint;
        private static Vector3 searchArea;
        private static Blip suspectBlip;
        private static int scenerio = 0;
        private static LHandle pursuit;
        private static bool hasBegunAttacking = false;
        private static bool isArmed = false;
        private static bool hasPursuitBegun = false;
        private static bool hasSpoke = false;
        private static bool pursuitCreated = false;

        public override bool OnBeforeCalloutDisplayed()
        {
            scenerio = new Random().Next(0, 100);
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(100f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Multiple reports from civilians that a person is threatening them with a knife. ");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_PersonWithAKnife_Callout_Audio");
            CalloutMessage = "Caller also mentioned that they threatened to stab a Law Enforcement when they arrive.";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Settings.CallsAccepted++;
            Settings.Stats.SelectSingleNode("Stats/CallsAccepted").InnerText = Settings.CallsAccepted.ToString();
            Settings.Stats.Save(Settings.statsXMLPath);

            Game.LogTrivial("[JM Callouts Remastered Log]: Person With A Knife [BETA] callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Person With A Knife", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 3~w~.");

            bool helpMessages = Settings.HelpMessages;
            if (helpMessages)
            {
                Game.DisplayHelp("Press ~y~" + Settings.EndCall + "~w~ to end the callout at anytime.");
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_3_Audio");

            suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], spawnpoint, 0f);
            suspect.BlockPermanentEvents = true;
            suspect.IsPersistent = true;
            suspect.IsValid();
            suspect.Tasks.Wander();

            searchArea = spawnpoint.Around2D(1f, 2f);
            suspectBlip = new Blip(searchArea, 80f);
            suspectBlip.Color = Color.Red;
            suspectBlip.EnableRoute(Color.Yellow);
            suspectBlip.Alpha = 0.5f;
            suspectBlip = suspect.AttachBlip();

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspectBlip) suspectBlip.Delete();
            if (suspect) suspect.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {

            if (suspect.Inventory.Weapons.Contains(WeaponHash.Knife) && suspect.DistanceTo(MainPlayer.GetOffsetPosition(Vector3.RelativeFront)) < 10f)
            {
                suspect.Inventory.GiveNewWeapon("WEAPON_KNIFE", 500, true);
                isArmed = true;
            }
            else if (!isArmed && suspect.Inventory.Weapons.Contains(WeaponHash.Knife) && suspect.DistanceTo(MainPlayer.GetOffsetPosition(Vector3.RelativeFront)) < 10f)
            {
                suspect.Inventory.EquippedWeapon = WeaponHash.Knife;
                isArmed = true;
            }

            if (!hasBegunAttacking && suspect && suspect.DistanceTo(MainPlayer.GetOffsetPosition(Vector3.RelativeFront)) < 10f)
            {
                hasBegunAttacking = true;
                GameFiber.StartNew(() =>
                {
                    switch (scenerio)
                    {
                        case > 50:
                            suspect.KeepTasks = true;
                            suspect.Tasks.FightAgainst(MainPlayer);
                            switch (Rndm.Next(1, 4))
                            {
                                case 1:
                                    Game.DisplaySubtitle("~r~Suspect: ~w~Go away! I will kill someone if you don't back up.", 4000);
                                    hasSpoke = true;
                                    break;
                                case 2:
                                    Game.DisplaySubtitle("~r~Suspect: ~w~Go away! - I'm not going back to that prison hell hole!", 4000);
                                    hasSpoke = true;
                                    break;
                                case 3:
                                    Game.DisplaySubtitle("~r~Suspect: ~w~You can't take me alive, coppers!", 4000);
                                    hasSpoke = true;
                                    break;
                                case 4:
                                    Game.DisplaySubtitle("~r~Suspect~w~: Don't come near me or someone will get hurt!");
                                    hasSpoke = true;
                                    break;
                            }
                            GameFiber.Wait(2000);
                            break;
                        default:
                            if (!hasPursuitBegun)
                            {
                                pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
                                LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, suspect);
                                LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
                                hasPursuitBegun = true;
                            }

                            break;
                    }
                });

                if (MainPlayer.IsDead)
                {
                    End();
                }

                if (Game.IsKeyDown(Settings.EndCall))
                {
                    End();
                }
            }

            base.Process();
        }

        public override void End()
        {
            bool flag = LSPD_First_Response.Mod.API.Functions.IsPedArrested(suspect);
            if (flag)
            {
                Settings.Arrests++;
                Settings.Stats.SelectSingleNode("Stats/Arrest").InnerText = Settings.Arrests.ToString();
                Settings.Stats.Save(Settings.statsXMLPath);
            }
            StatsManager.StatsDisplayUI();

            if (suspect) suspect.Dismiss();
            if (suspectBlip) suspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Person With A Knife", "~b~You~w~: Dispatch, we are ~g~Code 4~w~! Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            Game.LogTrivial("JM Callouts Remastered [LOG]: Person With A Knife [BETA] is Code 4!");

            base.End();
        }
    }
}
