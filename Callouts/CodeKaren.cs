using CalloutInterfaceAPI;
using System;
using System.Collections.Generic;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Code Karen", CalloutProbability.Medium, "An individual causing a scene", "Code 2", "LSPD")]
    public class CodeKaren : Callout
    {
        // Instance fields (avoid static state across callouts)
        private Ped _suspect;
        private Blip _suspectBlip;
        private Vector3 _spawnPoint;
        private int _dialogueIndex;

        // Dialogue/animation steps for interaction (indexing starts at 1 for clarity)
        private readonly IReadOnlyList<(AnimationDictionary AnimDict, string AnimName, string Subtitle)> _dialogueSteps
            = new List<(AnimationDictionary, string, string)>
        {
            (new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", "~b~Player~w~: Excuse me, citizen. Can I speak to you for a moment?"),
            (new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", "~y~Suspect~w~: Of course, Officer. What's going on?"),
            (new AnimationDictionary("rcmjosh1"), "idle", "~b~Player~w~: We received a call about a disturbance in this area. Can you tell me what's going on?"),
            (new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", "~y~Suspect~w~: I'm just trying to get some service here, and this place is terrible!"),
            (new AnimationDictionary("rcmjosh1"), "idle", "~b~Player~w~: Alright, well, you just need to calm down. Can I see your ID?"),
            (new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", "~y~Suspect~w~: Sure, here it is. Is that all?"),
            (new AnimationDictionary("rcmjosh1"), "idle", "~b~Player~w~: Yes, thank you. Just stand by for me, please."),
            (new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", "~y~Suspect~w~: No problem, Officer. I'll be right here")
        };

        public override bool OnBeforeCalloutDisplayed()
        {
            var list = new List<Vector3>
            {
                new(-624.7086f, -231.8441f, 38.05705f), // Vangelico Jewellery Store
                new(4.01f, 6512.48f, 31.88f), // Discount Store in Paleto Bay
                new(843.45f, -1031.66f, 28.19f), // Ammunation in Vespucci Blvd near Garment Factory
                new(1197.06f, 2709.98f, 38.22f), // Clothing Shop on Route 68
                new(2675.74f, 3283.97f, 55.24f), // 24/7 on Senora Freeway near Sandy
                new(547.30f, 2667.02f, 42.16f), // 24/7 on Route 68
                new(1730.48f, 6417.37f, 35.04f), // 24/7 on Senora Freeway near Paleto Bay
                new(-3170.14f, 1044.83f, 20.86f), // Suburban on Great Ocean Highway
                new(-2968.63f, 390.61f, 15.04f), // 24/7 on Great Ocean Highway next to Fleeca Bank
                new(-2962.58f, 482.68f, 15.70f), // Fleeca Bank on Great Ocean Highway
                new(-162.73f, -303.62f, 39.73f), // Ponsynby's in Vinewood
                new(148.06f, -1040.05f, 29.38f), // Fleeca Bank in Los Santos
                new(76.46f, -1391.67f, 29.38f),  // Clothing Shop on Innocence Blvd near Strip Club
                new(1699.80f, 4924.14f, 42.06f), // Grapeseed Gas Station
                new(1693.83f, 4821.21f, 42.06f), // Grapeseed clothing shop
                new(1791.17f, 4590.48f, 37.68f), // OCRP Postal 2018
                new(1962.04f, 3740.62f, 32.34f), // 24/7 in Sandy Shores
                new(-3242.32f, 1002.13f, 12.83f), // 24/7 in Chumash
                new(-1337.89f, -1273.98f, 4.90f), // Mask Shop in Vespucci
                new(-1272.96f, -1419.59f, 4.34f), // OCRP Postal 306
                new(-1120.70f, -1340.96f, 5.07f), // OCRP Postal 327
                new(-838.83f, -610.09f, 29.03f), // Bean Machine in Downtown KoreaTown
                new(-519.88f, -677.55f, 33.67f), // Pizza Parlor in West Koreatown
                new(1167.31f, 2708.48f, 38.16f), // Route 68
                new(1959.95f, 3743.31f, 32.34f), // Sandy Shores
                new(1706.72f, 4928.24f, 42.06f), // GrapeSeed
            };

            _spawnPoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(_spawnPoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A business employee reporting an individual causing a scene. Respond Code 2. Possibly a Karen.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Code_Karen_01", _spawnPoint);
            CalloutMessage = "Code Karen Reported";
            CalloutPosition = _spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Code Karen callout accepted!");
                LoggingManager.Log("JM Callouts Remastered Log: Code Karen callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Code Karen", "~b~Dispatch~w~: Suspect spotted. Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", _spawnPoint);

            _suspect = new Ped(_spawnPoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            _suspect.Inventory.GiveNewWeapon("WEAPON_UNARMED", 500, true);
            _suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);

            _suspectBlip = _suspect.AttachBlip();
            _suspectBlip.Color = System.Drawing.Color.Coral;
            _suspectBlip.IsRouteEnabled = true;

            _dialogueIndex = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            SafeDeleteSuspect();
            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
            }

            if (_suspect != null && _suspect.Exists() && MainPlayer.DistanceTo(_suspect) <= 10f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    _dialogueIndex++;
                    try
                    {
                        if (_dialogueIndex >= 1 && _dialogueIndex <= _dialogueSteps.Count)
                        {
                            var step = _dialogueSteps[_dialogueIndex - 1];
                            _suspect.Tasks.PlayAnimation(step.AnimDict, step.AnimName, -1f, AnimationFlags.Loop);
                            if (Settings.isSubtitlesEnabled)
                            {
                                Game.DisplaySubtitle(step.Subtitle);
                            }
                        }
                        else if (_dialogueIndex == _dialogueSteps.Count + 1)
                        {
                            // escalate to combat
                            _suspect.Tasks.FightAgainstClosestHatedTarget(100f, 1000);
                            _suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);
                            _suspect.Armor = 1500;
                            _suspect.Tasks.FightAgainst(MainPlayer);
                            MainPlayer.Armor = 1500;
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("[LOG]: Code Karen Error: " + ex.Message);
                        Game.LogTrivial("[LOG]: Code Karen Error: " + ex.StackTrace);
                        LoggingManager.Log("[LOG]: Code Karen Error: " + ex.Message);
                        LoggingManager.Log("[LOG]: Code Karen Error: " + ex.StackTrace);
                    }
                }
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {
                    var bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }

                End();
                return;
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
            {
                var bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Nice work, Officer!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                End();
            }
        }

        public override void End()
        {
            base.End();
            SafeDeleteSuspect();

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Code Karen", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                var bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect Apprehended!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Code Karen is Code 4!");
                LoggingManager.Log("JM Callouts Remastered - Code Karen is Code 4!");
            }
        }

        // Helper to safely cleanup suspect and related entities
        private void SafeDeleteSuspect()
        {
            try
            {
                if (_suspect != null && _suspect.Exists())
                {
                    // Dismiss so the engine can manage cleanup; delete if required in other contexts
                    _suspect.Dismiss();
                }

                if (_suspectBlip != null && _suspectBlip.Exists())
                {
                    _suspectBlip.Delete();
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("[LOG]: SafeDeleteSuspect Error: " + ex.Message);
                LoggingManager.Log("[LOG]: SafeDeleteSuspect Error: " + ex.Message);
            }
            finally
            {
                _suspect = null;
                _suspectBlip = null;
            }
        }
    }
}
