using System;
using System.IO;
using NAudio.Wave;
using Rage;

namespace JMCalloutsRemastered.Utilities
{
    /// <summary>
    /// Manages audio playback for custom sound files using NAudio.
    /// </summary>
    public static class AudioManager
    {
        private static WaveOutEvent outputDevice;
        private static AudioFileReader audioFile;
        private static readonly object lockObject = new object();

        /// <summary>
        /// Plays a local audio file asynchronously (WAV/MP3).
        /// </summary>
        /// <param name="fileName">The name of the audio file (e.g., "alert.mp3")</param>
        /// <param name="volume">Volume level from 0.0 to 1.0 (default is 1.0)</param>
        public static void PlayAudio(string fileName, float volume = 1.0f)
        {
            try
            {
                string filePath = Path.Combine("Plugins", "LSPDFR", "JMCalloutsRemastered", "audio", fileName);

                if (!File.Exists(filePath))
                {
                    Game.LogTrivial($"[AudioManager] Audio file not found: {filePath}");
                    if (Settings.EnableDebugLogging)
                    {
                        LoggingManager.Log($"[AudioManager] Audio file not found: {filePath}");
                    }
                    return;
                }

                GameFiber.StartNew(() =>
                {
                    try
                    {
                        lock (lockObject)
                        {
                            StopAudio(); // Ensure no overlap

                            audioFile = new AudioFileReader(filePath)
                            {
                                Volume = Math.Max(0.0f, Math.Min(1.0f, volume)) // Clamp volume between 0 and 1
                            };

                            outputDevice = new WaveOutEvent();
                            outputDevice.Init(audioFile);
                            outputDevice.Play();

                            if (Settings.EnableDebugLogging)
                            {
                                Game.LogTrivial($"[AudioManager] Playing audio: {fileName}");
                                LoggingManager.Log($"[AudioManager] Playing audio: {fileName}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial($"[AudioManager] Playback error: {ex.Message}");
                        if (Settings.EnableDebugLogging)
                        {
                            LoggingManager.Log($"[AudioManager] Playback error: {ex.Message}");
                            LoggingManager.Log($"[AudioManager] Stack trace: {ex.StackTrace}");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[AudioManager] Error initializing audio: {ex.Message}");
                if (Settings.EnableDebugLogging)
                {
                    LoggingManager.Log($"[AudioManager] Error initializing audio: {ex.Message}");
                    LoggingManager.Log($"[AudioManager] Stack trace: {ex.StackTrace}");
                }
            }
        }

        /// <summary>
        /// Plays audio from a specific subfolder within the audio directory.
        /// </summary>
        /// <param name="subfolder">The subfolder name (e.g., "OfficerGoneRogue")</param>
        /// <param name="fileName">The name of the audio file</param>
        /// <param name="volume">Volume level from 0.0 to 1.0 (default is 1.0)</param>
        public static void PlayAudioFromFolder(string subfolder, string fileName, float volume = 1.0f)
        {
            try
            {
                string filePath = Path.Combine("Plugins", "LSPDFR", "JMCalloutsRemastered", "audio", subfolder, fileName);

                if (!File.Exists(filePath))
                {
                    Game.LogTrivial($"[AudioManager] Audio file not found: {filePath}");
                    if (Settings.EnableDebugLogging)
                    {
                        LoggingManager.Log($"[AudioManager] Audio file not found: {filePath}");
                    }
                    return;
                }

                GameFiber.StartNew(() =>
                {
                    try
                    {
                        lock (lockObject)
                        {
                            StopAudio();

                            audioFile = new AudioFileReader(filePath)
                            {
                                Volume = Math.Max(0.0f, Math.Min(1.0f, volume))
                            };

                            outputDevice = new WaveOutEvent();
                            outputDevice.Init(audioFile);
                            outputDevice.Play();

                            if (Settings.EnableDebugLogging)
                            {
                                Game.LogTrivial($"[AudioManager] Playing audio: {subfolder}/{fileName}");
                                LoggingManager.Log($"[AudioManager] Playing audio: {subfolder}/{fileName}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial($"[AudioManager] Playback error: {ex.Message}");
                        if (Settings.EnableDebugLogging)
                        {
                            LoggingManager.Log($"[AudioManager] Playback error: {ex.Message}");
                            LoggingManager.Log($"[AudioManager] Stack trace: {ex.StackTrace}");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[AudioManager] Error initializing audio: {ex.Message}");
                if (Settings.EnableDebugLogging)
                {
                    LoggingManager.Log($"[AudioManager] Error initializing audio: {ex.Message}");
                    LoggingManager.Log($"[AudioManager] Stack trace: {ex.StackTrace}");
                }
            }
        }

        public static void StopAudio()
        {
            try
            {
                lock (lockObject)
                {
                    if (outputDevice != null)
                    {
                        outputDevice.Stop();
                        outputDevice.Dispose();
                        outputDevice = null;

                        if (Settings.EnableDebugLogging)
                        {
                            Game.LogTrivial("[AudioManager] Audio stopped.");
                        }
                    }

                    if (audioFile != null)
                    {
                        audioFile.Dispose();
                        audioFile = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[AudioManager] Error stopping audio: {ex.Message}");
                if (Settings.EnableDebugLogging)
                {
                    LoggingManager.Log($"[AudioManager] Error stopping audio: {ex.Message}");
                }
            }
        }

        public static bool IsPlaying()
        {
            lock (lockObject)
            {
                return outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing;
            }
        }

        public static void PauseAudio()
        {
            try
            {
                lock (lockObject)
                {
                    if (outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing)
                    {
                        outputDevice.Pause();
                        if (Settings.EnableDebugLogging)
                        {
                            Game.LogTrivial("[AudioManager] Audio paused.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[AudioManager] Error pausing audio: {ex.Message}");
            }
        }

        public static void ResumeAudio()
        {
            try
            {
                lock (lockObject)
                {
                    if (outputDevice != null && outputDevice.PlaybackState == PlaybackState.Paused)
                    {
                        outputDevice.Play();
                        if (Settings.EnableDebugLogging)
                        {
                            Game.LogTrivial("[AudioManager] Audio resumed.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[AudioManager] Error resuming audio: {ex.Message}");
            }
        }

        public static void SetVolume(float volume)
        {
            try
            {
                lock (lockObject)
                {
                    if (audioFile != null)
                    {
                        audioFile.Volume = Math.Max(0.0f, Math.Min(1.0f, volume));
                        if (Settings.EnableDebugLogging)
                        {
                            Game.LogTrivial($"[AudioManager] Volume set to: {volume}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[AudioManager] Error setting volume: {ex.Message}");
            }
        }
    }
}