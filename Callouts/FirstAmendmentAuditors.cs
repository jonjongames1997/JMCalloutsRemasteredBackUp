using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] 1st Amendment Auditor - Union Depository", CalloutProbability.Medium, "Security reporting an individual refusing to leave government property", "Code 2", "LSPD")]
    
    public class FirstAmendmentAuditors : Callout
    {
        private Ped suspect;
        private Ped securityOfficer;
        private Blip suspectBlip;
        private Blip securityBlip;
        private Vector3 spawnpoint;
        private Vector3 securitySpawnpoint;
        private float suspectHeading;
        private float securityHeading;
        private int suspectDialogueCounter;
        private int securityDialogueCounter;
        private string malefemale;
        private string pronoun;
        private string pronoun2;
        private bool hasPlayerApproachedSuspect;
        private bool hasPlayerApproachedSecurity;
        private bool hasSpokenToSecurity;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new Vector3(15.28f, -673.21f, 47.73f);
            suspectHeading = 166.38f;
            securitySpawnpoint = new Vector3(2.71f, -708.50f, 45.97f);
            securityHeading = 203.73f;
            
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_First_Amendment_Auditor_Crimes_01", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Security officer requiring assistance.");
            CalloutMessage = "First Amendment Auditor Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered Log: First Amendment Auditor callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~First Amendment Auditor", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", spawnpoint);

            // Create suspect
            suspect = new Ped(spawnpoint, suspectHeading);
            if (suspect.Exists())
            {
                suspect.IsPersistent = true;
                suspect.BlockPermanentEvents = true;

                suspectBlip = suspect.AttachBlip();
                if (suspectBlip.Exists())
                {
                    suspectBlip.Color = System.Drawing.Color.Red;
                    suspectBlip.Name = "Suspect";
                    suspectBlip.IsRouteEnabled = true;
                }
            }

            // Create security officer
            securityOfficer = new Ped("s_m_m_security_01", securitySpawnpoint, securityHeading);
            if (securityOfficer.Exists())
            {
                securityOfficer.IsPersistent = true;
                securityOfficer.BlockPermanentEvents = true;
                securityOfficer.KeepTasks = true;
                securityOfficer.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_cop_idles@male@idle_b"), "idle_e", -1f, AnimationFlags.Loop);

                securityBlip = securityOfficer.AttachBlip();
                if (securityBlip.Exists())
                {
                    securityBlip.Color = System.Drawing.Color.Green;
                    securityBlip.Name = "Security Officer";
                }
            }

            // Set pronouns based on suspect gender
            malefemale = suspect.IsMale ? "Sir" : "Ma'am";
            pronoun = suspect.IsMale ? "he" : "she";
            pronoun2 = suspect.IsMale ? "him" : "her";

            suspectDialogueCounter = 0;
            securityDialogueCounter = 0;
            hasPlayerApproachedSuspect = false;
            hasPlayerApproachedSecurity = false;
            hasSpokenToSecurity = false;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            CleanupEntities();
            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            // Check for end callout key
            if (Game.IsKeyDown(Settings.EndCall))
            {
                End();
                return;
            }

            // Check for player death
            if (MainPlayer.IsDead || !MainPlayer.Exists())
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                End();
                return;
            }

            // Request backup
            if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
            {
                PolicingRedefined.API.BackupAPI.RequestBackup(PolicingRedefined.API.EBackupUnit.LocalPatrol, PolicingRedefined.Backup.Entities.EBackupResponseCode.Code2, true, true, true);
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~First Amendment Auditor", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
                GameFiber.Sleep(1000); // Prevent spam
            }

            // Handle suspect entity validation
            if (suspect == null || !suspect.Exists())
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("JM Callouts Remastered Log: Suspect no longer exists, ending callout.");
                }
                End();
                return;
            }

            // Security Officer Dialog system
            if (securityOfficer != null && securityOfficer.Exists() && MainPlayer.DistanceTo(securityOfficer) <= 10f)
            {
                if (!hasPlayerApproachedSecurity)
                {
                    hasPlayerApproachedSecurity = true;
                    Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~w~ to talk with the ~g~Security Officer~w~.", 5000);
                }

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    HandleSecurityDialogue();
                    GameFiber.Sleep(500); // Prevent double-press
                }
            }

            // Suspect Dialog system
            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {
                if (!hasPlayerApproachedSuspect)
                {
                    hasPlayerApproachedSuspect = true;
                    if (suspectDialogueCounter == 0)
                    {
                        Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~w~ to talk with the ~r~Suspect~w~.", 5000);
                    }
                }

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    HandleSuspectDialogue();
                    GameFiber.Sleep(500); // Prevent double-press
                }
            }

            // Auto-end if suspect is arrested or dead
            if (suspect.IsCuffed || suspect.IsDead)
            {
                GameFiber.Wait(3000);
                End();
            }
        }

        private void HandleSecurityDialogue()
        {
            securityDialogueCounter++;
            try
            {
                switch (securityDialogueCounter)
                {
                    case 1:
                        JMCommonLib.TurnPedToPlayer(securityOfficer);
                        securityOfficer.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_hello", 2.0f, AnimationFlags.None);
                        Game.DisplaySubtitle("~g~Security Officer~w~: Thank God you're here, officer! I've been dealing with this person for over 20 minutes now.", 7000);
                        break;
                    case 2:
                        securityOfficer.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                        Game.DisplaySubtitle("~b~You~w~: What's the situation here?", 4000);
                        break;
                    case 3:
                        securityOfficer.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                        Game.DisplaySubtitle("~g~Security Officer~w~: That individual over there is filming the Union Depository entrance and refusing to leave when asked.", 7000);
                        break;
                    case 4:
                        Game.DisplaySubtitle("~g~Security Officer~w~: " + pronoun.Substring(0, 1).ToUpper() + pronoun.Substring(1) + " keeps saying it's " + pronoun2 + " First Amendment right and won't listen to reason.", 7000);
                        break;
                    case 5:
                        Game.DisplaySubtitle("~b~You~w~: I understand. Has " + pronoun + " been aggressive or threatening in any way?", 6000);
                        break;
                    case 6:
                        securityOfficer.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_no_way", 2.0f, AnimationFlags.None);
                        GameFiber.Wait(1000);
                        Game.DisplaySubtitle("~g~Security Officer~w~: No, just extremely argumentative and won't stop filming. This is federal property, and we've asked " + pronoun2 + " multiple times to leave.", 8000);
                        break;
                    case 7:
                        Game.DisplaySubtitle("~b~You~w~: Alright, I'll go talk to " + pronoun2 + " and handle this. Please stand by.", 6000);
                        break;
                    case 8:
                        securityOfficer.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", 2.0f, AnimationFlags.None);
                        GameFiber.Wait(1000);
                        Game.DisplaySubtitle("~g~Security Officer~w~: Thank you, officer. I really appreciate the backup on this.", 6000);
                        hasSpokenToSecurity = true;
                        if (suspectBlip != null && suspectBlip.Exists())
                        {
                            suspectBlip.Flash(500, -1);
                            Game.DisplayHelp("Now go talk to the ~r~Suspect~w~.", 5000);
                        }
                        break;
                    case 9:
                        securityOfficer.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_cop_idles@male@idle_b"), "idle_e", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~g~Security Officer~w~: I'll be right here if you need anything else.", 5000);
                        break;
                    default:
                        if (hasSpokenToSecurity)
                        {
                            securityOfficer.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_cop_idles@male@idle_b"), "idle_e", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~g~Security Officer~w~: Let me know if you need any additional information.", 5000);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("JM Callouts Remastered Log: Error in security dialogue: " + ex.Message);
                LoggingManager.Log("JM Callouts Remastered Log: Error in security dialogue: " + ex.Message + "\n" + ex.StackTrace);
            }
        }

        private void HandleSuspectDialogue()
        {
            suspectDialogueCounter++;
            try
            {
                switch (suspectDialogueCounter)
                {
                    case 1:
                        JMCommonLib.TurnPedToPlayer(suspect);
                        Game.DisplaySubtitle("~b~You~w~: Hello, there " + malefemale + ". What seems to be the issue?", 5000);
                        break;
                    case 2:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                        Game.DisplaySubtitle("~y~Suspect~w~: This security officer is not letting me film. I have the right of ~y~'Freedom of the Press'~w~ to film anywhere I want.", 7000);
                        break;
                    case 3:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: You know you are on federal government property, right?", 5000);
                        break;
                    case 4:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                        Game.DisplaySubtitle("~y~Suspect~w~: Yeah, so what? I have the right to film. It's called 'Freedom Of The Press', you dumb fuck.", 7000);
                        break;
                    case 5:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: Ok, " + malefemale + ", I'm not gonna argue with you on this subject. Sit tight here and I'll talk to security and get their side.", 7000);
                        if (!hasSpokenToSecurity && securityBlip != null && securityBlip.Exists())
                        {
                            securityBlip.Flash(500, -1);
                        }
                        break;
                    case 6:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                        Game.DisplaySubtitle("~y~Suspect~w~: Fine!!!", 4000);
                        break;
                    case 7:
                        if (!hasSpokenToSecurity)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("Go talk to ~g~Security~w~ then return to the suspect. Press ~y~" + Settings.Dialog + "~w~ to continue the conversation.", 8000);
                            suspectDialogueCounter = 6; // Keep them at this stage until security is talked to
                        }
                        else
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Okay, " + malefemale + ", The security officer wants you to leave the premises now.", 6000);
                        }
                        break;
                    case 8:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                        Game.DisplaySubtitle("~y~Suspect~w~: Are you fucking serious???? This is public property!", 6000);
                        break;
                    case 9:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: No " + malefemale + ", this is federal government property. You need to leave now.", 6000);
                        break;
                    case 10:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                        Game.DisplaySubtitle("~y~Suspect~w~: You're violating my Constitutional rights! I'm not doing anything illegal!", 7000);
                        break;
                    case 11:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: Leave now or you'll be in cuffs and charged with trespassing and refusing to leave. Your choice, " + malefemale + ".", 7000);
                        break;
                    case 12:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                        Game.DisplaySubtitle("~y~Suspect~w~: I'm not leaving. Do what you gotta do, pig!", 6000);
                        break;
                    case 13:
                        suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                        Game.DisplaySubtitle("~b~You~w~: You're under arrest for trespassing on federal property, " + malefemale + ".", 5000);
                        break;
                    case 14:
                        if (suspect.Exists())
                        {
                            suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 500, true);
                            suspect.Tasks.ReactAndFlee(MainPlayer);
                            if (suspectBlip != null && suspectBlip.Exists())
                            {
                                suspectBlip.IsRouteEnabled = false;
                            }
                        }
                        Game.DisplaySubtitle("~r~Suspect has pulled a weapon!~w~ Arrest or neutralize the suspect, Officer!", 6000);
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~First Amendment Auditor", "~r~SHOTS FIRED! OFFICER NEEDS ASSISTANCE!");
                        break;
                    default:
                        if (suspectDialogueCounter > 14)
                        {
                            Game.DisplaySubtitle("Conversation ended. Handle the situation.", 4000);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("JM Callouts Remastered Log: Error in suspect dialogue: " + ex.Message);
                LoggingManager.Log("JM Callouts Remastered Log: Error in suspect dialogue: " + ex.Message + "\n" + ex.StackTrace);
            }
        }

        private void CleanupEntities()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (securityOfficer != null && securityOfficer.Exists()) securityOfficer.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();
            if (securityBlip != null && securityBlip.Exists()) securityBlip.Delete();
        }

        public override void End()
        {
            CleanupEntities();

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~First Amendment Auditor", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "First Amendment Auditor is under control.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - First Amendment Auditor is Code 4!");
            }

            base.End();
        }
    }
}
