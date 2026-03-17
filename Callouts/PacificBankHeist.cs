using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Pacific Bank Heist", CalloutProbability.Medium, "Armed robbery in progress at a bank", "Code 3", "LSPD")]
    public class PacificBankHeist : Callout
    {
        // Spawn / scenario objects
        private static Vector3 spawnPoint;
        private static Vehicle getawayVehicle;
        private static Ped[] suspects = new Ped[3];
        private static Ped[] hostages = new Ped[2];
        private static Blip[] suspectBlips = new Blip[3];
        private static Blip[] hostageBlips = new Blip[2];
        private static Blip vehicleBlip;
        private static LHandle pursuit;
        private static bool pursuitCreated = false;
        private static int dialogCounter = 0;

        public override bool OnBeforeCalloutDisplayed()
        {
            // Pick a street near the player (keeps the callout flexible across maps)
            spawnPoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(800f));
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, 150f);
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

            // Spawn getaway vehicle
            string[] vehiclePool = new string[] { "stockade", "villager", "gburrito" };
            getawayVehicle = new Vehicle(vehiclePool[new Random().Next(vehiclePool.Length)], spawnPoint);
            getawayVehicle.IsPersistent = true;
            try { getawayVehicle.IsStolen = true; } catch { }
            getawayVehicle.FuelTankHealth = 100f;

            // Spawn suspects and equip weapons
            for (int i = 0; i < suspects.Length; i++)
            {
                suspects[i] = new Ped(spawnPoint.Around(2f));
                suspects[i].IsPersistent = true;
                suspects[i].BlockPermanentEvents = true;
                suspects[i].Inventory.GiveNewWeapon(i == 0 ? "WEAPON_ASSAULTRIFLE" : "WEAPON_CARBINERIFLE", 9999, true);
                suspects[i].WarpIntoVehicle(getawayVehicle, i == 0 ? -1 : (i == 1 ? 0 : 1));
                suspectBlips[i] = suspects[i].AttachBlip();
                suspectBlips[i].Color = System.Drawing.Color.Red;
            }

            // Spawn hostages inside bank (cowering)
            for (int h = 0; h < hostages.Length; h++)
            {
                hostages[h] = new Ped(spawnPoint.Around(1.5f));
                hostages[h].IsPersistent = true;
                hostages[h].BlockPermanentEvents = true;
                hostages[h].Tasks.Cower(-1);
                hostageBlips[h] = hostages[h].AttachBlip();
                hostageBlips[h].Color = System.Drawing.Color.Yellow;
            }

            vehicleBlip = getawayVehicle.AttachBlip();
            vehicleBlip.Color = System.Drawing.Color.Purple;
            vehicleBlip.IsRouteEnabled = true;

            // Create pursuit and add suspects
            pursuit = LSPD_First_Response.Mod.API.Functions.CreatePursuit();
            foreach (var s in suspects)
            {
                LSPD_First_Response.Mod.API.Functions.AddPedToPursuit(pursuit, s);
            }
            LSPD_First_Response.Mod.API.Functions.SetPursuitIsActiveForPlayer(pursuit, true);
            pursuitCreated = true;

            dialogCounter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            Cleanup();
            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            // Keep vehicle blip route updated if vehicle exists
            if (vehicleBlip != null && vehicleBlip.Exists() && getawayVehicle != null && getawayVehicle.Exists())
            {
                vehicleBlip.IsRouteEnabled = true;
                vehicleBlip.Position = getawayVehicle.Position;
            }

            // Dialog interaction when near a hostage: press dialog key to calm and gather info
            foreach (var hostage in hostages)
            {
                if (hostage != null && hostage.Exists() && MainPlayer.DistanceTo(hostage) <= 8f)
                {
                    if (Game.IsKeyDown(Settings.Dialog))
                    {
                        dialogCounter++;
                        try
                        {
                            if (dialogCounter == 1)
                            {
                                JMCommonLib.TurnPedToPlayer(hostage);
                                Game.DisplaySubtitle("~b~You~w~: You're safe. Did they take anything else? Any injuries?");
                            }
                            else if (dialogCounter == 2)
                            {
                                Game.DisplaySubtitle("~o~Hostage~w~: They forced us into the vault... they took everything. Please hurry!");
                            }
                            else if (dialogCounter == 3)
                            {
                                Game.DisplaySubtitle("~b~You~w~: Stay down. Officers are on scene.");
                            }
                        }
                        catch (Exception ex)
                        {
                            Game.LogTrivial("[LOG]: PacificBankHeist dialog error: " + ex.Message);
                            LoggingManager.Log("[LOG]: PacificBankHeist dialog error: " + ex.Message);
                        }
                    }
                }
            }

            // End conditions: all suspects are arrested/dead or player dies or manual end
            bool anySuspectAlive = false;
            foreach (var s in suspects)
            {
                if (s != null && s.Exists() && !s.IsDead && !s.IsInjured)
                {
                    anySuspectAlive = true;
                    break;
                }
            }

            if (!anySuspectAlive)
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

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                End();
                return;
            }

            base.Process();
        }

        public override void End()
        {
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
                if (pursuitCreated)
                {
                    try { LSPD_First_Response.Mod.API.Functions.IsPursuitStillRunning(pursuit); } catch { }
                    pursuitCreated = false;
                }

                if (getawayVehicle != null && getawayVehicle.Exists()) getawayVehicle.Dismiss();

                foreach (var s in suspects)
                {
                    if (s != null && s.Exists()) s.Dismiss();
                }

                foreach (var h in hostages)
                {
                    if (h != null && h.Exists()) h.Dismiss();
                }

                if (vehicleBlip != null && vehicleBlip.Exists()) vehicleBlip.Delete();

                foreach (var b in suspectBlips)
                {
                    if (b != null && b.Exists()) b.Delete();
                }

                foreach (var hb in hostageBlips)
                {
                    if (hb != null && hb.Exists()) hb.Delete();
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[LOG]: PacificBankHeist cleanup error: " + ex.Message);
                LoggingManager.Log("[LOG]: PacificBankHeist cleanup error: " + ex.Message);
            }
        }
    }
}