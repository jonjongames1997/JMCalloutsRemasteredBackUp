using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Intoxicated Individual", CalloutProbability.Medium, "An individual causing a scene possibly drunk or high", "Code 2", "LSPD")]


    public class IntoxicatedIndividual : Callout
    {

        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnnpoint;
        private static int counter;
        private static string malefemale;

        public override bool OnBeforeCalloutDisplayed()
        {
            Spawnnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(200f));
            ShowCalloutAreaBlipBeforeAccepting(Spawnnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Intoxicated_Individual_Crime", Spawnnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "An individual being drunk");
            CalloutMessage = "Intoxicated Individual Reported";
            CalloutPosition = Spawnnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Intoxicated Individual callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Intoxicated Individual", "~b~Dispatch~w~: Suspect located. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            Suspect = new Ped(Spawnnpoint);
            Suspect.IsPersistent = true;
            Suspect.BlockPermanentEvents = true;
            Suspect.IsValid();
            Suspect.Exists();

            PolicingRedefined.API.PedAPI.SetPedDrunk(Suspect, EDrunkLevel.VeryDrunk, true);

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.Red;
            SuspectBlip.Alpha = 0.8f;
            SuspectBlip.IsRouteEnabled = true;
            SuspectBlip.Exists();

            if (Suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (Suspect != null && Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Intoxicated Individual", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (MainPlayer.DistanceTo(Suspect) <= 10f)
            {

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;
                    try
                    {
                        if (counter == 1)
                        {
                            JMCommonLib.TurnPedToPlayer(Suspect);
                            Game.DisplaySubtitle("~b~Player~w~: Good Afternoon " + malefemale + ", How are you today?");
                        }
                        if (counter == 2)
                        {
                            Game.DisplaySubtitle("~y~Suspect~w~: I'm fine, Officer. What's the problem?");
                        }
                        if (counter == 3)
                        {
                            Game.DisplaySubtitle("~b~Player~w~: We've gotten reports that you are intoxicated. Did you have anything to drink today?");
                        }
                        if (counter == 4)
                        {
                            Game.DisplaySubtitle("~y~Suspect~w~: I'm not **hiccup* drunk. I'm fine.");
                        }
                        if (counter == 5)
                        {
                            Game.DisplaySubtitle("~b~Player~w~: Let me give you a sobriety test to make sure you're not under the influence of alcohol or drugs.");
                        }
                        if (counter == 6)
                        {
                            Game.DisplaySubtitle("~y~Suspect~w~: whatever, *burp* bro.");
                        }
                        if (counter == 7)
                        {
                            Game.DisplaySubtitle("Conversation has ended!");
                            Suspect.Tasks.ReactAndFlee(Suspect);
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggingManager.Log("JMCallouts [LOG]: ERROR found: " + ex.StackTrace);
                        LoggingManager.Log("JMCallouts [LOG]: ERROR found: " + ex.Message);
                    }
                }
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
        }

        public override void End()
        {
            if (Suspect != null && Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Intoxicated Individual", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "The scene is now under control.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Intoxicated Individual is Code 4!");
            }

            base.End();
        }
    }
}
