using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    // NOTE: attribute arguments must be compile-time constants, so this text cannot use Loc.Get().
    // It is the callout's registered name in Callout Interface; leave it in English.
    [CalloutInterface("[JM Callouts] Possible Prostitution", CalloutProbability.Medium, "Possible Prositution Reported", "Code 2", "LSPD")]

    public class PossibleProstitution : Callout
    {
        public static string[] pedList = { "s_f_y_hooker_01", "s_f_y_hooker_02", "s_f_y_hooker_03", "ig_amandatownley", "g_f_y_ballas_01", "s_f_y_bartender_01", "a_f_m_beach_01", "ig_maryann", "ig_molly", "a_f_y_rurmeth_01", "a_f_y_eastsa_03", "mp_f_misty_01", "s_f_y_baywatch_01", "a_f_y_beach_01", "a_f_m_bevhills_01", "a_f_y_bevhills_01", "a_f_y_bevhills_02", "a_f_y_bevhills_03", "a_f_y_bevhills_04", "a_f_y_genhot_01" };
        private static Ped Suspect;
        private static Blip SuspectBlip;
        private static Vector3 Spawnpoint;
        private static int counter;
        private static readonly string malefemale;
        private static bool trafficRedirected = false;

        // ---- Localization helpers (keys live in Localization/<lang>.ini) ----
        private const string DialogPrefix = "dialog.PossibleProstitution.";

        // Wraps a dialogue line with the speaker label, e.g. "~b~Player~w~: <line>"
        private static string PlayerSays(int line)
        {
            return Loc.Get("common.say.player", Loc.Get(DialogPrefix + line));
        }

        private static string SuspectSays(int line)
        {
            return Loc.Get("common.say.suspect", Loc.Get(DialogPrefix + line));
        }

        public override bool OnBeforeCalloutDisplayed()
        {
            Spawnpoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(500f));
            ShowCalloutAreaBlipBeforeAccepting(Spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Possible_Prostitution_01", Spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, Loc.Get("callout.PossibleProstitution.ciMessage"));
            CalloutMessage = Loc.Get("callout.PossibleProstitution.calloutMessage");
            CalloutPosition = Spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: Possible Prostitution callout accepted!");
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", Loc.Get("common.notificationTitle"), Loc.Get("callout.PossibleProstitution.notificationSubtitle"), Loc.Get("common.dispatch.suspectSpottedCode2"));

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Respond_Code_2_Audio", Spawnpoint);

            Suspect = new Ped(pedList[new Random().Next((int)pedList.Length)], Spawnpoint, 0f);
            Suspect.IsPersistent = true;
            Suspect.BlockPermanentEvents = true;

            SuspectBlip = Suspect.AttachBlip();
            SuspectBlip.Color = System.Drawing.Color.Yellow;
            SuspectBlip.IsRouteEnabled = true;

            JMCommonLib.PlayPedAnimation(Suspect, "switch@michael@prostitute", "base_hooker", -1f, AnimationFlags.Loop);

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (Suspect != null && Suspect.Exists()) Suspect.Delete();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Subtract))
            {
                PolicingRedefined.API.BackupDispatchAPI.RequestFemaleCode2Backup();
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Request_Backup_Audio_01");
                LoggingManager.Log("JMCallouts Remastered: Possible Prostitution - Backup Requested.");
            }

            if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
            {
                counter++;
                try
                {
                    if (counter == 1)
                    {
                        JMCommonLib.TurnPedToPlayer(Suspect);
                        if (Settings.isSubtitlesEnabled)
                        {
                            Game.DisplaySubtitle(PlayerSays(1));
                        }
                    }

                    if (counter == 2)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);

                        if (Settings.isSubtitlesEnabled)
                        {
                            Game.DisplaySubtitle(SuspectSays(2));
                        }
                    }

                    if (counter == 3)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);

                        if (Settings.isSubtitlesEnabled)
                        {
                            Game.DisplaySubtitle(PlayerSays(3));
                        }
                    }

                    if (counter == 4)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                        if (Settings.isSubtitlesEnabled)
                        {
                            Game.DisplaySubtitle(SuspectSays(4));
                        }
                    }

                    if (counter == 5)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);
                        if (Settings.isSubtitlesEnabled)
                        {
                            Game.DisplaySubtitle(PlayerSays(5));
                        }
                    }

                    if (counter == 6)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);

                        if (Settings.isSubtitlesEnabled)
                        {
                            Game.DisplaySubtitle(SuspectSays(6));
                        }
                    }

                    if (counter == 7)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("rcmjosh1"), "idle", 1f, AnimationFlags.Loop);

                        if (Settings.isSubtitlesEnabled)
                        {
                            Game.DisplaySubtitle(PlayerSays(7));
                        }
                    }
                    if (counter == 8)
                    {
                        Suspect.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@hangout@ped_female@stand_withdrink@01a@idles_convo"), "idle_d", -1f, AnimationFlags.Loop);
                        if (Settings.isSubtitlesEnabled)
                        {
                            Game.DisplaySubtitle(SuspectSays(8));
                        }
                    }
                    if (counter == 9)
                    {
                        Suspect.Tasks.FightAgainst(MainPlayer);
                        Suspect.Inventory.GiveNewWeapon("WEAPON_KNIFE", 500, true);
                        Suspect.Armor = 1500;
                        MainPlayer.Armor = 1500;
                    }
                }
                catch
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Possible Prostitution callout - Error during dialog interaction.");
                    LoggingManager.Log("JM Callouts Remastered: Possible Prostitution - Error during dialog interaction.");
                }

                // If suspect is standing in/near the road and causing traffic to slow, request traffic redirection via PolicingRedefined
                try
                {
                    if (Suspect != null && Suspect.Exists() && !trafficRedirected)
                    {
                        var all = World.GetAllVehicles();
                        foreach (var v in all)
                        {
                            try
                            {
                                if (v == null || !v.Exists()) continue;
                                float d = v.Position.DistanceTo(Suspect.Position);
                                // if a vehicle is very close to the suspect (stopped or slowed), assume obstruction
                                if (d < 6f)
                                {
                                    float speed = Math.Abs(v.Speed);
                                    // consider it obstructing if vehicle is stopped or walking-speed (traffic backed up)
                                    if (speed < 1.5f || speed > 1.5f)
                                    {
                                        // Request traffic control slow/redirect if available
                                        try
                                        {
                                            PolicingRedefined.API.TrafficControlAPI.Slow();
                                            Game.DisplayNotification("web_jonjongames", "web_jonjongames", Loc.Get("common.notificationTitle"), Loc.Get("common.trafficControl.title"), Loc.Get("common.trafficControl.redirected"));
                                            trafficRedirected = true;
                                        }
                                        catch { }

                                        break;
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Game.LogTrivial("[JM Callouts Remastered Log]: Possible Prostitution callout error: " + ex.Message);
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", Loc.Get("common.notificationTitle"), Loc.Get("callout.PossibleProstitution.notificationSubtitle"), Loc.Get("common.error", ex.Message));
                    LoggingManager.Log("JM Callouts Remastered: Possible Prostitution - Error during dialog interaction: " + ex.Message);
                }

                if (MainPlayer.IsDead)
                {
                    if (Settings.MissionMessages)
                    {
                        BigMessageThread bigMessage = new BigMessageThread();
                        bigMessage.MessageInstance.ShowColoredShard(Loc.Get("common.missionFailed.title"), Loc.Get("common.missionFailed.subtitle"), RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    }
                    else
                    {
                        Settings.MissionMessages = false;
                    }

                    End();
                }

                if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
                {
                    End();
                }
            }
        }

        public override void End()
        {
            base.End();

            if (Suspect != null && Suspect.Exists()) Suspect.Dismiss();
            if (SuspectBlip != null && SuspectBlip.Exists()) SuspectBlip.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", Loc.Get("common.notificationTitle"), Loc.Get("callout.PossibleProstitution.notificationSubtitle"), Loc.Get("common.code4.radio"));
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard(Loc.Get("common.code4.title"), Loc.Get("common.code4.subtitle"), RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered - Possible Prostitution is Code 4!");
            }

        }

    }
}
