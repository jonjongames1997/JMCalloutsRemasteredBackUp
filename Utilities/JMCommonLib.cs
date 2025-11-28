using LSPD_First_Response.Mod.API;
using Rage;
using JMCalloutsRemastered.Utilities;
using Rage.Native;
using PolicingRedefined.API;
using JMCalloutsRemastered.Stuff;
using RAGENativeUI.Elements;
using System.Collections.Generic;
using System.Windows.Forms;
using System;

namespace JMCalloutsRemastered.Utilities
{
    internal static class JMCommonLib
    {
        // Safe entity helpers
        internal static void SafeDismiss(Ped ped)
        {
            try
            {
                if (ped) ped.Dismiss();
            }
            catch { }
        }

        internal static void SafeDelete(Ped ped)
        {
            try
            {
                if (ped) ped.Delete();
            }
            catch { }
        }

        internal static void SafeDelete(Blip blip)
        {
            try
            {
                if (blip) blip.Delete();
            }
            catch { }
        }

        internal static void SafeDelete(Vehicle vehicle)
        {
            try
            {
                if (vehicle) vehicle.Delete();
            }
            catch { }
        }

        // Requests a Code2 backup using PolicingRedefined if available, otherwise falls back to a generic audio/notification.
        internal static void RequestCode2Backup(Vector3? position = null, bool requestFemale = false)
        {
            try
            {
                if (Main.PolicingRedefined)
                {
                    if (position.HasValue)
                        PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup(position.Value);
                    else
                        PolicingRedefined.API.BackupDispatchAPI.RequestCode2Backup();

                    if (requestFemale)
                        PolicingRedefined.API.BackupDispatchAPI.RequestFemaleCode2Backup();
                }
                else
                {
                    // Fallback behaviour: play a generic backup audio and show notification
                    if (position.HasValue)
                        LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Backup_Audio", position.Value);
                    else
                        LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Backup_Audio");

                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Backup", "~b~You~w~: Dispatch, I need an additional unit to my location.");
                }
            }
            catch (Exception ex)
            {
                LoggingManager.Log("JMCommon.RequestCode2Backup error: " + ex.Message, LoggingManager.LogLevel.Error);
            }
        }

        // Displays the mission failed big message if enabled in settings
        internal static void ShowMissionFailed()
        {
            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black,5000);
            }
        }

        // Displays a Code4 big message if enabled in settings
        internal static void ShowCode4(string title = "CODE 4", string subtitle = "Situation under control!")
        {
            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();
                bigMessage.MessageInstance.ShowColoredShard(title, subtitle, RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black,5000);
            }
        }

        // Safely play scanner audio (position-aware) without throwing if audio is missing
        internal static void PlayScannerAudioIfAvailable(string audioName, Vector3? position = null)
        {
            try
            {
                if (position.HasValue)
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition(audioName, position.Value);
                else
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio(audioName);
            }
            catch { }
        }

        // ---------------- Dialog Helpers ----------------

        internal struct DialogLine(string speaker, string text, string animDict = null, string animName = null, AnimationFlags flags = AnimationFlags.None)
        {
            public string Speaker { get; set; } = speaker;
            public string Text { get; set; } = text;
            public string AnimationDictionary { get; set; } = animDict;
            public string AnimationName { get; set; } = animName;
            public AnimationFlags AnimFlags { get; set; } = flags;
        }

        // Turns a ped to face the local player safely
        internal static void TurnPedToPlayer(Ped ped)
        {
            try
            {
                if (ped && Game.LocalPlayer != null && Game.LocalPlayer.Character != null)
                {
                    NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(ped, Game.LocalPlayer.Character, -1);
                }
            }
            catch { }
        }

        // Plays an animation on a ped safely
        internal static void PlayPedAnimation(Ped ped, string animDict, string animName, float speed = -1f, AnimationFlags flags = AnimationFlags.None)
        {
            try
            {
                if (ped == null || string.IsNullOrEmpty(animDict) || string.IsNullOrEmpty(animName)) return;
                ped.Tasks.PlayAnimation(new AnimationDictionary(animDict), animName, speed, flags);
            }
            catch { }
        }

        // Displays a single dialog line (turns ped, plays animation, shows subtitle)
        internal static void DisplayDialogLine(DialogLine line, Ped ped = null)
        {
            try
            {
                if (ped != null)
                {
                    TurnPedToPlayer(ped);
                    if (!string.IsNullOrEmpty(line.AnimationDictionary) && !string.IsNullOrEmpty(line.AnimationName))
                    {
                        PlayPedAnimation(ped, line.AnimationDictionary, line.AnimationName, -1f, line.AnimFlags);
                    }
                }

                if (!string.IsNullOrEmpty(line.Speaker))
                {
                    Game.DisplaySubtitle($"~b~{line.Speaker}~w~: {line.Text}");
                }
                else
                {
                    Game.DisplaySubtitle(line.Text);
                }
            }
            catch { }
        }

        // Advances a dialog sequence when the configured key is pressed.
        // Returns true when the conversation has finished and no more lines remain.
        internal static bool AdvanceDialog(ref int counter, List<DialogLine> lines, Ped ped = null, Keys advanceKey = Keys.Y)
        {
            if (lines == null || lines.Count ==0) return true;

            try
            {
                if (Game.IsKeyDown(advanceKey))
                {
                    counter++;
                    int idx = counter -1;

                    if (idx < lines.Count)
                    {
                        DisplayDialogLine(lines[idx], ped);
                        return false; // conversation ongoing
                    }
                    else
                    {
                        return true; // conversation finished
                    }
                }
            }
            catch { }

            return false;
        }

        // Convenience overload to create a dialog from simple string list
        internal static List<DialogLine> CreateDialogFromLines(string speaker, params string[] lines)
        {
            var list = new List<DialogLine>();
            foreach (var l in lines)
            {
                list.Add(new DialogLine(speaker, l));
            }
            return list;
        }

        // ---------------- Async Helpers ----------------
        // Run CPU or IO-bound work off the game's fibers to avoid frame stalls
        internal static void RunBackground(Action action)
        {
            if (action == null) return;
            try
            {
                System.Threading.Tasks.Task.Run(() =>
                {
                    try { action(); } catch { }
                });
            }
            catch { }
        }

        // Run a delayed action without sleeping a GameFiber. The delayed wait runs on a threadpool Task;
        // the provided callback is invoked on a short-lived GameFiber so it can safely call game APIs.
        internal static async void RunDelayedOnMain(int millisecondsDelay, Action callback)
        {
            if (callback == null) return;
            try
            {
                await System.Threading.Tasks.Task.Delay(millisecondsDelay).ConfigureAwait(false);
                try
                {
                    GameFiber.StartNew(() =>
                    {
                        try { callback(); } catch { }
                    });
                }
                catch { /* fallback: try invoking directly if GameFiber unavailable */
                    try { callback(); } catch { }
                }
            }
            catch { }
        }
    }
}
