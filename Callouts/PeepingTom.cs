using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Peeping Tom - SFW", CalloutProbability.Medium, "A citizen's report of a peeping tom", "Code 3", "LSPD")]

    public class PeepingTom : Callout
    {

        private static Ped suspect;
        private static Blip suspectBlip;
        private static Vector3 spawnpoint;
        private static int counter;
        private static string malefemale;
        private static readonly Random rdm = new Random();
        private static readonly string[] suspectResponses = 
        {
            "Oh, shit!",
            "I didn't do anything!",
            "Please, don't arrest me!",
            "Don't taze me, I have kids!",
            "Don't shoot! I have a family."
        };

        public override bool OnBeforeCalloutDisplayed()
        {
            List<Vector3> list = new()
            {
                new(468.63f, -1779.71f, 28.69f),
                new(1691.34f, 3857.23f, 34.91f),
                new(-310.01f, 6327.21f, 32.49f),
                new(-1623.53f, -362.89f, 46.40f),
                new(-1532.85f, 27.17f, 56.82f),
                new(-1713.22f, 386.81f, 89.73f),
                new(312.86f, 468.63f, 151.27f),
                new(-162.05f, 889.77f, 233.47f),
                new(-792.48f, 181.51f, 72.84f), // Michael's House
                new(1975.41f, 3815.74f, 33.42f), // Trevor's Trailer
                new(-401.75f, 6321.55f, 28.94f), // Paleto Bay
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("SUSPICIOUS_PERSON", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A sus person peeping through a window");
            CalloutMessage = "Peeping Tom Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("JM Callouts Remastered Log: Peeping Tom callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Peeping Tom", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_3_Audio", spawnpoint);

            suspect = new Ped(spawnpoint)
            {
                IsPersistent = true,
                BlockPermanentEvents = true
            };
            suspect.IsValid();

            suspectBlip = suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.Chocolate;
            suspectBlip.IsRouteEnabled = true;

            if (suspect.IsMale)
                malefemale = "sir";
            else
                malefemale = "ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect) suspect.Delete();
            if (suspectBlip) suspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(Settings.CallBackUpUnitKey))
            {
                LSPD_First_Response.Mod.API.Functions.RequestBackup(MainPlayer.Position, LSPD_First_Response.EBackupResponseType.Code2, LSPD_First_Response.EBackupUnitType.LocalUnit);
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Peeping Tom", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");
            }

            if (MainPlayer.DistanceTo(suspect) <= 10f)
            {

                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    int scenarioType = rdm.Next(0, 4); // 0: compliant, 1: drunk, 2: flees 3: aggressive

                    switch (scenarioType)
                    {
                        case 0:
                            suspect.Tasks.StandStill(-1);
                            suspect.Tasks.PutHandsUp(500, MainPlayer);
                            string response = suspectResponses[rdm.Next(suspectResponses.Length)];
                            Game.DisplaySubtitle($"~y~Suspect~w~: {response}");
                            break;
                        case 1:
                            suspect.Tasks.PlayAnimation(new AnimationDictionary("missarmenian2"), "standing_idle_loop_drunk", -1f, AnimationFlags.Loop);
                            PolicingRedefined.API.PedAPI.GetPedBAC(suspect);
                            PolicingRedefined.API.PedAPI.IsPedHigh(suspect);
                            break;
                        case 2:
                            suspect.Tasks.ReactAndFlee(MainPlayer);
                            break;
                        case 3:
                            suspect.Tasks.FightAgainst(MainPlayer);
                            suspect.Inventory.GiveNewWeapon("WEAPON_STUNGUN", 40, true);
                            break;
                    }
                }
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                bool missionMessages = Settings.MissionMessages;
                if (missionMessages == true)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    LoggingManager.Log("JMCallouts [LOG]: Peeping Tom - Mission Failed Message Disabled");
                    return;
                }

                End();
            }
        }

        public override void End()
        {
            if (suspect) suspect.Dismiss();
            if (suspectBlip) suspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Peeping Tom", "~b~You~w~: Dispatch, We are ~g~CODE 4~w~! Show me back 10-8!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            base.End();

            bool missionMessages = Settings.MissionMessages;
            if (missionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE 4", "Suspect has been dealt with.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                LoggingManager.Log("JMCallouts [LOG]: Peeping Tom - Mission Complete Message Disabled");
                return;
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[LOG]: JM Callouts Remastered - Peeping Tom is Code 4!");
                LoggingManager.Log("JMCallouts [LOG]: Peeping Tom - Code 4");
            }
            else
            {
                LoggingManager.Log("JMCallouts [LOG]: Peeping Tom - Debug Logging Disabled");
                return;
            }
        }

    }
}
