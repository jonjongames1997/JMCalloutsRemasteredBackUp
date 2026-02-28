using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Squatters Trespassing On Abandoned Motel Property", CalloutProbability.Medium, "Reports of squatters trespassing on abandoned motel property", "Code 2", "BCSO")]

    public class SquattersTrespassingOnAbandonedMotelProperty : Callout
    {
        private Ped _Suspect1;
        private Ped _Suspect2;
        private Blip _Suspect1Blip;
        private Blip _Suspect2Blip;
        private Vector3 _Spawnpoint;
        private Vector3 _Spawnpoint2;
        private int _counter;
        private int _scenarioType; // 1 = Flee, 2 = Compliant, 3 = Aggressive, 4 = Shooting
        private bool _scenarioTriggered;

        public override bool OnBeforeCalloutDisplayed()
        {
            _Spawnpoint = new Vector3(1537.75f, 3592.10f, 38.77f);
            _Spawnpoint2 = new Vector3(1540.44f, 3592.08f, 38.77f);
            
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

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~Dispatch~w~: Suspects have been spotted. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", _Spawnpoint);

            _Suspect1 = new Ped("ig_luchadora", _Spawnpoint, 211.79f);
            _Suspect1.IsPersistent = true;
            _Suspect1.BlockPermanentEvents = true;

            _Suspect2 = new Ped("ig_imani", _Spawnpoint2, 166.86f);
            _Suspect2.IsPersistent = true;
            _Suspect2.BlockPermanentEvents = true;

            _Suspect1Blip = _Suspect1.AttachBlip();
            _Suspect1Blip.Color = System.Drawing.Color.Yellow;
            _Suspect1Blip.IsRouteEnabled = true;
            
            _Suspect2Blip = _Suspect2.AttachBlip();
            _Suspect2Blip.Color = System.Drawing.Color.Yellow;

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

            // Backup request
            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                LSPD_First_Response.Mod.API.Functions.RequestBackup(MainPlayer.Position, LSPD_First_Response.EBackupResponseType.Code2, LSPD_First_Response.EBackupUnitType.LocalUnit);
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~You~w~: Dispatch, I have a ~g~Code 2~w~ Squatters Trespassing on Abandoned Motel Property in progress. Requesting backup.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            // Check if suspects still exist
            if (!_Suspect1.Exists() || !_Suspect2.Exists())
            {
                return;
            }

            // Trigger scenario when player gets close
            if (!_scenarioTriggered && MainPlayer.DistanceTo(_Suspect1) < 10f && MainPlayer.DistanceTo(_Suspect2) < 10f)
            {
                _scenarioTriggered = true;
                _scenarioType = new Random().Next(1, 5); // Randomly select a scenario type between 1 and 4
                
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered Log]: Scenario Type selected: {_scenarioType}");
                    LoggingManager.Log($"[JM Callouts Remastered Log]: Scenario Type selected: {_scenarioType}");
                }

                ExecuteScenario();
            }
        }

        private void ExecuteScenario()
        {
            if (!_Suspect1.Exists() || !_Suspect2.Exists())
            {
                return;
            }

            switch (_scenarioType)
            {
                case 1: // Fleeing
                    _Suspect1.Tasks.ReactAndFlee(MainPlayer);
                    _Suspect2.Tasks.ReactAndFlee(MainPlayer);
                    break;

                case 2: // Compliant
                    _Suspect1.Tasks.PutHandsUp(-1, MainPlayer);
                    _Suspect2.Tasks.PutHandsUp(-1, MainPlayer);
                    break;

                case 3: // Aggressive (Melee)
                    _Suspect1.Inventory.GiveNewWeapon("WEAPON_BAT", 300, true);
                    _Suspect2.Inventory.GiveNewWeapon("WEAPON_KNIFE", 300, true);
                    _Suspect1.Tasks.FightAgainst(MainPlayer);
                    _Suspect2.Tasks.FightAgainst(MainPlayer);
                    break;

                case 4: // Aggressive (Shooting)
                    _Suspect1.Inventory.GiveNewWeapon("WEAPON_PISTOL", 30, true);
                    _Suspect2.Inventory.GiveNewWeapon("WEAPON_PISTOL", 30, true);
                    _Suspect1.Tasks.FightAgainst(MainPlayer);
                    _Suspect2.Tasks.FightAgainst(MainPlayer);
                    break;
            }
        }

        public override void End()
        {
            CleanupEntities();
            
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~You~w~: Dispatch, we are ~g~Code 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Squatters Trespassing On Abandoned Motel Property is Code 4!");
            }

            base.End();
        }

        private void CleanupEntities()
        {
            if (_Suspect1 != null && _Suspect1.Exists())
            {
                _Suspect1.IsPersistent = false;
                _Suspect1.Delete();
            }

            if (_Suspect2 != null && _Suspect2.Exists())
            {
                _Suspect2.IsPersistent = false;
                _Suspect2.Delete();
            }

            if (_Suspect1Blip != null && _Suspect1Blip.Exists())
            {
                _Suspect1Blip.Delete();
            }

            if (_Suspect2Blip != null && _Suspect2Blip.Exists())
            {
                _Suspect2Blip.Delete();
            }
        }
    }
}