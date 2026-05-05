using CalloutInterfaceAPI;
using System;
using System.Linq;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Pacific Bank Heist", CalloutProbability.Medium, "Armed robbery in progress at a bank", "Code 3", "LSPD")]
    public class PacificBankHeist : Callout
    {
        // Constants
        private const int SUSPECT_COUNT = 3;
        private const int HOSTAGE_COUNT = 2;
        private const float SPAWN_RADIUS = 800f;
        private const float CALLOUT_AREA_RADIUS = 150f;
        private const float SUSPECT_SPAWN_OFFSET = 2f;
        private const float HOSTAGE_SPAWN_OFFSET = 1.5f;
        private const float DIALOG_INTERACTION_DISTANCE = 8f;

        // Spawn / scenario objects
        private Vector3 spawnPoint;
        private Vehicle getawayVehicle;
        private Ped[] suspects = new Ped[SUSPECT_COUNT];
        private Ped[] hostages = new Ped[HOSTAGE_COUNT];
        private Blip[] suspectBlips = new Blip[SUSPECT_COUNT];
        private Blip[] hostageBlips = new Blip[HOSTAGE_COUNT];
        private Blip vehicleBlip;
        private LHandle pursuit;
        private bool pursuitCreated = false;
        private int[] dialogCounterPerHostage = new int[HOSTAGE_COUNT];
        private bool[] dialogKeyPressedLastFrame = new bool[HOSTAGE_COUNT];

        // State management
        private bool isCalloutActive = false;
        private int frameCounter = 0;
        private const int BLIP_UPDATE_INTERVAL = 10;

        public override bool OnBeforeCalloutDisplayed()
        {
            // Pick a street near the player (keeps the callout flexible across maps)
            spawnPoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(SPAWN_RADIUS));
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, CALLOUT_AREA_RADIUS);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Pacific_Bank_Heist_Crime", spawnPoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Multiple 10-90s reported at location.");
            CalloutMessage = "Bank Heist Reported at Pacific Standard Bank";
            CalloutPosition = spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Pacific Bank Heist accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Pacific Bank Heist", "~b~Dispatch~w~: Multiple suspects with firearms. Respond ~r~Code 3~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If the ~y~" + Settings.EndCall.ToString() + "~w~ key fails, use 'EndCurrentJMCalloutsRemasteredCallout' to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_3_Audio");

            try
            {
                SpawnScenario();
                isCalloutActive = true;
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: PacificBankHeist setup error: " + ex.Message);
                LoggingManager.Log("[JM Callouts Remastered Log]: PacificBankHeist setup error: " + ex.Message);
                End();
                return false;
            }

            // Initialize dialog tracking
            for (int i = 0; i < HOSTAGE_COUNT; i++)
            {
                dialogCounterPerHostage[i] = 0;
                dialogKeyPressedLastFrame[i] = false;
            }

            return base.OnCalloutAccepted();
        }

        private void SpawnScenario()
        {
            // Spawn getaway vehicle
            string[] vehiclePool = new string[] { "stockade", "villager", "gburrito" };
            getawayVehicle = new Vehicle(vehiclePool[new Random().Next(vehiclePool.Length)], spawnPoint);
            if (getawayVehicle == null || !getawayVehicle.Exists())
            {
                throw new Exception("Failed to spawn getaway vehicle");
            }

            getawayVehicle.IsPersistent = true;
            try { getawayVehicle.IsStolen = true; } catch { }
            getawayVehicle.FuelTankHealth = 100f;

            // Spawn suspects and equip weapons
            for (int i = 0; i < suspects.Length; i++)
            {
                suspects[i] = new Ped(spawnPoint.Around(SUSPECT_SPAWN_OFFSET));
                if (suspects[i] != null && suspects[i].Exists())
                {
                    suspects[i].IsPersistent = true;
                    suspects[i].BlockPermanentEvents = true;
                    suspects[i].Inventory.GiveNewWeapon(i == 0 ? "WEAPON_ASSAULTRIFLE" : "WEAPON_CARBINERIFLE", 9999, true);
                    suspects[i].WarpIntoVehicle(getawayVehicle, i == 0 ? -1 : (i == 1 ? 0 : 1));
                    suspectBlips[i] = suspects[i].AttachBlip();
                    if (suspectBlips[i] != null && suspectBlips[i].Exists())
                    {
                        suspectBlips[i].Color = System.Drawing.Color.Red;
                    }
                }
            }

            // Spawn hostages inside bank (cowering)
            for (int h = 0; h < hostages.Length; h++)
            {
                hostages[h] = new Ped(spawnPoint.Around(HOSTAGE_SPAWN_OFFSET));
                if (hostages[h] != null && hostages[h].Exists())
                {
                    hostages[h].IsPersistent = true;
                    hostages[h].BlockPermanentEvents = true;
                    hostages[h].Tasks.Cower(-1);
                    hostageBlips[h] = hostages[h].AttachBlip();
                    if (hostageBlips[h] != null && hostageBlips[h].Exists())
                    {
                        hostageBlips[h].Color = System.Drawing.Color.Yellow;
                    }
                }
            }

            vehicleBlip = getawayVehicle.AttachBlip();
            if (vehicleBlip != null && vehicleBlip.Exists())
            {
                vehicleBlip.Color = System.Drawing.Color.Purple;
                vehicleBlip.IsRouteEnabled = true;
            }

            // Create pursuit and add suspects
            pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
            foreach (var s in suspects)
            {
                if (s != null && s.Exists())
                {
                    LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, s);
                }
            }
            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
            pursuitCreated = true;
        }

        public override void OnCalloutNotAccepted()
        {
            Cleanup();
            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (!isCalloutActive)
            {
                return;
            }

            frameCounter++;

            // Keep vehicle blip route updated if vehicle exists (update every 10 frames)
            if (frameCounter % BLIP_UPDATE_INTERVAL == 0 && vehicleBlip != null && vehicleBlip.Exists() && getawayVehicle != null && getawayVehicle.Exists())
            {
                vehicleBlip.IsRouteEnabled = true;
                vehicleBlip.Position = getawayVehicle.Position;
            }

            // Dialog interaction when near a hostage: press dialog key to calm and gather info
            // Only check distance every 5 frames for performance
            bool shouldCheckDistance = frameCounter % 5 == 0;
            for (int h = 0; h < hostages.Length; h++)
            {
                var hostage = hostages[h];
                if (hostage != null && hostage.Exists() && (!shouldCheckDistance || MainPlayer.DistanceTo(hostage) <= DIALOG_INTERACTION_DISTANCE))
                {
                    bool dialogKeyDown = Game.IsKeyDown(Settings.Dialog);

                    // Detect key press (not held) - only trigger once per press
                    if (dialogKeyDown && !dialogKeyPressedLastFrame[h])
                    {
                        dialogCounterPerHostage[h]++;
                        try
                        {
                            if (dialogCounterPerHostage[h] == 1)
                            {
                                JMCommonLib.TurnPedToPlayer(hostage);
                                Game.DisplaySubtitle("~b~You~w~: You're safe. Did they take anything else? Any injuries?", 5000);
                            }
                            else if (dialogCounterPerHostage[h] == 2)
                            {
                                Game.DisplaySubtitle("~o~Hostage~w~: They forced us into the vault... they took everything. Please hurry!", 5000);
                            }
                            else if (dialogCounterPerHostage[h] == 3)
                            {
                                Game.DisplaySubtitle("~b~You~w~: Stay down. Officers are on scene.", 5000);
                                dialogCounterPerHostage[h] = 3; // Cap at 3 to prevent overflow
                            }
                        }
                        catch (Exception ex)
                        {
                            Game.LogTrivial("[JM Callouts Remastered Log]: PacificBankHeist dialog error: " + ex.Message);
                            LoggingManager.Log("[JM Callouts Remastered Log]: PacificBankHeist dialog error: " + ex.Message);
                        }
                    }

                    dialogKeyPressedLastFrame[h] = dialogKeyDown;
                }
                else
                {
                    // Reset key state when player is out of range
                    dialogKeyPressedLastFrame[h] = false;
                }
            }

            // End conditions: all suspects are arrested/dead or player dies or manual end
            if (AllSuspectsNeutralized())
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "Pacific Bank Heist is Code 4!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                    NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);
                }

                End();
                return;
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }

                End();
                return;
            }

            if (Game.IsKeyDown(Settings.EndCall))
            {
                End();
                return;
            }

            base.Process();
        }

        private bool AllSuspectsNeutralized()
        {
            for (int i = 0; i < suspects.Length; i++)
            {
                var s = suspects[i];
                if (s != null && s.Exists() && !s.IsDead && !LSPD_First_Response.Mod.API.Functions.IsPedArrested(s))
                {
                    return false;
                }
            }
            return true;
        }

        public override void End()
        {
            if (!isCalloutActive)
            {
                return;
            }

            isCalloutActive = false;

            // Play Code 4 audio and notify
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Pacific Bank Heist", "~b~You~w~: Dispatch, scene is ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            Cleanup();

            base.End();

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Pacific Bank Heist ended.");
            }
        }

        private void Cleanup()
        {
            try
            {
                // Properly end pursuit
                if (pursuitCreated && pursuit != null)
                {
                    try
                    {
                        if (LSPD_First_Response.Mod.API.Functions.IsPursuitStillRunning(pursuit))
                        {
                            LSPD_First_Response.Mod.API.Functions.ForceEndPursuit(pursuit);
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("[JM Callouts Remastered Log]: PacificBankHeist pursuit cleanup error: " + ex.Message);
                    }
                    pursuitCreated = false;
                }

                if (getawayVehicle != null && getawayVehicle.Exists())
                {
                    getawayVehicle.Dismiss();
                }

                foreach (var s in suspects)
                {
                    if (s != null && s.Exists())
                    {
                        s.Dismiss();
                    }
                }

                foreach (var h in hostages)
                {
                    if (h != null && h.Exists())
                    {
                        h.Dismiss();
                    }
                }

                if (vehicleBlip != null && vehicleBlip.Exists())
                {
                    vehicleBlip.Delete();
                }

                foreach (var b in suspectBlips)
                {
                    if (b != null && b.Exists())
                    {
                        b.Delete();
                    }
                }

                foreach (var hb in hostageBlips)
                {
                    if (hb != null && hb.Exists())
                    {
                        hb.Delete();
                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: PacificBankHeist cleanup error: " + ex.Message);
                LoggingManager.Log("[JM Callouts Remastered Log]: PacificBankHeist cleanup error: " + ex.Message);
            }
        }
    }
}