using System;
using System.Collections.Generic;
using CalloutInterfaceAPI;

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
        private int counter;
        private int managerCounter;
        private string suspectGender;
        private string copGender;
        private string managerGender;
        private Vector3 managerSpawn;
        private bool hasInteractedWithSuspect;
        private bool hasInteractedWithManager;
        private bool isResolved;
        
        private static readonly string[] managerPedList = new string[] { "s_m_m_ammucountry", "ig_andreas", "csb_anita", "a_f_y_business_01" };
        private static readonly Random rng = new();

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
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_The_Taco_Dispute_Callout_Audio_1");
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
                // Offset the suspect slightly to the side of the road so they are not spawned in the middle of traffic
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
                    const float sideOffset = 1.8f;
                    sideSpawn = new Vector3(spawnpoint.X + perpX * sideOffset, spawnpoint.Y + perpY * sideOffset, spawnpoint.Z);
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

                // Spawn a manager ped at/near the callout location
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

                suspectGender = suspect.IsMale ? "sir" : "ma'am";
                managerGender = (theManager != null && theManager.IsMale) ? "sir" : "ma'am";
                copGender = MainPlayer.IsMale ? "Sir" : "Ma'am";
                counter = 0;
                managerCounter = 0;
                hasInteractedWithSuspect = false;
                hasInteractedWithManager = false;
                isResolved = false;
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
                }

                // Check if entities still exist
                if (suspect == null || !suspect.Exists() || suspect.IsDead)
                {
                    if (suspect != null && suspect.IsDead)
                    {
                        Game.DisplayNotification("~r~The suspect has died. Callout ending.");
                    }
                    End();
                    return;
                }

                // Dialog interaction when close to suspect
                if (MainPlayer.DistanceTo(suspect) <= 10f && !hasInteractedWithSuspect)
                {
                    if (suspectBlip != null && suspectBlip.Exists())
                    {
                        suspectBlip.IsRouteEnabled = false;
                    }

                    Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~w~ to interact with the suspect.", 100);

                    if (Game.IsKeyDown(Settings.Dialog))
                    {
                        counter++;

                        switch (counter)
                        {
                            case 1:
                                JMCommonLib.TurnPedToPlayer(suspect);
                                Game.DisplaySubtitle("~b~You~w~: Hello " + suspectGender + ", what seems to be the problem here?");
                                break;
                            case 2:
                                suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~y~Suspect~w~: Officer! This taco stand gave me the wrong order! I ordered carne asada and they gave me chicken!");
                                break;
                            case 3:
                                Game.DisplaySubtitle("~b~You~w~: Okay, and did you talk to the manager about this issue?");
                                break;
                            case 4:
                                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~y~Suspect~w~: I've tried talking to them! They won't help me! They said 'No refunds!' This is theft!");
                                break;
                            case 5:
                                JMCommonLib.PlayPedAnimation(suspect, "rcmjosh1", "idle", -1f, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~b~You~w~: Alright, let me speak with the manager. Please calm down and wait here.");
                                break;
                            case 6:
                                suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~y~Suspect~w~: Fine. But if this isn't resolved, I'm never eating here again! And I'm posting a bad review!");
                                hasInteractedWithSuspect = true;
                                Game.DisplayHelp("~g~Talk to the manager (red blip) to resolve the situation.", 5000);
                                
                                // Make manager blip route-enabled
                                if (managerBlip != null && managerBlip.Exists())
                                {
                                    managerBlip.IsRouteEnabled = true;
                                }
                                break;
                        }

                        GameFiber.Sleep(1500);
                    }
                }

                // Dialog with manager
                if (theManager != null && theManager.Exists() && MainPlayer.DistanceTo(theManager) <= 10f && hasInteractedWithSuspect && !hasInteractedWithManager)
                {
                    if (managerBlip != null && managerBlip.Exists())
                    {
                        managerBlip.IsRouteEnabled = false;
                    }

                    Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~w~ to speak with the manager.", 100);

                    if (Game.IsKeyDown(Settings.Dialog))
                    {
                        managerCounter++;

                        switch (managerCounter)
                        {
                            case 1:
                                JMCommonLib.TurnPedToPlayer(theManager);
                                theManager.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_hello", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~b~You~w~: Hello " + managerGender + ", I'm " + Settings.Rank + " " + Game.LocalPlayer.Name + ". I need to speak with you about a customer complaint.");
                                break;
                            case 2:
                                theManager.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~r~Manager~w~: Oh great, that customer again! Look officer, they ordered the chicken tacos, I gave them chicken tacos!");
                                break;
                            case 3:
                                JMCommonLib.PlayPedAnimation(theManager, "rcmjosh1", "idle", -1f, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~b~You~w~: They claim they ordered carne asada. Do you have a receipt or order confirmation?");
                                break;
                            case 4:
                                theManager.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_bring_it_on", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~r~Manager~w~: We're a food truck! We don't do receipts! But I remember clearly - chicken tacos, extra salsa!");
                                break;
                            case 5:
                                Game.DisplaySubtitle("~b~You~w~: Okay, but the customer is unhappy. Can you offer them a refund or replacement to resolve this?");
                                break;
                            case 6:
                                theManager.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~r~Manager~w~: Officer, our policy is NO REFUNDS! It's posted right on the truck! They ate half the tacos already!");
                                break;
                            case 7:
                                JMCommonLib.PlayPedAnimation(theManager, "rcmjosh1", "idle", -1f, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~b~You~w~: Look, this is a civil matter. But in the interest of keeping the peace, I'd suggest you work something out.");
                                break;
                            case 8:
                                theManager.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_no_way", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~r~Manager~w~: *sighs* Fine. Tell them they can have ONE free taco. But that's it! No more complaints!");
                                break;
                            case 9:
                                Game.DisplaySubtitle("~b~You~w~: Alright, I'll let them know. Thank you for cooperating, " + managerGender + ".");
                                break;
                            case 10:
                                theManager.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~r~Manager~w~: Sure thing, " + Settings.Rank + ". Just get them out of here before they scare off my other customers!");
                                hasInteractedWithManager = true;
                                Game.DisplayHelp("~g~Return to the suspect (yellow blip) to deliver the news.", 5000);
                                
                                // Re-enable suspect route
                                if (suspectBlip != null && suspectBlip.Exists())
                                {
                                    suspectBlip.IsRouteEnabled = true;
                                }
                                break;
                        }

                        GameFiber.Sleep(1500);
                    }
                }

                // Final resolution with suspect
                if (MainPlayer.DistanceTo(suspect) <= 10f && hasInteractedWithManager && !isResolved)
                {
                    if (suspectBlip != null && suspectBlip.Exists())
                    {
                        suspectBlip.IsRouteEnabled = false;
                    }

                    Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~w~ to inform the suspect of the resolution.", 100);

                    if (Game.IsKeyDown(Settings.Dialog))
                    {
                        counter++;

                        switch (counter)
                        {
                            case 7:
                                JMCommonLib.TurnPedToPlayer(suspect);
                                Game.DisplaySubtitle("~b~You~w~: Alright, I spoke with the manager.");
                                break;
                            case 8:
                                suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~y~Suspect~w~: And? Are they going to give me my money back?");
                                break;
                            case 9:
                                Game.DisplaySubtitle("~b~You~w~: They've agreed to give you one free taco as a gesture of goodwill. But that's all they're offering.");
                                break;
                            case 10:
                                suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~y~Suspect~w~: ONE taco?! That's it? This is ridiculous!");
                                break;
                            case 11:
                                JMCommonLib.PlayPedAnimation(suspect, "rcmjosh1", "idle", -1f, AnimationFlags.Loop);
                                Game.DisplaySubtitle("~b~You~w~: I understand you're frustrated, but this is a civil dispute. If you want to pursue it further, you can file a claim in small claims court.");
                                break;
                            case 12:
                                suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_no_way", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~y~Suspect~w~: Small claims court?! Over tacos?! You know what, forget it. I'll just take the free taco and leave.");
                                break;
                            case 13:
                                Game.DisplaySubtitle("~b~You~w~: That's probably the best course of action. Have a good day, " + suspectGender + ".");
                                break;
                            case 14:
                                suspect.Tasks.PlayAnimation(new AnimationDictionary("gestures@m@standing@casual"), "gesture_pleased", -1f, AnimationFlags.UpperBodyOnly);
                                Game.DisplaySubtitle("~y~Suspect~w~: Yeah, whatever. Thanks for trying, officer. But I'm definitely leaving a 1-star review!");
                                isResolved = true;
                                
                                // Dismiss peds after resolution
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
                                break;
                        }

                        GameFiber.Sleep(1500);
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
