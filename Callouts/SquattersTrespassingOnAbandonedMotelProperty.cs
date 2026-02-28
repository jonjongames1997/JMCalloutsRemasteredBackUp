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
        private static int _scenarioType; // 1 = Flee, 2 = Compliant, 3 = Aggressive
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
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Trespassing_SandyShores_Motel_Crime", _Spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A citizen reporting squatters trespassing on abandoned motel property.");
            CalloutMessage = "Squatters Reported";
            CalloutPosition = _Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Squatters Trespassing On Abandoned Motel Property Callout accepted!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~Dispatch~w~: Suspects have been spotted. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", _Spawnpoint);

            _Suspect1 = new Ped("ig_luchadora", _Spawnpoint, heading);
            _Suspect1.IsPersistent = true;
            _Suspect1.BlockPermanentEvents = true;
            _Suspect1.IsValid();
            _Suspect1.Exists();

            _Suspect2 = new Ped("ig_imani", _Spawnpoint2, heading);
            _Suspect2.IsPersistent = true;
            _Suspect2.BlockPermanentEvents = true;
            _Suspect2.IsValid();
            _Suspect2.Exists();

            _Suspect1Blip = _Suspect1.AttachBlip();
            _Suspect1Blip.Color = System.Drawing.Color.Yellow;
            _Suspect1Blip.IsRouteEnabled = true;
            _Suspect2Blip = _Suspect2.AttachBlip();
            _Suspect2Blip.Color = System.Drawing.Color.Yellow;
            _Suspect2Blip.Exists();
            _Suspect1Blip.Exists();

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
            if (_Suspect1 != null && _Suspect1.Exists()) _Suspect1.Delete();
            if (_Suspect2 != null && _Suspect2.Exists()) _Suspect2.Delete();
            if (_Suspect1Blip != null && _Suspect1Blip.Exists()) _Suspect1Blip.Delete();
            if (_Suspect2Blip != null && _Suspect2Blip.Exists()) _Suspect2Blip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                LSPD_First_Response.Mod.API.Functions.RequestBackup(MainPlayer.Position, LSPD_First_Response.EBackupResponseType.Code2, LSPD_First_Response.EBackupUnitType.LocalUnit);
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~You~w~: Dispatch, I have a ~g~Code 2~w~ Squatters Trespassing on Abandoned Motel Property in progress. Requesting backup.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (MainPlayer.DistanceTo(_Suspect1) < 10f && MainPlayer.DistanceTo(_Suspect2) < 10f && _counter == 0)
            {
                _counter++;
                _scenarioType = new Random().Next(1, 5); // Randomly select a scenario type between 1 and 4
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered Log]: Scenario Type selected: {_scenarioType}");
                    LoggingManager.Log($"[JM Callouts Remastered Log]: Scenario Type selected: {_scenarioType}");
                }
                else
                {
                    Settings.EnableDebugLogging = false;
                }
            }

            switch (_scenarioType)
            {
                case 1: // Fleeing
                    if (!_Suspect1.IsRunning || !_Suspect2.IsRunning)
                    {
                        _Suspect1.Tasks.ReactAndFlee(MainPlayer);
                        _Suspect2.Tasks.ReactAndFlee(MainPlayer);
                    }
                    break;
                case 2: // Compliant
                    if (!_Suspect1.IsCuffed || !_Suspect2.IsCuffed)
                    {
                        _Suspect1.Tasks.PutHandsUp(-1, MainPlayer);
                        _Suspect2.Tasks.PutHandsUp(-1, MainPlayer);
                    }
                    break;
                case 3: // Aggressive
                    if (!_Suspect1.IsInCombat || !_Suspect2.IsInCombat)
                    {
                        _Suspect1.Tasks.FightAgainst(MainPlayer);
                        _Suspect2.Tasks.FightAgainst(MainPlayer);
                        _Suspect2.Inventory.GiveNewWeapon("WEAPON_KNIFE", 300, true);
                        _Suspect1.Inventory.GiveNewWeapon("WEAPON_BAT", 300, true);
                    }
                    break;
                case 4: // Shooting
                    if (!_Suspect1.IsInCombat || !_Suspect2.IsInCombat)
                    {
                        _Suspect1.Inventory.GiveNewWeapon("WEAPON_PISTOL", 30, true);
                        _Suspect2.Inventory.GiveNewWeapon("WEAPON_PISTOL", 30, true);
                        _Suspect1.Tasks.FightAgainst(MainPlayer);
                        _Suspect2.Tasks.FightAgainst(MainPlayer);
                    }
                    break;
            }
        }

        public override void End()
        {
            if (_Suspect1 != null && _Suspect1.Exists()) _Suspect1.Delete();
            if (_Suspect2 != null && _Suspect2.Exists()) _Suspect2.Delete();
            if (_Suspect1Blip != null && _Suspect1Blip.Exists()) _Suspect1Blip.Delete();
            if (_Suspect2Blip != null && _Suspect2Blip.Exists()) _Suspect2Blip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~You~w~: Dispatch, we are ~g~Code 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Squatters Trespassing On Abandoned Motel Property is Code 4!");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            base.End();
        }
    }
}