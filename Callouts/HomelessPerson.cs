using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Homeless Person Loitering", CalloutProbability.Medium, "A homeless person loitering and refusing to leave", "CODE2", "LSPD")]

    public class HomelessPerson : Callout
    {

        private static Ped suspect;
        private static Blip susBlip;
        private static Vector3 spawnpoint;
        private static string malefemale;
        private static int counter;

        public override void OnCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(83.87f, -1400.55f, 29.42f),
                new(1190.65f, 2701.18f, 38.16f),
                new(-290.47f, 6266.16f, 31.49f),
                new(-35.51f, -141.44f, 57.15f),
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            // localized callout message and title
            CalloutInterfaceAPI.Functions.SendMessage(this, "Homeless person has been reported by a citizen. No further details from the caller.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_HomelessPerson_Crime", spawnpoint);
            CalloutMessage = "Homeless Person Reported";
            CalloutPosition = spawnpoint;

            base.OnCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Homeless Person Loitering callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "HomelessPerson_Title", "Dispatch_Backup_Request");


            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            suspect = new Ped(spawnpoint)
            {
               IsPersistent = true,
               BlockPermanentEvents = true
            };
            suspect.IsValid();
            if(suspect.Exists())

            suspect.Tasks.PlayAnimation(new AnimationDictionary("amb@world_human_leaning@male@wall@back@foot_up@idle_a"), "idle_a", -1f, AnimationFlags.Loop);

            susBlip = suspect.AttachBlip();
            suspect.Tasks.PutHandsUp(500, MainPlayer);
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
            if(susBlip.Exists()) susBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

        }

        public override void End()
        {
            
        }
    }
}
