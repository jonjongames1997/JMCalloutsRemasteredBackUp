using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Soliciting Del Perro", CalloutProbability.Medium, "Reports of Soliciting in Del Perro", "Code 2", "Del Perro PD")]

    public class SolicitingDelPerro : Callout
    {
        private static Ped suspect;
        private static Blip blip;
        private static Vector3 spawnpoint;
        private static string malefemale;
        private static int counter;

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(-1651.26f, -1007.90f, 13.02f),
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Soliciting_Del_Perro_Callout_Audio_1", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Reports of a person soliciting harassing people");
            CalloutMessage = "Solciting in Del Perro Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered Log: Reports of an individual soliciting callout accepted!");
            }
            
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Soliciting - Del Perro", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            suspect = new Ped(spawnpoint);
            suspect.BlockPermanentEvents = true;
            suspect.IsPersistent = true;
            suspect.IsValid();
            suspect.Exists();

            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);

            blip = suspect.AttachBlip();
            blip.Color = System.Drawing.Color.Aqua;
            blip.IsRouteEnabled = true;
            blip.Exists();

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
            if (blip.Exists()) blip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {

                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            JMCommonLib.TurnPedToPlayer(suspect);
                            Game.DisplaySubtitle("~b~You~w~: Excuse me, " + malefemale + ". Can you come talk to me real quick?");
                        }
                        if (counter == 2)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~r~Suspect~w~: What now, you motherfucker you, cops?");
                        }
                        if (counter == 3)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~b~You~w~: Why are you asking people for money? Panhandling is ~r~ILLEGAL~w~ in the state.");
                        }
                        if (counter == 4)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("~r~Suspect~w~: Fuck this, I'm outta here.");
                        }
                        if (counter == 5)
                        {
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", -1f, AnimationFlags.Loop);
                            Game.DisplaySubtitle("Conversation Ended!");
                        }
                        if (counter == 6)
                        {
                            Game.DisplaySubtitle("~r~Suspect~w~: So long, coppers!!");
                            suspect.Tasks.ReactAndFlee(suspect);
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("JMCallouts Remastered [LOG]: Error has occurred in Soliciting Del Perro Callout. ERROR: " + ex.Message);
                        Game.LogTrivial("JMCallouts Remastered [LOG]: Error has occurred in Soliciting Del Perro Callout. ERROR: " + ex.StackTrace);
                    }
                }

            }

            if (MainPlayer.IsDead)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                End();
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
            }
        }

        public override void End()
        {
            if (suspect.Exists()) suspect.Dismiss();
            if (blip.Exists()) blip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Soliciting - Del Perro", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            base.End();

            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("CODE 4", "All units, you can clear this call. No further assistance required.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered]: Solicitng Del Perro Pier is code 4!");
            }
        }
    }
}
