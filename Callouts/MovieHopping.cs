using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Movie Hopping", CalloutProbability.Medium, "Reports of a movie goer sneaking into the movies without a ticket", "Code 1", "LSPD")]


    public class MovieHopping : Callout
    {
        // Instance fields to avoid shared static state between callouts
        private static Ped suspect;
        private static Blip suspectBlip;
        private static Vector3 spawnpoint;
        private static int counter;
        private static string malefemale;
        private static bool dialogKeyWasDown;

        // Shared, readonly list of spawn points to avoid allocating on each callout display
        private static readonly System.Collections.Generic.List<Vector3> SpawnPoints = new()
        {
            new(301.34f, 202.71f, 104.38f), // Oriental Theater on Vinewood Blvd
            new(395.79f, -711.73f, 29.28f), // Movie theater near Mission Row PD
            new(-1420.45f, -213.17f, 46.50f), // Movie Theater in Morningwood
            new(-720.09f, -681.83f, 30.31f), // Valedaz Movie Theater
            new(-1370.69f, -171.10f, 47.48f) // Movie theater next to Tennis court near Morningwood
        };

        // Dialog lines in order. Using an array makes the logic simpler and avoids lots of conditional checks.
        private static readonly string[] DialogLines = new[]
        {
            "~b~Player~w~: Excuse me, citizen. Come here and talk to me.",
            "~y~Suspect~w~: I didn't do anything wrong, Officer. I wanted to see a movie so bad.",
            "~b~Player~w~: Where is your movie ticket? May I see it please?",
            "~y~Suspect~w~: I don't have one, I'm broke. Tickets are f***ing almost $15 per person.",
            "~b~Player~w~: You know you can be charged with a misdemeanor, right?",
            "~y~Suspect~w~: WHAT?!!!! HOW? That's bullsh*t! I'm not leaving until I see that film",
            "~b~Player~w~: Citizen, you either leave now or be put in cuffs. It's your choice.",
            "~y~Suspect~w~: F**K YOU!",
            "~b~Player~w~: You are under arrest. Put your hands behind your back.",
            "~y~Suspect~w~: Nope, I'm not going to jail. I can't survive prison, they'll kill me. You'll never take me alive, copper."
        };

        public override bool OnBeforeCalloutDisplayed()
        {
            try
            {
                // Reuse the shared SpawnPoints list to avoid allocations
                spawnpoint = LocationChooser.ChooseNearestLocation(SpawnPoints);

                // Validate spawnpoint
                if (spawnpoint == default(Vector3))
                {
                    Game.LogTrivial("[JM Callouts Remastered] MovieHopping: Invalid spawnpoint returned by LocationChooser.");
                    LoggingManager.Log("MovieHopping: Invalid spawnpoint returned by LocationChooser.");
                    Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered", "~r~Error", "Failed to determine a valid spawn point for Movie Hopping.");
                    return false;
                }

                ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Movie_Hopping_Audio_1");
                CalloutInterfaceAPI.Functions.SendMessage(this, "Reports of a movie goer without a movie ticket");
                CalloutMessage = "Movie Hopping In Progress";
                CalloutPosition = spawnpoint;

                return base.OnBeforeCalloutDisplayed();
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JM Callouts Remastered] MovieHopping OnBeforeCalloutDisplayed error: {ex.Message}");
                LoggingManager.Log($"MovieHopping OnBeforeCalloutDisplayed error: {ex.Message}\n{ex.StackTrace}");
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered", "~r~Error", "An error occurred while preparing the Movie Hopping callout. See logs.");
                return false;
            }
        }

        public override bool OnCalloutAccepted()
        {
            try
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Movie Hopping callout accepted!");
                    LoggingManager.Log("[JM Callouts Remastered Log]: Movie Hopping callout accepted!");
                }
                else
                {
                    Settings.EnableDebugLogging = false;
                }

                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Movie Hopping", "~b~Dispatch~w~: Suspect located. Respond ~r~Code 1~w~.");

                if (Settings.HelpMessages)
                {
                    Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
                }
                else
                {
                    Settings.HelpMessages = false;
                }

                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_1_Response_Audio");

                // ensure we have a valid spawnpoint
                if (spawnpoint == default(Vector3))
                {
                    Game.LogTrivial("[JM Callouts Remastered] MovieHopping: spawnpoint invalid in OnCalloutAccepted");
                    LoggingManager.Log("MovieHopping: spawnpoint invalid in OnCalloutAccepted");
                    Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered", "~r~Error", "Failed to spawn suspect for Movie Hopping: invalid spawn point.");
                    return false;
                }

                suspect = new Ped(spawnpoint)
                {
                    IsPersistent = true,
                    BlockPermanentEvents = true
                };

                // validate suspect
                if (suspect == null || !suspect.Exists())
                {
                    Game.LogTrivial("[JM Callouts Remastered] MovieHopping: Failed to create suspect Ped.");
                    LoggingManager.Log("MovieHopping: Failed to create suspect Ped.");
                    Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered", "~r~Error", "Failed to spawn suspect for Movie Hopping. See logs.");
                    return false;
                }

                suspectBlip = suspect.AttachBlip();
                if (suspectBlip != null)
                {
                    suspectBlip.Color = System.Drawing.Color.Blue;
                    suspectBlip.IsRouteEnabled = true;
                }
                else
                {
                    Game.LogTrivial("[JM Callouts Remastered] MovieHopping: AttachBlip returned null.");
                    LoggingManager.Log("MovieHopping: AttachBlip returned null.");
                }

                counter = 0;
                dialogKeyWasDown = false;

                if (suspect.IsMale)
                    malefemale = "Sir";
                else
                    malefemale = "Ma'am";

                return base.OnCalloutAccepted();
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JM Callouts Remastered] MovieHopping OnCalloutAccepted error: {ex.Message}");
                LoggingManager.Log($"MovieHopping OnCalloutAccepted error: {ex.Message}\n{ex.StackTrace}");
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered", "~r~Error", "An error occurred while starting the Movie Hopping callout. See logs.");
                return false;
            }
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            // Ensure suspect is valid before performing operations
            if (suspect == null || !suspect.Exists()) return;

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {
                bool isDialogDown = Game.IsKeyDown(System.Windows.Forms.Keys.Y);

                // Increment dialog only on key down edge to prevent rapid increments while holding the key
                if (isDialogDown && !dialogKeyWasDown)
                {
                    // Show next dialog line if available
                    if (counter < DialogLines.Length)
                    {
                        // Some player lines include the gendered term
                        string line = string.Format(DialogLines[counter], malefemale);
                        if (counter == 0)
                        {
                            JMCommonLib.TurnPedToPlayer(suspect);
                        }
                        Game.DisplaySubtitle(line);
                        counter++;

                        // If we've just shown the last scripted line, end the conversation
                        if (counter == DialogLines.Length)
                        {
                            Game.DisplaySubtitle("Conversation Ended!");
                            suspect.Tasks.ReactAndFlee(suspect);
                        }
                    }
                }

                dialogKeyWasDown = isDialogDown;
            }

            if (MainPlayer.IsDead)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }

            if(Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }
        }

        public override void End()
        {
            base.End();

            if (suspect != null && suspect.Exists()) suspect.Dismiss();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Movie Hopping", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Suspect apprehended.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
            }
            else
            {
                Settings.MissionMessages = false;
            }


            if (Settings.EnableDebugLogging)
            {
                LoggingManager.Log("[JM Callouts Remastered Log]: Movie Hopping callout ended - Code 4.");
                Game.LogTrivial("JM Callouts Remastered - Movie Hopping is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }
    }
}
