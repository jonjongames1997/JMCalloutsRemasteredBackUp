using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Squatters Trespassing On Abandoned Motel Property", CalloutProbability.Medium, "Reports of squatters trespassing on abandoned motel property", "Code 2", "BCSO")]

    public class SquattersTrespassingOnAbandonedMotelProperty : Callout
    {
        private static Ped _Suspect1;
        private static Ped _Suspect2;
        private static Blip _Suspect1Blip;
        private static Blip _Suspect2Blip;
        private static Vector3 _Spawnpoint;
        private static Vector3 _Spawnpoint2;
        private static int _counter;
        private static readonly int _scenarioType; // 1 = Flee, 2 = Compliant, 3 = Aggressive
        private static string malefemale;
        private static string gender;
        private static float heading;

        public override bool OnBeforeCalloutDisplayed()
        {
            _Spawnpoint = new(1537.75f, 3592.10f, 38.77f);
            heading = 211.79f;
            _Spawnpoint2 = new(1540.44f, 3592.08f, 38.77f);
            heading = 166.86f;
            ShowCalloutAreaBlipBeforeAccepting(_Spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("CRIME_TRESPASSING_02", _Spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A citizen reporting squatters trespassing on abandoned motel property.");
            CalloutMessage = "Squatters Reported";
            CalloutPosition = _Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Squatters Trespassing On Abandoned Motel Property Callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~Dispatch~w~: Suspects have been spotted. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("UNITS_RESPOND_CODE_02_01", _Spawnpoint);

            _Suspect1 = new Ped("ig_luchadora", _Spawnpoint, heading);
            _Suspect1.IsPersistent = true;
            _Suspect1.BlockPermanentEvents = true;
            _Suspect1.IsValid();

            _Suspect2 = new Ped("ig_imani", _Spawnpoint2, heading);
            _Suspect2.IsPersistent = true;
            _Suspect2.BlockPermanentEvents = true;
            _Suspect2.IsValid();

            _Suspect1Blip = _Suspect1.AttachBlip();
            _Suspect1Blip.Color = System.Drawing.Color.Yellow;
            _Suspect1Blip.IsRouteEnabled = true;
            _Suspect2Blip = _Suspect2.AttachBlip();
            _Suspect2Blip.Color = System.Drawing.Color.Yellow;

            if (_Suspect1.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (_Suspect2.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (_Suspect1.IsMale)
                gender = "her";
            else
                gender = "him";

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (_Suspect1) _Suspect1.Delete();
            if (_Suspect2) _Suspect2.Delete();
            if (_Suspect1Blip) _Suspect1Blip.Delete();
            if (_Suspect2Blip) _Suspect2Blip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

        }
    }
}