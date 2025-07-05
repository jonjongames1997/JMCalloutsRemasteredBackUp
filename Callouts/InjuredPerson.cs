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


        public override bool OnBeforeCalloutDisplayed()
        {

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

            counter = 0;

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
                       if(counter == 1)
                       {
                            NativeFunction.Natives.TASK_LOOK_AT_ENTITY(suspect, MainPlayer, -1);
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: Excuse me, citizen. Can you talk to me for a moment?"));
                       }
                       if(counter == 2)
                       {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("missarmenian2"), "standing_idle_loop_drunk", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: Of.... *hiccups* course, Offiker."));
                       }
                       if(counter == 3)
                       {
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: We received a call about an injured person in this area. Are you the one they're talking about?"));
                       }
                       if(counter == 4)
                       {
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: No....Officker, I'm....*burps* fine...I.....*laughs* sorry."));
                       }
                       if(counter == 5)
                       {
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: Are you under the influence of any illegal substances or alcohol?"));
                       }
                       if (counter == 6)
                       {
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: No, no, I'm not under the influence of anything. I just had a few drinks."));
                       }
                       if(counter == 7)
                       {
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: Alright, well, we just wanted to check it out. Can I see your ID?"));
                       }
                       if(counter == 8)
                       {
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: ok, fine.... officker. I have no warrants and never been arrested"));
                       }
                       if(counter == 9)
                       {
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: Just stand by for me, please."));
                       }
                       if(counter == 10)
                       {
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: Whatever......officker....*hiccups*."));
                       }
                       if(counter == 11)
                       {
                            Game.DisplaySubtitle("Convo ended");
                            suspect.Tasks.ReactAndFlee(suspect);
                            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuitHandle, suspect);
                            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuitHandle, true);
                            UltimateBackup.API.Functions.callPursuitBackup();
                            isPursuitEnabled = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JM Callouts Remastered [LOG]: Exception in Injured Person callout: " + ex.Message);
                        Game.LogTrivial("JM Callouts Remastered [LOG]: Exception in Injured Person callout: " + ex.StackTrace);
                    }
                }

                if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
                {
                    bool missionMessages = Settings.MissionMessages;
                    if (missionMessages == true)
                    {
                        BigMessageThread bigMessage = new BigMessageThread();
                        bigMessage.MessageInstance.ShowColoredShard(Localization.Translate("Mission Failed"), Localization.Translate("You'll get 'em next time"), RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    }
                    else
                    {
                        missionMessages = false;
                        return;
                    }

                    End();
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

            bool missionMessages = Settings.MissionMessages;

            if (missionMessages == true)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard(Localization.Translate("Code 4"), Localization.Translate("No further assistance needed."), RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                missionMessages = false;
                return;
            }

            Game.LogTrivial("JM Callouts Remastered [LOG]: Injured Person callout is code 4!");

            base.End();
        }
    }
}
