using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CalloutInterfaceAPI;
using RAGENativeUI.Elements;
using Rage;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Person On The Highway", CalloutProbability.Medium, "A citizen's report of an individual on the freeway", "Code 2", "SAHP")]
    public class PersonOnTheHighway : Callout
    {
        private const float CalloutAreaRadius = 100f;
        private const float InteractionRange = 10f;

        private Blip _blip;
        private Ped _suspect;
        private Vector3 _spawnPoint;
        private int _dialogueStep;
        private string _salutation = "Sir";

        public override bool OnBeforeCalloutDisplayed()
        {
            var candidateLocations = new List<Vector3>
            {
                new(2865.42f, 4259.82f, 50.08f), // Route 13 near Maude's House 
                new(1707.10f, 1413.60f, 85.92f), // Route 13 going into Blaine County
                new(2440.64f, 963.54f, 87.11f), // Near the wind farm on Route 15
                new(-2721.99f, 8.95f, 15.55f), // Route 1 going into Chumash
                new(1668.16f, -946.03f, 64.91f), // Polomino Freeway
                new(1311.71f, -2292.97f, 52.39f), // ElysianFields Freeway
                new(1165.92f, 6508.53f, 20.97f), // Great Ocean Highway near Paleto Bay
                new(1500.31f, 6443.57f, 22.48f),
                new(2028.89f, 6091.67f, 48.02f),
                new(2373.62f, 5778.17f, 46.05f),
                new(2578.77f, 5191.19f, 44.72f),
                new(2673.34f, 4825.73f, 44.58f),
                new(2879.91f, 3705.77f, 52.63f),
                new(2397.75f, 2928.08f, 40.24f),
                new(1923.26f, 2495.40f, 54.73f),
                new(1827.58f, 1998.85f, 56.74f),
                new(2514.53f, 196.93f, 104.21f),
                new(2419.41f, -218.85f, 86.01f),
                new(2250.02f, -464.08f, 90.19f),
                new(1363.15f, -1082.76f, 52.49f),
                new(1060.88f, -1184.31f, 55.82f),
                new(535.26f, -1186.54f, 41.97f),
                new(-282.89f, -1193.05f, 37.08f),
                new(-455.82f, -1584.14f, 39.17f),
                new(-906.17f, -1824.35f, 35.34f),
                new(-228.77f, -2455.10f, 55.88f),
            };

            _spawnPoint = LocationChooser.ChooseNearestLocation(candidateLocations);
            ShowCalloutAreaBlipBeforeAccepting(_spawnPoint, CalloutAreaRadius);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Person_On_The_Highway_01", _spawnPoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Reports of an individual on the highway");
            CalloutMessage = "Person On The Highway Reported";
            CalloutPosition = _spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered [LOG]: Person on the highway callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~y~Person On The Highway", "~b~Dispatch~w~: The suspect has been spotted. Respond ~r~Code 2~w~.");

            if (Settings.ConsoleCommandHelp)
            {
                Game.DisplayHelp("If you are having issues with using the ~y~" + Settings.EndCall.ToString() + "~w~ key, consider using the 'EndCurrentJMCalloutsRemasteredCallout' command to end the callout.", 5000);
            }
            else
            {
                Settings.ConsoleCommandHelp = false;
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", _spawnPoint);

            CreateSuspect();

            _dialogueStep = 0;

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

            if (IsKeyDown(Keys.Subtract))
            {
                PolicingRedefined.API.TrafficControlAPI.Slow();
                PolicingRedefined.API.TrafficControlAPI.IsActive();
                PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Requesting_Code_2_Backup_Audio");
            }

            if (_suspect != null && _suspect.Exists() && MainPlayer.DistanceTo(_suspect) <= InteractionRange)
            {
                if (IsKeyDown(Keys.Y))
                {
                    _dialogueStep++;
                    HandleDialogueStep(_dialogueStep);
                }
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {
                    var bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    Settings.MissionMessages = false;
                }

                End();
                return;
            }

            if (IsKeyDown(Keys.End))
            {
                var bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("Mission Ended", "You ended the callout manually", RAGENativeUI.HudColor.Yellow, RAGENativeUI.HudColor.Black, 5000);
                End();

                LoggingManager.Log("JM Callouts Remastered [LOG]: Person On The Highway callout ended by the player.");
            }
        }

        public override void End()
        {
            CleanupEntities();

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Person On The Highway", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            PolicingRedefined.API.TrafficControlAPI.Clear();

            if (Settings.MissionMessages)
            {
                var bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("CODE 4!", "You handled the situation well!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered [LOG]: Person On The Highway is code 4!");
                LoggingManager.Log("JM Callouts Remastered [LOG]: Person On The Highway callout ended.");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            base.End();
        }

        private void CreateSuspect()
        {
            _suspect = new Ped(_spawnPoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };

            JMCommonLib.PlayPedAnimation(_suspect, "anim@amb@nightclub_island@dancers@club@", "hi_idle_b_m03", -1, AnimationFlags.Loop);

            _blip = _suspect.AttachBlip();
            _blip.Color = Color.Gold;
            _blip.IsRouteEnabled = true;

            _suspect.KeepTasks = true;
            _suspect.Inventory.GiveNewWeapon("WEAPON_UNARMED", 500, true);

            _salutation = _suspect.IsMale ? "Sir" : "Ma'am";
        }

        private void CleanupEntities()
        {
            if (_suspect != null && _suspect.Exists()) _suspect.Delete();
            if (_blip != null && _blip.Exists()) _blip.Delete();
        }

        private void HandleDialogueStep(int step)
        {
            if (_suspect == null || !_suspect.Exists()) return;

            switch (step)
            {
                case 1:
                    JMCommonLib.TurnPedToPlayer(_suspect);
                    _suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~b~Officer (You)~w~: Hey there, " + _salutation + ". What goin' on? Come talk to me real quick.");
                    break;
                case 2:
                    _suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Hi, Officer, My Uber driver kicked me out his car for no reason.");
                    break;
                case 3:
                    _suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~b~Officer (You)~w~: Why would your driver do that? What was the reason?");
                    break;
                case 4:
                    _suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: The driver is very picky on who they pick up. I find that as discrimination.");
                    break;
                case 5:
                    _suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~b~Officer (You)~w~: Ok, you didn't call a taxi? If you are being discriminated, you can contact Uber and file a complaint with them cause that's on the company. If the driver was threatening you or anything criminal, that's when we step in.");
                    break;
                case 6:
                    _suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: No I didn't call a taxi. I prefer to walk. I know it's against the law to do that but nobody will stop and help me.");
                    break;
                case 7:
                    _suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@heists@heist_corona@single_team"), "single_team_loop_boss", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~b~Officer (You)~w~: I am more than happy to call you a taxi. I don't want to put you in cuffs. Let me call you a taxi and get you home safe. I am worried for your safety,");
                    break;
                case 8:
                    _suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.Loop);
                    Game.DisplaySubtitle("~y~Suspect~w~: Thank you, officer.");
                    _suspect.Tasks.Clear();
                    break;
                case 9:
                    Game.DisplaySubtitle("~y~Suspect~w~: You got to catch me first.");
                    _suspect.Tasks.ReactAndFlee(_suspect);
                    break;
                default:
                    // No further dialogue
                    break;
            }
        }

        private static bool IsKeyDown(Keys key) => Game.IsKeyDown(key);
    }
}
