using CalloutInterfaceAPI;


namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Lost Individual", CalloutProbability.Medium, "A citizen's report of a lost person", "Code 2", "LSPD")]

    public class LostIndividual : Callout
    {

        // General Variables //
        private static Ped victim;
        private static Ped suspect;
        private static Blip vicBlip;
        private static Blip susBlip;
        private static Vector3 spawnPoint;
        private static Vector3 suspectSpawnpoint;
        private static float suspectHeading;
        private static float heading;
        private static int counter;
        private static string malefemale;
        private static string[] weplist = new string[] { "WEAPON_PISTOL", "WEAPON_COMBATPISTOL", "WEAPON_SNSPISTOL", "WEAPON_APPISTOL", "WEAPON_STUNGUN" };
        private static int dialogueVariant;
        private static bool hasErrorOccurred = false;

        // Dialogue variations
        private static readonly string[][] dialogueOptions = new string[][]
        {
            // Variant 1 - Original (knocked out)
            new string[]
            {
                "~b~Player~w~: Excuse me, citizen. Can you tell me what happened?",
                "~y~Victim~w~: Well, I was doing my grocery shopping for my family, somehow I managed to hit my head on a pole. I was knocked out for a few minutes. I don't remember the rest",
                "~b~Player~w~: Okay. Do you need any medical attention?",
                "~y~Victim~w~: No, I'll be fine. I'll just take some Tylenol and get some rest. I'll be okay."
            },
            // Variant 2 - Disoriented
            new string[]
            {
                "~b~Player~w~: Ma'am, are you alright? Someone reported you as lost.",
                "~y~Victim~w~: Lost? I... I'm not sure where I am. I was supposed to meet someone, but I can't remember who or why I'm here.",
                "~b~Player~w~: Have you taken any medication or substances today?",
                "~y~Victim~w~: No, nothing like that. I just feel really confused. Maybe I should go home and rest."
            },
            // Variant 3 - Argument/stress
            new string[]
            {
                "~b~Player~w~: Excuse me, I received a report about someone needing assistance. Is that you?",
                "~y~Victim~w~: I... yes. I had a huge fight with my husband. I just started walking and didn't realize how far I'd gone. I don't even know where I am anymore.",
                "~b~Player~w~: Are you injured or in danger?",
                "~y~Victim~w~: No, no. I'm just stressed and need to clear my head. I'll be okay, I just need a moment."
            },
            // Variant 4 - Medical episode
            new string[]
            {
                "~b~Player~w~: Ma'am, can you tell me your name and what happened?",
                "~y~Victim~w~: I'm Amanda... I think I had a dizzy spell. Everything went blurry and I couldn't remember where I parked my car or where I was going.",
                "~b~Player~w~: Do you have any medical conditions? Should I call an ambulance?",
                "~y~Victim~w~: No, I have low blood sugar sometimes. This has happened before. I just need to sit down for a bit and I'll be fine."
            }
        };


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnPoint = new(-663.64f, -227.5f, 37.39f);
            heading = 70.58f;
            suspectSpawnpoint = new(-623.54f, -230.25f, 38.06f); // Second Suspect will spawn at this location 
            suspectHeading = 131.09f;
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Lost_Individual_Audio_1", spawnPoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Michael DeSanta reported his wife missing. Locate and help her get home safely, Officer.");
            CalloutMessage = "Lost Individual Reported";
            CalloutPosition = spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Lost Individual callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Lost Individual", "~b~Dispatch: ~w~Victim has been spotted. Respond ~r~Code 2.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Lost_Individual_Audio_2");

            // Reset error flag
            hasErrorOccurred = false;

            // Randomize dialogue variant
            dialogueVariant = new Random().Next(dialogueOptions.Length);

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial($"[JM Callouts Remastered Log]: Selected dialogue variant {dialogueVariant + 1}");
            }

            // Amanda is a decoy in this situation //
            victim = new Ped("IG_AMANDATOWNLEY", spawnPoint, heading);
            if (!victim.Exists())
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Failed to spawn victim ped");
                return false;
            }
            victim.IsPersistent = true;
            victim.BlockPermanentEvents = true;

            victim.Tasks.PlayAnimation(new AnimationDictionary("anim_heist@arcade@fortune@male@"), "reaction_confused", -1f, AnimationFlags.Loop);

            // Michael Spawns and equips a gun //
            suspect = new Ped("PLAYER_ZERO", suspectSpawnpoint, suspectHeading);
            if (!suspect.Exists())
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Failed to spawn suspect ped");
                if (suspect.Exists()) suspect.Delete();
                return false;
            }

            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.Tasks.StandStill(3000);

            vicBlip = victim.AttachBlip();
            if (vicBlip.Exists())
            {
                vicBlip.Color = System.Drawing.Color.Yellow;
                vicBlip.IsRouteEnabled = true;
            }

            susBlip = suspect.AttachBlip();
            if (susBlip.Exists())
            {
                susBlip.Color = System.Drawing.Color.DarkRed;
            }

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (victim != null && victim.Exists()) victim.Delete();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            // If an error has occurred, stop processing to prevent log spam
            if (hasErrorOccurred)
            {
                return;
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupAPI.RequestBackup(EBackupUnit.LocalFemalePatrol, PolicingRedefined.Backup.Entities.EBackupResponseCode.Code2, true, true, true);
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Lost Individual", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
            }

            try
            {
                // Check if victim is valid before accessing it
                if (!victim.Exists() || !suspect.Exists())
                {
                    if (!hasErrorOccurred)
                    {
                        Game.LogTrivial("[JM Callouts Remastered Log]: Ped became invalid, ending callout");
                        hasErrorOccurred = true;
                    }
                    End();
                    return;
                }

                // Check if victim is valid before calculating distance
                if (victim.Exists() && MainPlayer.Exists() && MainPlayer.DistanceTo(victim) <= 10f)
                {

                    if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                    {
                        counter++;

                        if (counter == 1 && victim.Exists())
                        {
                            JMCommonLib.TurnPedToPlayer(victim);
                            victim.Tasks.PlayAnimation(new AnimationDictionary("special_ped@mani@trevor_1@trevor_1d"), "convo_trevor_whahellholaamigo_3", -1f, AnimationFlags.Loop);
                            // Only show subtitle if NPCAI is not installed
                            if (!Main.NPCAI)
                            {
                                Game.DisplaySubtitle(dialogueOptions[dialogueVariant][0]);
                            }
                        }
                        if (counter == 2 && victim.Exists())
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            // Only show subtitle if NPCAI is not installed
                            if (!Main.NPCAI)
                            {
                                Game.DisplaySubtitle(dialogueOptions[dialogueVariant][1]);
                            }
                        }
                        if (counter == 3 && victim.Exists())
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("special_ped@mani@trevor_1@trevor_1d"), "convo_trevor_whahellholaamigo_3", -1f, AnimationFlags.Loop);
                            // Only show subtitle if NPCAI is not installed
                            if (!Main.NPCAI)
                            {
                                Game.DisplaySubtitle(dialogueOptions[dialogueVariant][2]);
                            }
                        }
                        if (counter == 4 && victim.Exists())
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_a", -1f, AnimationFlags.Loop);
                            // Only show subtitle if NPCAI is not installed
                            if (!Main.NPCAI)
                            {
                                Game.DisplaySubtitle(dialogueOptions[dialogueVariant][3]);
                            }
                        }
                        if (counter == 5 && victim.Exists())
                        {
                            victim.Tasks.PlayAnimation(new AnimationDictionary("special_ped@mani@trevor_1@trevor_1d"), "convo_trevor_whahellholaamigo_3", -1f, AnimationFlags.Loop);
                            // Only show subtitle if NPCAI is not installed
                            if (!Main.NPCAI)
                            {
                                Game.DisplaySubtitle("Conversation Ended!");
                            }
                        }
                        if (counter == 6 && victim.Exists() && suspect.Exists())
                        {
                            suspect.Inventory.GiveNewWeapon(weplist[new Random().Next((int)weplist.Length)], 500, true);
                            suspect.Tasks.FightAgainst(MainPlayer);
                            victim.Tasks.FightAgainst(MainPlayer);
                            victim.Armor = 3500;
                            MainPlayer.Armor = 3500;
                            victim.Inventory.GiveNewWeapon(weplist[new Random().Next((int)weplist.Length)], 500, true);
                            PolicingRedefined.API.BackupAPI.RequestPanicBackup();
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                // Only log the error once
                if (!hasErrorOccurred)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Exception in Lost Individual callout: " + ex.Message);
                    LoggingManager.Log("[JM Callouts Remastered Log]: Exception in Lost Individual callout: " + ex.Message);
                    Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~r~JM Callouts Remastered", "~r~Error", "An error occurred during the Lost Individual callout. Check logs for details and report it to the developer ASAP.");
                    hasErrorOccurred = true;
                }
                End();
                return;
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {

                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.MissionMessages = false;
                }

                End();
            }

            base.Process();
        }

        public override void End()
        {
            if (victim != null && victim.Exists()) victim.Delete();
            if (vicBlip != null && vicBlip.Exists()) vicBlip.Delete();
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (susBlip != null && susBlip.Exists()) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Lost Individual", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Lost Individual is safe and sound.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered]: Lost Individual is CODE 4!");

                LoggingManager.Log("[JM Callouts Remastered]: Lost Individual is CODE 4!");
            }

            base.End();
        }
    }
}