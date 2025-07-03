using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] 9-1-1 Hang Up", CalloutProbability.Medium, "An individual hung up on 911.", "Code 2", "LSPD")]

    public class _911HangUp : Callout
    {

        // General Variables //
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static string malefemale;
        private static int counter;
        private static bool callerDialogue = false;
        private static bool officerdialogue = false;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(1082.087f, -346.2961f, 67.1872f), // Mirror Park near Horny's //
                new(-1294.99f, -1316.46f, 4.69f), // OCRP Postal 305/Vespucci Beach //
                new(-1281.43f, -1139.24f, 6.47f), // Bean Machine in Vespucci Beach
                new(-1335.80f, -929.51f, 11.75f), // Motel Near Rob's Liquors
                new(-232.05f, -2055.64f, 27.62f), // Maze Bank Arena Parking 
                new(139.11f, -1635.78f, 29.30f), // Near Ron Station on Davis Ave
                new(130.16f, -1737.21f, 30.11f), // Train Station next to Davis Mall
                new(-1324.74f, -397.55f, 35.83f), // Ammunation in Morningwood 
                new(332.11f, 180.63f, 103.11f), // Oriental Theatre on Vinewood Blvd.
                new(344.79f, -191.55f, 57.23f), // OCRP Postal 582
                new(757.17f, -229.23f, 66.11f), // The park near Cab Depot
                new(1316.90f, -1666.68f, 51.24f), // OCRP Postal 184
                new(947.70f, -2112.82f, 30.56f), // Meat Factory Near Mirror Park
                new(1072.90f, -3066.06f, 5.58f), // The docks 
                new(501.06f, -3015.24f, 5.72f), // OCRP Postal 28
                new(181.76f, -2996.86f, 5.42f), // OCRP postal 23
                new(-169.38f, -2615.76f, 5.68f), // The Ports
                new(-993.00f, -2130.90f, 10.20f), // Near LSIA
                new(-1049.26f, -1622.02f, 3.96f), // Vespucci Beach/OCRP Postal 321
                new(-1038.28f, -1133.90f, 1.83f), // Vespucci Canals
                new(-1367.36f, -658.04f, 27.53f), // OCRP Postal 628
                new(-3224.25f, 1080.55f, 10.52f), // Chumash/G.O.H.
                new(-448.69f, 118.38f, 64.22f), // OCRP Postal 527
                new(-9.04f, -285.22f, 46.86f), // OCRP Postal 540
                new(470.14f, 270.12f, 102.73f), // Clinton Ave Hotel
                new(267.27f, 2604.40f, 44.83f), // Route 68
                new(12.80f, 3686.28f, 39.65f), // Stab City
                new(-255.89f, 6248.51f, 31.49f), // Paleto Bay
                new(3319.07f, 5175.83f, 18.42f), // Catfish View
                new(), // Willie's Grocery Store
            };
            Spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A civilian called 9-1-1 then immediately hung up. Deal with this, Officer.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_911HangUp_Callout_Audio_1");
            CalloutMessage = "9-1-1 Hangup"; // Brief description of callout //
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: 9-1-1 Hang Up callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~9-1-1 Hang Up", "~b~Dispatch~w~: Suspect has been spotted. Respond ~r~Code 2~w~.");
            Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_911HangUp_Callout_Audio_2");

            Suspect = new Ped(Spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            Suspect.IsValid();

            SuspectBlip = Suspect.AttachBlip();
            Suspect.Tasks.PutHandsUp(500, MainPlayer);
            SuspectBlip.Color = System.Drawing.Color.Yellow;
            SuspectBlip.IsRouteEnabled = true;

            if (Suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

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

            if (MainPlayer.DistanceTo(Suspect) <= 10f)
            {

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;

                    try
                    {
                        if (counter == 1)
                        {
                            NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Suspect, MainPlayer, -1);
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: Excuse me, Citizen, Can I speak to you for a moment?"));
                        }
                        if (counter == 2)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: Of course, Officer. What's going on?"));
                        }
                        if (counter == 3)
                        {
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: We received a call from your cell phone ping. Did you call 9-1-1?"));
                        }
                        if (counter == 4)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: No I didn't call 9-1-1, what made you think that?"));
                        }
                        if (counter == 5)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: We received a 9-1-1 call from your phone, but it was disconnected. Are you sure you didn't call?"));
                        }
                        if (counter == 6)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Suspect~w~: I didn't call 9-1-1, I don't know why you would think that.");
                        }
                        if (counter == 7)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Well, we have to check it out. Can I see your ID?");
                        }
                        if (counter == 8)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle("~y~Suspect~w~: Sure, here it is. Is that all?");
                        }
                        if(counter == 9)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~Player~w~: Yes, thank you. Just stand by for me, please.");
                        }
                        if(counter == 10)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: No problem, Officer. I'll be right here."));
                        }
                        if(counter == 11)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("_911HangUp_Dialog_OfficerResponse5"));
                        }
                        if(counter == 12)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: Thank you for your cooperation."));
                        }
                        if(counter == 13)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: If you didn't call 9-1-1, then why did we receive a call from your phone?"));
                        }
                        if(counter == 14)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Localization.Translate("_911HangUp_Dialog_Response7"));
                        }
                        if(counter == 15)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("_911HangUp_Dialog_OfficerResponse7"));
                        }
                        if(counter == 16)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: I don't know, maybe it was a mistake or a pocket dial."));
                        }
                        if(counter == 17)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: Alright, well, if you didn't call 9-1-1, then we have to let you go. But please be careful with your phone."));
                        }
                        if(counter == 18)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: I will, Officer. Thank you for checking."));
                        }
                        if(counter == 19)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: No problem, have a good day."));
                        }
                        if(counter == 20)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: You too, Officer. Take care."));
                        }
                        if(counter == 21)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Localization.Translate("~b~Player~w~: If you have any further questions, feel free to call us back."));
                        }
                        if(counter == 22)
                        {
                            Suspect.Tasks.PlayAnimation(new AnimationDictionary("missheist_agency3aig_24"), "agent02_conversation", -1f, AnimationFlags.UpperBodyOnly);
                            Game.DisplaySubtitle(Localization.Translate("~y~Suspect~w~: I will, thank you. Goodbye."));
                        }
                        if(counter == 23)
                        {
                            Suspect.Tasks.Wander();
                            Game.DisplaySubtitle(Localization.Translate("Conversation Ended"));
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JMCallouts [LOG]: Error found in 9-1-1 Hangup callout: " + ex.Message);
                        Game.LogTrivial("JMCallouts [LOG]: Stacktrace Error: " + ex.StackTrace);
                    }
                }
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                bool missionMessages = Settings.MissionMessages;
                if (missionMessages == true)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard(Localization.Translate("Mission Failed"), Localization.Translate("MISSION_FAILED_CALLOUT2"), RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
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
            if (Suspect) Suspect.Dismiss();
            if (SuspectBlip) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~9-1-1 Hang Up", "~b~You~w~: Dispatch, we are ~g~Code 4~w~! Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            bool missionMessages = Settings.MissionMessages;
            if(missionMessages == true)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard(Localization.Translate("Code 4"), Localization.Translate("No further assistance needed."), RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                missionMessages = false;
                return;
            }

            Game.LogTrivial("JM Callouts Remastered [LOG]: 911 Hang Up is Code 4!");
            base.End();
        }
    }
}
