using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Dead Body", CalloutProbability.Medium, "Reports of a dead body", "Code 3", "LSPD")]

    public class DeadBody : Callout
    {
        private static Ped deadBody;
        private static Blip deadBlip;
        private static Vector3 spawnpoint;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(100f));
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Reports of a deceased body found.");  
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Dead_Body_Audio", spawnpoint);
            CalloutMessage = "Dead Body Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered Log: Dead body callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~y~Dead Body", "~b~Dispatch~w~: The dead body has been spotted! Respond ~r~Code 3~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("UNITS_RESPOND_CODE_02_01", spawnpoint);


            deadBody = new Ped(spawnpoint);
            deadBody.IsPersistent = true;
            deadBody.BlockPermanentEvents = true;
            deadBody.Kill();
            deadBody.IsValid();
            deadBody.Exists();

            NativeFunction.Natives.APPLY_PED_DAMAGE_PACK(deadBody, "BigHitByVehicle", 1f, 1f);

            deadBlip = deadBody.AttachBlip();
            deadBlip.Color = System.Drawing.Color.Yellow;
            deadBlip.IsRouteEnabled = true;
            deadBlip.Alpha = 0.8f;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (deadBody.Exists()) deadBody.Delete();
            if (deadBlip.Exists()) deadBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Divide))
            {
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~y~Dead Body", "~b~Dispatch~w~: Coroner is on the way to pick up the deceased body.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallotus_DeadBody_Callout_Audio_3");
                PolicingRedefined.API.BackupDispatchAPI.RequestCoronerBackup();
            }

            if (deadBody.DistanceTo(MainPlayer) < 10f)
            {
                if (Settings.HelpMessages)
                {
                    Game.DisplayHelp("Call EMS to attempt CPR or Call a Coroner to pick up the deceased body.");
                }
                else
                {
                    Settings.HelpMessages = false;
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

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Nice work, Officer!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                End();
            }

            base.Process();
        }

        public override void End()
        {
            if (deadBody.Exists()) deadBody.Dismiss();
            if (deadBlip.Exists()) deadBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Dead Body", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            
            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "The scene is now clear.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            base.End();

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered]: Dead Body is code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }
    }
}
