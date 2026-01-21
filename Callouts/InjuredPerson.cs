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
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Injured_Person", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A civilian injured by a attacker.");
            CalloutMessage = "Injured Person Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered [LOG]: Injured Person callout is accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Injured Person", "~b~Dispatch~w~: Victim and Suspect has been spotted. Respond Code 2.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Injured_Person_Audio_2");

            victim = new Ped(spawnpoint, vicHeading);
            victim.IsPersistent = true;
            victim.BlockPermanentEvents = true;

            vicBlip = new Blip(victim);
            vicBlip.Color = System.Drawing.Color.Red;
            vicBlip.IsRouteEnabled = true;

            vicBlip = victim.AttachBlip();

            suspect = new Ped(suspectSpawn, suspectHeading);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;

            suspectBlip = suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.Red;

            // Prepare a pursuit handle so we can add the suspect to a pursuit later
            try
            {
                pursuitHandle = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
            }
            catch { }

            NativeFunction.Natives.SET_PED_INJURED_ON_GROUND_BEHAVIOUR(victim, -1);
            NativeFunction.Natives.IS_PED_INJURED(victim, true);

            PolicingRedefined.API.PedAPI.IsPedDrunk(suspect);
            PolicingRedefined.API.PedAPI.SetPedDrunk(suspect, EDrunkLevel.ModeratelyDrunk, true);

            JMCommonLib.PlayPedAnimation(victim, "misschinese2_crystalmaze", "2int_loop_a_taocheng", -1f, AnimationFlags.Loop);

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
            if (victim != null && victim.Exists()) victim.Delete();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode3Backup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Injured", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Add))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestEMSCode3Backup();
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Ambulance_Audio_01");
            }

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;
                    try
                    {
                       if(counter == 1)
                       {
                            JMCommonLib.TurnPedToPlayer(suspect);
                            Game.DisplaySubtitle("~b~Player~w~: Excuse me, citizen. Can you talk to me for a moment?");
                       }
                       if(counter == 2)
                       {
                            Game.DisplaySubtitle("~y~Suspect~w~: Of.... *hiccups* course, Offiker.");
                       }
                       if(counter == 3)
                       {
                            Game.DisplaySubtitle("~b~Player~w~: We received a call about an injured person in this area. Are you the one they're talking about?");
                       }
                       if(counter == 4)
                       {
                            Game.DisplaySubtitle("~y~Suspect~w~: No....Officker, I'm....*burps* fine...I.....*laughs* sorry.");
                       }
                       if(counter == 5)
                       {
                            Game.DisplaySubtitle("~b~Player~w~: Are you under the influence of any illegal substances or alcohol?");
                       }
                       if (counter == 6)
                       {
                            Game.DisplaySubtitle("~y~Suspect~w~: No, no, I'm not under the influence of anything. I just had a few drinks.");
                       }
                       if(counter == 7)
                       {
                            Game.DisplaySubtitle("~b~Player~w~: Alright, well, we just wanted to check it out. Can I see your ID?");
                       }
                       if(counter == 8)
                       {
                            Game.DisplaySubtitle("~y~Suspect~w~: ok, fine.... officker. I have no warrants and never been arrested");
                       }
                       if(counter == 9)
                       {
                            Game.DisplaySubtitle("~b~Player~w~: Just stand by for me, please.");
                       }
                       if(counter == 10)
                       {
                            Game.DisplaySubtitle("~y~Suspect~w~: Whatever......officker....*hiccups*.");
                       }
                       if(counter == 11)
                       {
                            suspect.Tasks.ReactAndFlee(suspect);
                            LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuitHandle, suspect);
                            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuitHandle, true);
                            PolicingRedefined.API.BackupAPI.RequestBackup(PolicingRedefined.API.EBackupUnit.LocalPatrol, PolicingRedefined.Backup.Entities.EBackupResponseCode.Code3, true, true, true);
                            isPursuitEnabled = true;
                       }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JM Callouts Remastered [LOG]: Exception in Injured Person callout: " + ex.Message);
                        Game.LogTrivial("JM Callouts Remastered [LOG]: Exception in Injured Person callout: " + ex.StackTrace);
                        LoggingManager.Log("JM Callouts Remastered [LOG]: Exception in Injured Person Callout: " + ex.Message);
                        LoggingManager.Log("JM Callouts Remastered [LOG]: Exception in Injured Person Callout: " + ex.StackTrace);
                    }
                }

                if (MainPlayer.IsDead)
                {
                    if (Settings.MissionMessages)
                    {
                        BigMessageThread bigMessage = new BigMessageThread();
                        bigMessage.MessageInstance.ShowColoredShard("Mission Failed", "You'll get 'em next time", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    }
                    else
                    {
                        Settings.MissionMessages = false;
                    }

                    End();
                }
            }
        }

        public override void End()
        {
            if (suspect != null && suspect.Exists()) suspect.Dismiss();
            if (victim != null && victim.Exists()) victim.Dismiss();
            if (suspectVehicle != null && suspectVehicle.Exists()) suspectVehicle.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Injured Person", "~b~you~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");


            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("Code 4", "No further assistance needed.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered [LOG]: Injured Person callout is code 4!");
            }

            base.End();
        }
    }
}
