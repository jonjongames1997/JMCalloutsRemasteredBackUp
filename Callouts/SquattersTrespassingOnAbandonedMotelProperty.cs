using CalloutInterfaceAPI;
using System;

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

        private readonly Random _rng = new();

        private const float DetectionRadius = 10f;
        private const float CalloutAreaRadius = 100f;
        private const string Suspect1Model = "ig_luchadora";
        private const string Suspect2Model = "ig_imani";
        private const int WeaponAmmoMelee = 300;
        private const int WeaponAmmoFirearm = 30;
        private const string BlipTexture = "web_jonjongames";

        public override bool OnBeforeCalloutDisplayed()
        {
            _Spawnpoint = new Vector3(1537.75f, 3592.10f, 38.77f);
            _Spawnpoint2 = new Vector3(1540.44f, 3592.08f, 38.77f);

            ShowCalloutAreaBlipBeforeAccepting(_Spawnpoint, CalloutAreaRadius);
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

            Game.DisplayNotification(BlipTexture, BlipTexture, "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~Dispatch~w~: Suspects have been spotted. Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", _Spawnpoint);

            SpawnSuspect(ref _Suspect1, _Spawnpoint, Suspect1Model, 211.79f, out _Suspect1Blip, true);
            SpawnSuspect(ref _Suspect2, _Spawnpoint2, Suspect2Model, 166.86f, out _Suspect2Blip, false);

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

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                LSPD_First_Response.Mod.API.Functions.RequestBackup(MainPlayer.Position, LSPD_First_Response.EBackupResponseType.Code2, LSPD_First_Response.EBackupUnitType.LocalUnit);
                Game.DisplayNotification(BlipTexture, BlipTexture, "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~You~w~: Dispatch, I have a ~g~Code 2~w~ Squatters Trespassing on Abandoned Motel Property in progress. Requesting backup.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (!ExistsSafe(_Suspect1) || !ExistsSafe(_Suspect2))
            {
                End();
                return;
            }

            // Trigger scenario when player gets close
            if (!_scenarioTriggered && MainPlayer.DistanceTo(_Suspect1) < DetectionRadius && MainPlayer.DistanceTo(_Suspect2) < DetectionRadius)
            {
                _scenarioTriggered = true;
                _scenarioType = _rng.Next(1, 5); // 1..4 inclusive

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
            if (!ExistsSafe(_Suspect1) || !ExistsSafe(_Suspect2))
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
                    _Suspect1.Inventory.GiveNewWeapon("WEAPON_BAT", WeaponAmmoMelee, true);
                    _Suspect2.Inventory.GiveNewWeapon("WEAPON_KNIFE", WeaponAmmoMelee, true);
                    _Suspect1.Tasks.FightAgainst(MainPlayer);
                    _Suspect2.Tasks.FightAgainst(MainPlayer);
                    break;

                case 4: // Aggressive (Shooting)
                    _Suspect1.Inventory.GiveNewWeapon("WEAPON_PISTOL", WeaponAmmoFirearm, true);
                    _Suspect2.Inventory.GiveNewWeapon("WEAPON_PISTOL", WeaponAmmoFirearm, true);
                    _Suspect1.Tasks.FightAgainst(MainPlayer);
                    _Suspect2.Tasks.FightAgainst(MainPlayer);
                    break;

                default:
                    // Unknown scenario: default to compliant to avoid surprises
                    _Suspect1.Tasks.PutHandsUp(-1, MainPlayer);
                    _Suspect2.Tasks.PutHandsUp(-1, MainPlayer);
                    break;
            }
        }

        public override void End()
        {
            CleanupEntities();

            Game.DisplayNotification(BlipTexture, BlipTexture, "~w~JM Callouts Remastered", "~w~Squatters Trespassing On Abandoned Motel Property", "~b~You~w~: Dispatch, we are ~g~Code 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Squatters Trespassing On Abandoned Motel Property is Code 4!");
            }

            base.End();
        }

        private void SpawnSuspect(ref Ped suspect, Vector3 position, string modelName, float heading, out Blip blip, bool enableRoute)
        {
            blip = null;

            try
            {
                suspect = new Ped(modelName, position, heading);
                suspect.IsPersistent = true;
                suspect.BlockPermanentEvents = true;

                blip = suspect.AttachBlip();
                blip.Color = System.Drawing.Color.Yellow;

                if (enableRoute)
                {
                    blip.IsRouteEnabled = true;
                }
            }
            catch (Exception ex)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered] Failed to spawn suspect {modelName}: {ex}");
                }

                if (suspect != null && suspect.Exists())
                {
                    suspect.IsPersistent = false;
                    suspect.Delete();
                    suspect = null;
                }

                if (blip != null && blip.Exists())
                {
                    blip.Delete();
                    blip = null;
                }
            }
        }

        private static bool ExistsSafe(Ped ped)
        {
            return ped != null && ped.Exists();
        }

        private void CleanupEntities()
        {
            if (_Suspect1 != null && _Suspect1.Exists())
            {
                _Suspect1.IsPersistent = false;
                _Suspect1.Delete();
                _Suspect1 = null;
            }

            if (_Suspect2 != null && _Suspect2.Exists())
            {
                _Suspect2.IsPersistent = false;
                _Suspect2.Delete();
                _Suspect2 = null;
            }

            if (_Suspect1Blip != null && _Suspect1Blip.Exists())
            {
                _Suspect1Blip.Delete();
                _Suspect1Blip = null;
            }

            if (_Suspect2Blip != null && _Suspect2Blip.Exists())
            {
                _Suspect2Blip.Delete();
                _Suspect2Blip = null;
            }
        }
    }
}