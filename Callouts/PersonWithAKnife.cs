using CalloutInterfaceAPI;
using LSPD_First_Response.Engine;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Person With A Knife", CalloutProbability.Medium, "Person With A Knife Reported", "Code 3", "LSPD")]

    public class PersonWithAKnife : Callout
    {
        private static string[] pedList = new string[] { "A_F_M_SouCent_01", "A_F_M_SouCent_02", "A_M_Y_Skater_01", "A_M_M_FatLatin_01", "A_M_M_EastSA_01", "A_M_Y_Latino_01", "G_M_Y_FamDNF_01", "G_M_Y_FamCA_01", "G_M_Y_BallaSout_01", "G_M_Y_BallaOrig_01", "G_M_Y_BallaEast_01", "G_M_Y_StrPunk_02", "S_M_Y_Dealer_01", "A_M_M_RurMeth_01", "A_M_M_Skidrow_01", "A_M_Y_MexThug_01", "G_M_Y_MexGoon_03", "G_M_Y_MexGoon_02", "G_M_Y_MexGoon_01", "G_M_Y_SalvaGoon_01", "G_M_Y_SalvaGoon_02", "G_M_Y_SalvaGoon_03", "G_M_Y_Korean_01", "G_M_Y_Korean_02", "G_M_Y_StrPunk_01" };
        private static Ped suspect;
        private static Vector3 spawnpoint;
        private static Blip suspectBlip;
        private static int scenerio = 0;
        private static LHandle pursuit;
        private static bool hasBegunAttacking = false;
        private static bool isArmed = false;
        private static bool hasPursuitBegun = false;
        private static bool hasSpoke = false;
        private static bool pursuitCreated = false;
        private static string gender;

        public override bool OnBeforeCalloutDisplayed()
        {
            scenerio = new Random().Next(0, 100);
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(1000f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Person With A Knife Reported");
            if (Settings.BlueLineDispatch)
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("A_SUSPECT_ARMED_AND_DANGEROUS", spawnpoint);
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_PersonWithAKnife_Callout_Audio");
            }
            CalloutMessage = "Person With A Knife Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Person With A Knife [BETA] callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Person With A Knife", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 3~w~.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_3_Audio");

            suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], spawnpoint, 0f);
            suspect.BlockPermanentEvents = true;
            suspect.IsPersistent = true;
            suspect.IsValid();
            suspect.Tasks.Wander();

            suspectBlip.Color = Color.Red;
            suspectBlip.EnableRoute(Color.Yellow);
            suspectBlip.Alpha = 0.5f;
            suspectBlip = suspect.AttachBlip();

            if (suspect.IsMale)
                gender = "brother";
            else
                gender = "sister";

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

            if(!hasBegunAttacking && suspect && suspect.DistanceTo(MainPlayer.GetOffsetPosition(Vector3.RelativeFront)) < 10f)
            {
                hasBegunAttacking = true;
                GameFiber.StartNew(() =>
                {
                    switch (scenerio)
                    {
                        case > 50:
                            suspect.KeepTasks = true;
                            suspect.Tasks.FightAgainst(MainPlayer);
                            switch (Rndm.Next(1, 5))
                            {
                                case 1:
                                    Game.DisplaySubtitle("~r~Suspect~w~: Go away! I will kill someone if you don't back up.", 4000);
                                    hasSpoke = true;
                                    break;
                                case 2:
                                    Game.DisplaySubtitle("~r~Suspect~w~: Go away! - I'm not going back to that prison hell hole!", 4000);
                                    hasSpoke = true;
                                    break;
                                case 3:
                                    Game.DisplaySubtitle("~r~Suspect~w~: You can't take me alive, coppers!", 4000);
                                    hasSpoke = true;
                                    break;
                                case 4:
                                    Game.DisplaySubtitle("~r~Suspect~w~: Don't come near me or someone will get hurt!", 5000);
                                    hasSpoke = true;
                                    break;
                                case 5:
                                    Game.DisplaySubtitle("~r~Suspect~w~: Just who I was waiting for. This is for my twin " + gender + ", you donut eaters!", 5000);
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
            if (suspectBlip) suspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Person With A Knife", "~b~You~w~: Dispatch, we are ~g~Code 4~w~! Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Situation under control", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            Game.LogTrivial("JM Callouts Remastered [LOG]: Person With A Knife is Code 4!");

            base.End();
        }
    }
}
