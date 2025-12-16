using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Unauthorized Access - Richard's Majestic", CalloutProbability.Medium, "Reports of a trespasser", "Code 2", "LSPD")]

    public class UnauthorizedAccessMovieStudio : Callout
    {
        private static readonly string[] wepList = new string[] { "WEAPON_PISTOL_MK2", "WEPAON_SPECIALCARBINE", "WEPAON_ASSAULTRIFLE", "WEAPON_PISTOL", "WEAPON_COMBATPISTOL", "WEAPON_BAT", "WEAPON_GOLFCLUB" };
        private static Ped suspect;
        private static Blip susBlip;
        private static Vector3 spawnpoint;
        private static string malefemale;
        private static int counter;
        private enum ScenarioType { Aggressive, Flee, Comply }
        private static ScenarioType scenario;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                // Richard's Majestic Movie Studio //

                new(-1050.09f, -512.47f, 36.04f), // Near Solomon's Office
                new(-1116.63f, -502.75f, 35.81f), // Dressing Room Trailer near the movie set
                new(-1135.64f, -458.73f, 35.42f), // Electricty Trailer near the movie set
                new(-1157.02f, -563.55f, 35.78f), // Ac Units near the movie set
                new(-1189.71f, -537.50f, 28.75f),
                new(-1187.39f, -496.85f, 35.57f),
                new(-1187.11f, -457.27f, 33.92f),
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A security officer reporting an individual trespassing on private property without proper access.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Unauthorized_Access_Movie_Studio_Audio");
            CalloutMessage = "Unauthorized Movie Access Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered Log: Unauthorized Acces Movie Studio callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Unauthorized Access Movie Studio", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            else
            {
                Settings.ConsoleCommandHelp = false;
            }

            Random rand = new Random();
            scenario = (ScenarioType)rand.Next(0, 3); // Randomly pick a scenario

            suspect = new Ped(spawnpoint);
            suspect.IsPersistent = true;
            suspect.BlockPermanentEvents = true;
            suspect.IsValid();
            suspect.Exists();

            susBlip = suspect.AttachBlip();
            susBlip.Color = System.Drawing.Color.Yellow;
            susBlip.IsRouteEnabled = true;

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect.Exists()) suspect.Delete();
            if (susBlip.Exists()) susBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {
                try
                {
                    if (MainPlayer.DistanceTo(suspect) <= 10f)
                    {
                        if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                        {
                            counter++;

                            switch (scenario)
                            {
                                case ScenarioType.Aggressive:
                                    if (counter == 1)
                                        Game.DisplaySubtitle("~b~You~w~: Excuse me, " + malefemale + ". Talk to me real quick.");
                                    else if (counter == 2)
                                        Game.DisplaySubtitle("~r~Suspect~w~: What do you want, Officer?");
                                    else if (counter == 3)
                                        Game.DisplaySubtitle("~b~You~w~: You're trespassing. I need you to leave.");
                                    else if (counter == 4)
                                        Game.DisplaySubtitle("~r~Suspect~w~: I'm not going anywhere!");
                                    else if (counter == 5)
                                    {
                                        Game.DisplaySubtitle("~r~Suspect~w~: Take this!");
                                        suspect.Tasks.FightAgainst(MainPlayer);
                                        suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 500, true);
                                    }
                                    break;

                                case ScenarioType.Flee:
                                    if (counter == 1)
                                        Game.DisplaySubtitle("~b~You~w~: Excuse me, " + malefemale + ". Can I talk to you?");
                                    else if (counter == 2)
                                        Game.DisplaySubtitle("~r~Suspect~w~: Uh... I didn't do anything!");
                                    else if (counter == 3)
                                    {
                                        Game.DisplaySubtitle("~r~Suspect~w~: I'm out of here!");
                                        suspect.Tasks.ReactAndFlee(MainPlayer);
                                    }
                                    break;

                                case ScenarioType.Comply:
                                    if (counter == 1)
                                        Game.DisplaySubtitle("~b~You~w~: Excuse me, " + malefemale + ". Can I see your authorization?");
                                    else if (counter == 2)
                                        Game.DisplaySubtitle("~r~Suspect~w~: Sorry, Officer. I didn't know I needed one.");
                                    else if (counter == 3)
                                        Game.DisplaySubtitle("~b~You~w~: Please leave the premises.");
                                    else if (counter == 4)
                                    {
                                        Game.DisplaySubtitle("~r~Suspect~w~: Of course, I'm leaving now.");
                                        suspect.Tasks.Wander();
                                    }
                                    break;
                            }
                        }
                    }
                }
                catch (Exception error)
                {
                    Game.LogTrivial($"JM Callouts Remastered Error: {error.StackTrace}");
                    Game.LogTrivial($"JM Callouts Remastered Error: {error.Message}");
                    LoggingManager.Log($"JM Callouts Remastered Error: {error.StackTrace}");
                    LoggingManager.Log($"JM Callouts Remastered Error: {error.Message}");
                }


                if (MainPlayer.IsDead)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }

                if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Nice work, Officer!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }
            }
        }

        public override void End()
        {
            if (suspect.Exists()) suspect.Dismiss();
            if (susBlip.Exists()) susBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Unauthorized Access Movie Studio", "~b~You:~w~ Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered Log: Unauthorized Access Movie Studio is code 4");
            }

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect Neutralized!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            base.End();
        }
    }
}
