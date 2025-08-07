using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{
    public class PossibleProstitution : Callout
    {
        public static string[] pedList = new string[] { "S_F_Y_HOOKER_01", "S_F_Y_HOOKER_02", "S_F_Y_HOOKER_03", "IG_AMANDATOWNLEY", "G_F_Y_BALLAS_01", "S_F_Y_BARTENDER_01", "A_F_M_BEACH_01", "IG_MARYANN", "IG_MOLLY", "A_F_Y_RURMETH_01", "A_F_Y_EASTSA_03", "MP_F_MISTY_01", "s_f_y_baywatch_01", "a_f_y_beach_01", "a_f_m_bevhills_01", "a_f_y_bevhills_01", "a_f_y_bevhills_02", "a_f_y_bevhills_03", "a_f_y_bevhills_04", "a_f_y_genhot_01" };
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static string malefemale;

        public override bool OnBeforeCalloutDisplayed()
        {
            Spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(200f));
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_PIMPING_AND_SOLICITATION_01", Spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A prostitute on the streets");
            CalloutMessage = "Possible Prostitute reported";
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            Game.LogTrivial("[JM Callouts Remastered Log]: Possible Prostitution callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Possible Prostitution", "~b~Dispatch:~w~ Suspect has been spotted. Respond ~r~Code 2.");

            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", Spawnpoint);

            Suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], Spawnpoint, 0f);
            Suspect.IsPersistent = true;
            Suspect.BlockPermanentEvents = true;
            Suspect.IsValid();

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.Yellow;
            SuspectBlip.IsRouteEnabled = true;

            Suspect.Tasks.PlayAnimation(new AnimationDictionary("switch@michael@prostitute"), "base_hooker", -1f, AnimationFlags.Loop);

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (Suspect) Suspect.Delete();
            if (SuspectBlip) SuspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();
            try
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;

                    if (counter == 1)
                    {
                        NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Suspect, MainPlayer, -1f);
                        Game.DisplaySubtitle("~b~Player~w~: Excuse me, miss. Can I speak to you for a moment?");
                    }

                    if (counter == 2)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: Of course, Officer. What's going on?");
                    }

                    if (counter == 3)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~Player~w~: We received a call about possible prostitution activity in this area. Are you involved in that?");
                    }

                    if (counter == 4)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: No, Officer. I'm just waiting for a friend.");
                    }

                    if (counter == 5)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~Player~w~: Alright, well, we just wanted to check it out. Can I see your ID?");
                    }

                    if (counter == 6)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: Sure, here it is. Is that all?");
                    }

                    if (counter == 7)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~Player~w~: Yes, thank you. Just stand by for me, please.");
                    }
                    if (counter == 8)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~y~Suspect~w~: No problem, Officer. I'll be right here.");
                    }
                    if (counter == 9)
                    {
                        Suspect.Tasks.FightAgainst(MainPlayer);
                        Suspect.Inventory.GiveNewWeapon("WEAPON_KNIFE", 500, true);
                        Suspect.Armor = 1500;
                        MainPlayer.Armor = 1500;
                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Exception in PossibleProstitution callout: " + ex.Message);
                LoggingManager.Log("[JM Callouts Remastered Log]: Exception in PossibleProstitution callout: " + ex.Message);
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                bool missionMessages = Settings.MissionMessages;
                if (missionMessages == true)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Mission Failed", "You'll get 'em next time", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    missionMessages = false;
                    return;
                }
                
                End();
            }
        }

        public override void End()
        {
            base.End();

            if (Suspect) Suspect.Dismiss();
            if (SuspectBlip) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Possible Prostitution", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            bool missionMessages = Settings.MissionMessages;
            if (missionMessages == true)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("Code 4", "No further assistance needed.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                missionMessages = false;
                return;
            }

            Game.LogTrivial("JM Callouts Remastered - Possible Prostitution is Code 4!");
        }

    }
}
