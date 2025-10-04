using CalloutInterfaceAPI;

namespace OfficerGoneRogueSWAT
{
    [CalloutInterface("[JM Callouts] Officer Gone Rogue - SWAT Standoff", CalloutProbability.High, "Officer Not Responding To Radio", "Code 2", "SWAT")]
    public class OfficerGoneRogueSWATStandoff : Callout
    {
        // Scene entities
        private static Ped rogueOfficer;
        private static Vehicle patrolCar;
        private static Ped civilian;
        private static Vehicle civilianCar;
        private static Blip sceneBlip;

        // State flags
        private static Vector3 spawnPoint;
        private static bool sceneInitialized = false;
        private static bool negotiationActive = false;
        private static bool swatCalled = false;
        private static bool standoffActive = false;
        private static bool calloutEnded = false;
        private static int negotiationTimer = 60; // seconds for negotiation pressure
        private static int negotiationRemaining;
        private static Menu negotiationMenu;
        private static GameFiber negotiationFiber;
        private static GameFiber swatFiber;

        // Voice file folder & placeholders(change names to match your files)

        private readonly string voiceDirectory = "plugins/OfficerGoneRogue/VoiceLines/";
        private readonly string vf_rogue_greeting = "rogue_greeting.wav";
        private readonly string vf_rogue_threat = "rogue_threat.wav";
        private readonly string vf_rogue_ambush = "rogue_ambush.wav";
        private readonly string vf_neg_intro = "negotiator_intro.wav";
        private readonly string vf_neg_reassure = "negotiator_reassure.wav";
        private readonly string vf_neg_stall = "negotiator_stall.wav";
        private readonly string vf_swat_call = "swat_radio_call.wav";

        // Constants
        private const int SWAT_RESPAWN_COUNT = 3;

        public override bool OnBeforeCalloutDisplayed()
        {
            // Choose spawn point ~400 units from player on street
            spawnPoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(500f));
            ShowCalloutAreaBlipBeforeAccepting(spawnPoint, 75f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("OFFICER_NEEDS_ASSISTANCE IN_OR_ON_POSITION", spawnPoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Officer requesting backup at a traffic stop.");
            CalloutMessage = "Traffic Stop Backup By Officer";
            CalloutPosition = spawnPoint;

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("ATTENTION_ALL_UNITS OFFICER_REQUIRES_ASSISTANCE IN_OR_ON_POSITION", spawnPoint);

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts] Callout accepted.");

            SetupScene();
            return base.OnCalloutAccepted();
        }

        private void SetupScene()
        {
            // Spawn patrol car & rogue officer
            patrolCar = new Vehicle("POLICE", spawnPoint);
            rogueOfficer = new Ped("S_M_Y_COP_01", patrolCar.GetOffsetPositionFront(2f), patrolCar.Heading);
            rogueOfficer.WarpIntoVehicle(patrolCar, -1);
            rogueOfficer.BlockPermanentEvents = true;
            rogueOfficer.RelationshipGroup = "COP";
            rogueOfficer.IsPersistent = true;
            rogueOfficer.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 120, true);
            rogueOfficer.Health = 200;

            // Spawn civilian & car to make traffic stop believable
            Vector3 civPos = patrolCar.GetOffsetPositionFront(10f);
            civilianCar = new Vehicle("SENTINEL", civPos);
            civilian = new Ped("A_M_Y_BUSINESS_01", civilianCar.GetOffsetPositionFront(2f), patrolCar.Heading);
            civilian.WarpIntoVehicle(civilianCar, -1);
            civilian.BlockPermanentEvents = true;
            civilian.IsPersistent = true;

            // Stationary civilian car
            civilianCar.TopSpeed = 0f;
            civilianCar.Heading = patrolCar.Heading;
            civilian.Tasks.CruiseWithVehicle(1000f);

            // Blip
            sceneBlip = rogueOfficer.AttachBlip();
            sceneBlip.Color = Color.Blue;
            sceneBlip.IsRouteEnabled = true;

            sceneInitialized = true;

            Game.DisplayNotification("Respond to the ~b~traffic stop~s~. Civilian may be in danger.");
            Game.LogTrivial("[OGR-SWAT] Scene created. Ready for approach.");
        }

        public override void Process()
        {
            base.Process();
            if (calloutEnded) return;
            if (!sceneInitialized) return;

            // If player arrives close enough and exits vehicle, start negotiation phase
            if (!negotiationActive)
            {
                float dist = Game.LocalPlayer.Character.DistanceTo(rogueOfficer);
                if (dist < 18f && !MainPlayer.IsInAnyVehicle(false))
                {
                    negotiationActive = true;
                    GameFiber.StartNew(StartNegotiationPhase);
                }
            }

            // If standoff active and rogue officer dead -> wrap up
            if (standoffActive && (rogueOfficer == null || !rogueOfficer.Exists() || rogueOfficer.IsDead))
            {
                EndCallout();
            }
        }

        private void StartNegotiationPhase()
        {
            negotiationRemaining = negotiationTimer;
            negotiationMenu = new Menu(new List<string> {
                "Talk calmly",
                "Empathize / reason",
                "Press (firm)",
                "Request SWAT/Negotiator",
                "Breach (use force)"
            });

            standoffActive = true;

            // Show initial dialogue
            Game.DisplaySubtitle("~b~You:~s~ Officer, step back from the vehicle. Let's talk.", 3500);
            GameFiber.Sleep(3500);

            // Menu loop runs until resolution
            GameFiber.StartNew(NegotiationCountdown);

            while (standoffActive && !calloutEnded)
            {
                // Render menu & process input
                negotiationMenu.Draw();

                // Input: Up/Down to navigate, Enter to select, Backspace/Escape to close
                if (Game.IsKeyDown(Keys.Up))
                {
                    negotiationMenu.Prev();
                    GameFiber.Wait(150);
                }
                if (Game.IsKeyDown(Keys.Down))
                {
                    negotiationMenu.Next();
                    GameFiber.Wait(150);
                }
                if (Game.IsKeyDown(Keys.Enter))
                {
                    int choice = negotiationMenu.CurrentIndex;
                    ProcessNegotiationChoice(choice);
                    GameFiber.Wait(400);
                }
                if (Game.IsKeyDown(Keys.Escape) || Game.IsKeyDown(Keys.Back))
                {
                    // Cancel menu — keep negotiating but close menu
                    negotiationMenu.HideOnce();
                    GameFiber.Wait(400);
                }

                GameFiber.Yield();
            }
        }

        private void NegotiationCountdown()
        {
            // The longer you take, the more chance of things going bad
            while (negotiationRemaining > 0 && standoffActive && !calloutEnded)
            {
                Game.DisplaySubtitle($"Negotiation time remaining: {negotiationRemaining}s — Use menu to choose actions.", 1000);
                GameFiber.Sleep(1000);
                negotiationRemaining--;
            }

            if (!calloutEnded && standoffActive)
            {
                // Timer expired -> escalate (may result in ambush or suicide)
                Game.DisplayNotification("Negotiation timed out — situation escalating!");
                HandleTimeoutEscalation();
            }
        }

        private void ProcessNegotiationChoice(int index)
        {
            // index corresponds to menu options in order
            switch (index)
            {
                case 0: // Talk calmly
                    TalkCalmly();
                    break;
                case 1: // Empathize / reason
                    Empathize();
                    break;
                case 2: // Press (firm)
                    PressFirm();
                    break;
                case 3: // Request SWAT / Negotiator
                    RequestSWAT();
                    break;
                case 4: // Breach
                    Breach();
                    break;
                default:
                    break;
            }
        }

        #region Negotiation Actions

        private void TalkCalmly()
        {
            Game.DisplaySubtitle("~b~You:~s~ I know it's tough — let us help you. Drop the weapon.", 3000);
            GameFiber.Sleep(3000);

            int roll = new Random().Next(0, 100);
            if (roll < 40)
            {
                // success -> surrender path
                SurrenderSequence();
            }
            else if (roll < 60)
            {
                // neutral -> nothing immediate, time reduced mildly
                negotiationRemaining -= 6;
                Game.DisplaySubtitle("~b~Rogue Officer:~s~ I'm not done yet. Stay back.", 2500);
            }
            else
            {
                // fails -> increase pressure risk
                negotiationRemaining -= 10;
                Game.DisplaySubtitle("~b~Rogue Officer:~s~ Don't test me.", 2500);
            }
        }

        private void Empathize()
        {
            Game.DisplaySubtitle("~b~You:~s~ We understand. Tell me what's wrong — we can work this out.", 3000);
            GameFiber.Sleep(3000);

            int roll = new Random().Next(0, 100);
            if (roll < 55)
            {
                SurrenderSequence();
            }
            else if (roll < 75)
            {
                negotiationRemaining -= 4;
                Game.DisplaySubtitle("~b~Rogue Officer:~s~ Maybe... hold on.", 2500);
            }
            else
            {
                negotiationRemaining -= 8;
                Game.DisplaySubtitle("~b~Rogue Officer:~s~ You're wasting my time!", 2500);
            }
        }

        private void PressFirm()
        {
            Game.DisplaySubtitle("~b~You:~s~ Drop the gun now or we'll move in!", 3000);
            GameFiber.Sleep(2000);

            int roll = new Random().Next(0, 100);
            if (roll < 25)
            {
                // small chance of instant surrender under pressure
                SurrenderSequence();
            }
            else if (roll < 50)
            {
                // provokes -> officer may open fire
                Game.DisplayNotification("The officer is provoked and reacts violently!");
                TriggerAmbush();
            }
            else
            {
                // neutral -> timer reduces
                negotiationRemaining -= 12;
                Game.DisplaySubtitle("~b~Rogue Officer:~s~ Not today.", 2000);
            }
        }

        private void RequestSWAT()
        {
            if (swatCalled)
            {
                Game.DisplaySubtitle("SWAT already requested — hold position.", 2500);
                return;
            }

            swatCalled = true;
            Game.DisplaySubtitle("SWAT / Negotiator requested. ETA ~15s.", 3000);
            GameFiber.Sleep(1000);
            SpawnSWATTeam();
        }

        private void Breach()
        {
            // Player ordered to breach — triggers forced breach sequence
            Game.DisplaySubtitle("Breach ordered. Move in!", 2500);
            GameFiber.Sleep(1000);
            PerformBreach();
        }

        #endregion

        #region Outcomes & Support

        private void SurrenderSequence()
        {
            negotiationRemaining = 0;
            standoffActive = false;
            negotiationActive = false;

            Game.DisplaySubtitle("~g~Rogue Officer:~s~ ...Alright. I surrender.", 3500);
            GameFiber.Sleep(1500);

            // Officer puts hands up; drop weapon
            rogueOfficer.Tasks.PutHandsUp(-1, MainPlayer);
            NativeFunction.Natives.SET_CURRENT_PED_WEAPON(rogueOfficer, 0, true); // unarmed
            rogueOfficer.Inventory.EquippedWeapon.Drop();

            // Civilian freed
            civilian.Tasks.LeaveVehicle(LeaveVehicleFlags.LeaveDoorOpen);
            Game.DisplayNotification("Civilian is safe. Officer in custody.");

            // Friendly wrap up
            GameFiber.Sleep(3000);
            EndCallout();
        }

        private void TriggerAmbush()
        {
            if (!standoffActive) standoffActive = true;
            negotiationActive = false;

            // Chaos — officer draws and attacks
            Game.DisplaySubtitle("~r~The officer draws and attacks! Take cover!", 3500);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("WE_HAVE CRIME_OFFICER_DOWN IN_OR_ON_POSITION");
            rogueOfficer.BlockPermanentEvents = true;

            // Ensure officer is armed
            rogueOfficer.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 120, true);
            rogueOfficer.Tasks.LeaveVehicle(LeaveVehicleFlags.LeaveDoorOpen);
            GameFiber.Sleep(800);
            rogueOfficer.Tasks.FightAgainst(MainPlayer);

            // Civilian reacts
            civilian.BlockPermanentEvents = true;
            civilian.Tasks.TakeCoverAt(civilian.Position.Around(5f), spawnPoint, 5000, rogueOfficer);
            GameFiber.Yield();
            civilian.Tasks.Cower(-1);
            civilian.IsPersistent = true;

            // If SWAT is called, they will engage as well (spawn earlier)
            if (!swatCalled)
            {
                // small chance of backup arriving anyway
                if (new Random().Next(0, 100) < 30)
                {
                    SpawnSWATTeam();
                }
            }
        }

        private void HandleTimeoutEscalation()
        {
            // When the negotiation timer ends, highest chance to escalate
            int chance = new Random().Next(0, 100);
            if (chance < 20)
            {
                // rogue commits suicide-by-cop
                Game.DisplaySubtitle("~r~The officer appears about to shoot the hostage!", 3500);
                GameFiber.Sleep(1200);
                rogueOfficer.Tasks.FireWeaponAt(civilian, 1000, FiringPattern.BurstFirePistol);
                GameFiber.Sleep(300);
                rogueOfficer.Tasks.FireWeaponAt(MainPlayer, 5000, FiringPattern.BurstFirePistol);
                // Very quick escalation -> player forced to shoot; we treat as ambush
                TriggerAmbush();
            }
            else
            {
                // normal ambush
                TriggerAmbush();
            }
        }

        private void SpawnSWATTeam()
        {
            // Spawn a small SWAT team to assist: these are hostile to rogue officer and helpful to player
            GameFiber.StartNew(delegate
            {
                GameFiber.Sleep(1500); // short ETA
                List<Ped> swatTeam = new List<Ped>();
                for (int i = 0; i < SWAT_RESPAWN_COUNT; i++)
                {
                    Vector3 spawn = World.GetNextPositionOnStreet(rogueOfficer.Position.Around(25f));
                    Ped swat = new Ped("S_M_Y_Swat_01", spawn, 0f);
                    swat.IsPersistent = true;
                    swat.BlockPermanentEvents = true;
                    swat.Inventory.GiveNewWeapon("WEAPON_CARBINERIFLE", 200, true);
                    swat.RelationshipGroup = "SWAT";
                    // Make them friendly to player by setting relationship groups
                    NativeFunction.Natives.AddRelationshipGroup("OGR_SWAT_GROUP", out int rg);
                    RelationshipGroup.Player.SetRelationshipWith("OGR_SWAT_GROUP", Relationship.Companion);
                    swat.Tasks.FightAgainst(rogueOfficer);
                    swatTeam.Add(swat);
                }
                Game.DisplayNotification("~g~SWAT has arrived and is engaging the suspect.");
            });
        }

        private void PerformBreach()
        {
            // Simulate a breach — spawn tactical units and force a quick confrontation
            SpawnSWATTeam();
            GameFiber.Sleep(800);

            // If rogue still alive: force them to react (higher chance to commit or attack)
            if (rogueOfficer.Exists() && !rogueOfficer.IsDead)
            {
                int roll = new Random().Next(0, 100);
                if (roll < 35)
                {
                    // officer surrenders under force
                    Game.DisplaySubtitle("~g~Officer:~s~ Alright! I'm done! Don't shoot!", 3000);
                    rogueOfficer.Tasks.PutHandsUp(-1, MainPlayer);
                    rogueOfficer.Inventory.GiveNewWeapon("WEAPON_UNARMED", 0, true);
                    EndCallout();
                }
                else
                {
                    // officer fights back
                    TriggerAmbush();
                }
            }
        }

        #endregion

        private void EndCallout()
        {
            calloutEnded = true;

            try
            {
                if (sceneBlip != null && sceneBlip.Exists()) sceneBlip.Delete();
                if (rogueOfficer != null && rogueOfficer.Exists()) rogueOfficer.Dismiss();
                if (patrolCar != null && patrolCar.Exists()) patrolCar.Dismiss();
                if (civilian != null && civilian.Exists()) civilian.Dismiss();
                if (civilianCar != null && civilianCar.Exists()) civilianCar.Dismiss();
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[JM Callouts] Error cleaning up: " + ex.Message);
            }

            Game.DisplayNotification("~g~Callout Complete:~s~ Situation resolved.");
            Game.LogTrivial("[JM Callouts] Callout ended.");
            base.End();
        }

        public override void End()
        {
            if (!calloutEnded)
                EndCallout();

            base.End();
        }

        #region Simple Menu Helper Class

        // Minimal in-game menu used for selectable options.
        private class Menu
        {
            private List<string> options;
            public int CurrentIndex { get; private set; } = 0;
            private bool visible = true;
            private int hideOnceCounter = 0;

            public Menu(List<string> items)
            {
                options = items;
            }

            public void Draw()
            {
                if (!visible) return;
                // Draw top title
                Game.DisplayHelp("Negotiation Menu — Use ~y~Up/Down~s~ to move, ~y~Enter~s~ to select, ~y~Esc~s~ to close menu");
                // Draw the options as subtitles (high-level)
                for (int i = 0; i < options.Count; i++)
                {
                    string prefix = i == CurrentIndex ? "→ " : "  ";
                    string text = prefix + (i == CurrentIndex ? $"~y~{options[i]}~s~" : options[i]);
                    Game.DisplaySubtitle(text, 500);
                }

                // hideOnce handling (so close persists briefly)
                if (hideOnceCounter > 0)
                {
                    hideOnceCounter--;
                    if (hideOnceCounter == 0) visible = true;
                }
            }

            public void Prev()
            {
                CurrentIndex--;
                if (CurrentIndex < 0) CurrentIndex = options.Count - 1;
            }

            public void Next()
            {
                CurrentIndex++;
                if (CurrentIndex >= options.Count) CurrentIndex = 0;
            }

            public void HideOnce()
            {
                visible = false;
                hideOnceCounter = 20; // will re-enable after some frames
            }
        }

        #endregion
    }
}