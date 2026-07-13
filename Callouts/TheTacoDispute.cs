using System;
using System.Collections.Generic;
using System.IO;
using CalloutInterfaceAPI;
using Newtonsoft.Json.Linq;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] The Taco Dispute", CalloutProbability.Medium, "A taco business requesting police assistance", "CODE2", "LSPD")]
    public class TheTacoDispute : Callout
    {
        private Ped suspect;
        private Blip suspectBlip;
        private Ped theManager;
        private Blip managerBlip;
        private Vector3 spawnpoint;
        private Vector3 managerSpawn;

        // dialog state
        private int suspectInitialCounter;
        private int suspectFinalCounter;
        private int managerCounter;
        private bool hasInteractedWithSuspect;
        private bool hasInteractedWithManager;
        private bool isResolved;

        private string suspectGender;
        private string managerGender;
        private string copGender;

        private static readonly string[] managerPedList = new string[] { "s_m_m_ammucountry", "ig_andreas", "csb_anita", "a_f_y_business_01" };
        private static readonly Random rng = new();

        // dialog scripts (populated on accept)
        private List<Action> suspectInitialDialogSteps;
        private List<Action> suspectFinalDialogSteps;
        private List<Action> managerDialogSteps;

        // loaded text resources
        private string[] suspectInitialTexts;
        private string[] suspectFinalTexts;
        private string[] managerTexts;

        // constants
        private const float InteractDistance = 10f;
        private const int HelpDisplayTimeShort = 100;
        private const int DialogPauseMs = 1500;
        private const float SuspectSideOffset = 1.8f;
        private const string DialogRelativePath = "Dialogs\\TheTacoDispute.dialog.json";

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(4.41f, -1604.42f, 29.29f),
                new(651.34f, 2727.58f, 42.00f),
                new(447.91f, -1244.57f, 30.29f),
            };

            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_The_Taco_Dispute_Callout_Audio");
            CalloutInterfaceAPI.Functions.SendMessage(this, "A dispute at the taco stand.");
            CalloutMessage = "Taco Stand Dispute";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: The Taco Dispute callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~The Taco Dispute", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Taco_Dispute_Respond_Code_2_Audio");

            try
            {
                // spawn suspect slightly to the side of the road to avoid traffic spawns
                Vector3 sideSpawn = spawnpoint;
                try
                {
                    float dirX = spawnpoint.X - MainPlayer.Position.X;
                    float dirY = spawnpoint.Y - MainPlayer.Position.Y;
                    float mag = (float)Math.Sqrt(dirX * dirX + dirY * dirY);
                    if (mag == 0f) mag = 1f;
                    dirX /= mag; dirY /= mag;
                    float perpX = -dirY;
                    float perpY = dirX;
                    sideSpawn = new Vector3(spawnpoint.X + perpX * SuspectSideOffset, spawnpoint.Y + perpY * SuspectSideOffset, spawnpoint.Z);
                }
                catch
                {
                    sideSpawn = spawnpoint;
                }

                suspect = new Ped(sideSpawn);
                suspect.IsPersistent = true;
                suspect.BlockPermanentEvents = true;
                JMCommonLib.PlayPedAnimation(suspect, "anim@amb@nightclub@peds@", "rcmme_amanda1_stand_loop_cop", -1f, AnimationFlags.Loop);

                suspectBlip = suspect.AttachBlip();
                suspectBlip.Color = System.Drawing.Color.Yellow;
                suspectBlip.IsRouteEnabled = true;

                // spawn manager
                try
                {
                    managerSpawn = new Vector3(spawnpoint.X + 1.5f, spawnpoint.Y + 0.5f, spawnpoint.Z);
                    string managerModel = managerPedList[rng.Next(managerPedList.Length)];

                    theManager = new Ped(managerModel, managerSpawn, 0f);
                    theManager.IsPersistent = true;
                    theManager.BlockPermanentEvents = true;

                    JMCommonLib.PlayPedAnimation(theManager, "amb@world_human_smoking@male@male_a", "idle_a", -1f, AnimationFlags.Loop);

                    managerBlip = theManager.AttachBlip();
                    managerBlip.Color = System.Drawing.Color.Red;
                }
                catch (Exception ex)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Failed to spawn manager for The Taco Dispute: " + ex.Message);
                    LoggingManager.Log("JM Callouts Remastered [ERROR]: Failed to spawn manager for The Taco Dispute: " + ex.Message);
                }

                // basic state
                suspectGender = suspect.IsMale ? "sir" : "ma'am";
                managerGender = (theManager != null && theManager.IsMale) ? "sir" : "ma'am";
                copGender = MainPlayer.IsMale ? "Sir" : "Ma'am";

                suspectInitialCounter = 0;
                suspectFinalCounter = 0;
                managerCounter = 0;
                hasInteractedWithSuspect = false;
                hasInteractedWithManager = false;
                isResolved = false;

                // load texts and build dialog actions
                LoadDialogTexts();
                PopulateDialogScripts();
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Error in OnCalloutAccepted for The Taco Dispute: " + ex.Message);
                LoggingManager.Log("JM Callouts Remastered [ERROR]: OnCalloutAccepted error: " + ex.Message);
                End();
            }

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

            try
            {
                // End callout with configured key
                if (Game.IsKeyDown(Settings.EndCall))
                {
                    End();
                }

                // Request backup
                if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
                {
                    PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~The Taco Dispute", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
                }

                // Check if player is dead
                if (MainPlayer.IsDead || !MainPlayer.IsAlive)
                {
                    End();
                    return;
                }

                // Check if suspect exists
                if (suspect == null || !suspect.Exists() || suspect.IsDead)
                {
                    if (suspect != null && suspect.IsDead)
                    {
                        Game.DisplayNotification("~r~The suspect has died. Callout ending.");
                    }
                    End();
                    return;
                }

                // suspect initial interaction (steps 1..6)
                if (suspect != null && suspect.Exists() && !hasInteractedWithSuspect)
                {
                    TryProcessDialog(suspect, ref suspectInitialCounter, suspectInitialDialogSteps, ref hasInteractedWithSuspect, suspectBlip, "interact with the suspect.", InteractDistance, HelpDisplayTimeShort);
                }

                // dialog with manager (only available after suspect asked to talk to manager)
                if (theManager != null && theManager.Exists() && hasInteractedWithSuspect && !hasInteractedWithManager)
                {
                    TryProcessDialog(theManager, ref managerCounter, managerDialogSteps, ref hasInteractedWithManager, managerBlip, "speak with the manager.", InteractDistance, HelpDisplayTimeShort);
                }

                // suspect final interaction (after manager cooperation)
                if (suspect != null && suspect.Exists() && hasInteractedWithManager && !isResolved)
                {
                    TryProcessDialog(suspect, ref suspectFinalCounter, suspectFinalDialogSteps, ref isResolved, suspectBlip, "inform the suspect of the resolution.", InteractDistance, HelpDisplayTimeShort);
                    if (isResolved)
                    {
                        // re-enable manager idle animation and set wander
                        GameFiber.Wait(3000);
                        if (suspect != null && suspect.Exists())
                        {
                            suspect.Tasks.Wander();
                        }
                        if (theManager != null && theManager.Exists())
                        {
                            JMCommonLib.PlayPedAnimation(theManager, "amb@world_human_smoking@male@male_a", "idle_a", -1f, AnimationFlags.Loop);
                        }
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~The Taco Dispute", "~g~Situation resolved~w~. Press ~y~" + Settings.EndCall.ToString() + "~w~ to end the callout.");
                    }
                }

                // Auto-end if suspect is arrested or detained
                if (LSPD_First_Response.Mod.API.Functions.IsPedStoppedByPlayer(suspect) ||
                    LSPD_First_Response.Mod.API.Functions.IsPedArrested(suspect))
                {
                    GameFiber.Sleep(2000);
                    End();
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Error in Process() for The Taco Dispute: " + ex.Message);
                LoggingManager.Log("JM Callouts Remastered [ERROR]: Process() error: " + ex.Message);
                End();
            }
        }

        public override void End()
        {
            try
            {
                CleanupEntities();

                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~The Taco Dispute", "~b~You~w~: Dispatch, we are ~g~Code4~w~. Show me back 10-8.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Code 4", "Return back to patrol", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                }

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("JM Callouts Remastered - The Taco Dispute is Code4!");
                }

                base.End();
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Error during End() for The Taco Dispute: " + ex.Message);
                LoggingManager.Log("JM Callouts Remastered [ERROR]: End() error: " + ex.Message);
            }
        }

        private void LoadDialogTexts()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dialogPath = Path.Combine(baseDir, DialogRelativePath);

            // Fallback defaults (exact original lines)
            string[] defaultSuspectInitial =
            {
                "~b~You~w~: Hello {suspectGender}, what seems to be the problem here?",
                "~y~Suspect~w~: Officer! This taco stand gave me the wrong order! I ordered carne asada and they gave me chicken!",
                "~b~You~w~: Okay, and did you talk to the manager about this issue?",
                "~y~Suspect~w~: I've tried talking to them! They won't help me! They said 'No refunds!' This is theft!",
                "~b~You~w~: Alright, let me speak with the manager. Please calm down and wait here.",
                "~y~Suspect~w~: Fine. But if this isn't resolved, I'm never eating here again! And I'm posting a bad review!"
            };

            string[] defaultSuspectFinal =
            {
                "~b~You~w~: Alright, I spoke with the manager.",
                "~y~Suspect~w~: And? Are they going to give me my money back?",
                "~b~You~w~: They've agreed to give you one free taco as a gesture of goodwill. But that's all they're offering.",
                "~y~Suspect~w~: ONE taco?! That's it? This is ridiculous!",
                "~b~You~w~: I understand you're frustrated, but this is a civil dispute. If you want to pursue it further, you can file a claim in small claims court.",
                "~y~Suspect~w~: Small claims court?! Over tacos?! You know what, forget it. I'll just take the free taco and leave.",
                "~b~You~w~: That's probably the best course of action. Have a good day, {suspectGender}.",
                "~y~Suspect~w~: Yeah, whatever. Thanks for trying, officer. But I'm definitely leaving a 1-star review!"
            };

            string[] defaultManager =
            {
                "~b~You~w~: Hello {managerGender}, I'm {Rank} {PlayerName}. I need to speak with you about a customer complaint.",
                "~r~Manager~w~: Oh great, that customer again! Look officer, they ordered the chicken tacos, I gave them chicken tacos!",
                "~b~You~w~: They claim they ordered carne asada. Do you have a receipt or order confirmation?",
                "~r~Manager~w~: We're a food truck! We don't do receipts! But I remember clearly - chicken tacos, extra salsa!",
                "~b~You~w~: Okay, but the customer is unhappy. Can you offer them a refund or replacement to resolve this?",
                "~r~Manager~w~: Officer, our policy is NO REFUNDS! It's posted right on the truck! They ate half the tacos already!",
                "~b~You~w~: Look, this is a civil matter. But in the interest of keeping the peace, I'd suggest you work something out.",
                "~r~Manager~w~: *sighs* Fine. Tell them they can have ONE free taco. But that's it! No more complaints!",
                "~b~You~w~: Alright, I'll let them know. Thank you for cooperating, {managerGender}.",
                "~r~Manager~w~: Sure thing, {Rank}. Just get them out of here before they scare off my other customers!"
            };

            try
            {
                if (File.Exists(dialogPath))
                {
                    string json = File.ReadAllText(dialogPath);
                    JObject root = JObject.Parse(json);

                    suspectInitialTexts = root["suspectInitial"]?.ToObject<string[]>() ?? defaultSuspectInitial;
                    suspectFinalTexts = root["suspectFinal"]?.ToObject<string[]>() ?? defaultSuspectFinal;
                    managerTexts = root["manager"]?.ToObject<string[]>() ?? defaultManager;
                }
                else
                {
                    suspectInitialTexts = defaultSuspectInitial;
                    suspectFinalTexts = defaultSuspectFinal;
                    managerTexts = defaultManager;
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Failed to load dialog JSON, using defaults: " + ex.Message);
                suspectInitialTexts = defaultSuspectInitial;
                suspectFinalTexts = defaultSuspectFinal;
                managerTexts = defaultManager;
            }
        }

        private string FormatDialogText(string template)
        {
            return template
                .Replace("{suspectGender}", suspectGender)
                .Replace("{managerGender}", managerGender)
                .Replace("{Rank}", Settings.Rank)
                .Replace("{PlayerName}", Game.LocalPlayer.Name)
                .Replace("{EndCall}", Settings.EndCall.ToString());
        }

        private void PopulateDialogScripts()
        {
            // Suspect initial dialog steps 1..6
            suspectInitialDialogSteps = new List<Action>
            {
                () =>
                {
                    JMCommonLib.TurnPedToPlayer(suspect);
                    Game.DisplaySubtitle(FormatDialogText(suspectInitialTexts[0]));
                },
                () =>
                {
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(suspectInitialTexts[1]));
                },
                () =>
                {
                    Game.DisplaySubtitle(FormatDialogText(suspectInitialTexts[2]));
                },
                () =>
                {
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(suspectInitialTexts[3]));
                },
                () =>
                {
                    JMCommonLib.PlayPedAnimation(suspect, "rcmjosh1", "idle", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle(FormatDialogText(suspectInitialTexts[4]));
                },
                () =>
                {
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(suspectInitialTexts[5]));
                    hasInteractedWithSuspect = true;
                    Game.DisplayHelp("~g~Talk to the manager (red blip) to resolve the situation.", 5000);

                    // Make manager blip route-enabled
                    if (managerBlip != null && managerBlip.Exists())
                    {
                        managerBlip.IsRouteEnabled = true;
                    }
                }
            };

            // Suspect final dialog steps (maps to original 7..14)
            suspectFinalDialogSteps = new List<Action>
            {
                () =>
                {
                    JMCommonLib.TurnPedToPlayer(suspect);
                    Game.DisplaySubtitle(FormatDialogText(suspectFinalTexts[0]));
                },
                () =>
                {
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(suspectFinalTexts[1]));
                },
                () =>
                {
                    Game.DisplaySubtitle(FormatDialogText(suspectFinalTexts[2]));
                },
                () =>
                {
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(suspectFinalTexts[3]));
                },
                () =>
                {
                    JMCommonLib.PlayPedAnimation(suspect, "rcmjosh1", "idle", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle(FormatDialogText(suspectFinalTexts[4]));
                },
                () =>
                {
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_no_way", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(suspectFinalTexts[5]));
                },
                () =>
                {
                    Game.DisplaySubtitle(FormatDialogText(suspectFinalTexts[6]));
                },
                () =>
                {
                    suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(suspectFinalTexts[7]));
                    isResolved = true;
                }
            };

            // Manager dialog steps 1..10
            managerDialogSteps = new List<Action>
            {
                () =>
                {
                    JMCommonLib.TurnPedToPlayer(theManager);
                    theManager.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_hello", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[0]));
                },
                () =>
                {
                    theManager.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[1]));
                },
                () =>
                {
                    JMCommonLib.PlayPedAnimation(theManager, "rcmjosh1", "idle", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[2]));
                },
                () =>
                {
                    theManager.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_bring_it_on", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[3]));
                },
                () =>
                {
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[4]));
                },
                () =>
                {
                    theManager.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[5]));
                },
                () =>
                {
                    JMCommonLib.PlayPedAnimation(theManager, "rcmjosh1", "idle", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[6]));
                },
                () =>
                {
                    theManager.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_no_way", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[7]));
                },
                () =>
                {
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[8]));
                },
                () =>
                {
                    theManager.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                    Game.DisplaySubtitle(FormatDialogText(managerTexts[9]));
                    hasInteractedWithManager = true;
                    Game.DisplayHelp("~g~Return to the suspect (yellow blip) to deliver the news.", 5000);

                    // Re-enable suspect route
                    if (suspectBlip != null && suspectBlip.Exists())
                    {
                        suspectBlip.IsRouteEnabled = true;
                    }
                }
            };
        }

        private void TryProcessDialog(Ped target, ref int counter, List<Action> steps, ref bool completedFlag, Blip routeBlip, string helpMessage, float interactDistance, int helpDisplayTime)
        {
            if (target == null || !target.Exists() || completedFlag)
            {
                return;
            }

            if (MainPlayer.DistanceTo(target) <= interactDistance)
            {
                if (routeBlip != null && routeBlip.Exists())
                {
                    routeBlip.IsRouteEnabled = false;
                }

                Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~w~ to " + helpMessage, helpDisplayTime);

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;

                    if (counter <= steps.Count)
                    {
                        try
                        {
                            steps[counter - 1].Invoke();
                        }
                        catch (Exception ex)
                        {
                            Game.LogTrivial("[JM Callouts Remastered Log]: Dialog step error: " + ex.Message);
                            LoggingManager.Log("JM Callouts Remastered [ERROR]: Dialog step error: " + ex.Message);
                        }
                    }

                    GameFiber.Sleep(DialogPauseMs);
                }
            }
        }

        private void CleanupEntities()
        {
            if (suspect != null && suspect.Exists())
            {
                suspect.Dismiss();
            }

            if (suspectBlip != null && suspectBlip.Exists())
            {
                suspectBlip.Delete();
            }

            if (theManager != null && theManager.Exists())
            {
                theManager.Dismiss();
            }

            if (managerBlip != null && managerBlip.Exists())
            {
                managerBlip.Delete();
            }
        }
    }
}
