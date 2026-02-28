using System;
using System.IO;
using System.Linq;
using NAudio.Wave;
using Rage;
using NAudio;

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
        /// Automatically tries different extensions if file not found.
        /// </summary>
        /// <param name="fileName">The name of the audio file (with or without extension)</param>
        /// <param name="volume">Volume level from 0.0 to 1.0 (default is 1.0)</param>
        public static void PlayAudio(string fileName, float volume = 1.0f)
        {
            try
            {
                // Try to find the file with or without extension
                string filePath = ResolveAudioFilePath(fileName);
                
                if (string.IsNullOrEmpty(filePath))
                {
                    Game.LogTrivial($"[AudioManager] Audio file not found: {fileName}");
                    Game.LogTrivial($"[AudioManager] Searched in: Plugins\\LSPDFR\\JMCalloutsRemastered\\audio\\");
                    
                    if (Settings.EnableDebugLogging)
                    {
                        LoggingManager.Log($"[AudioManager] Audio file not found: {fileName}");
                        
                        // List available files for debugging
                        string audioDir = Path.Combine("Plugins", "LSPDFR", "JMCalloutsRemastered", "audio");
                        if (Directory.Exists(audioDir))
                        {
                            var availableFiles = Directory.GetFiles(audioDir, "*.*", SearchOption.TopDirectoryOnly)
                                .Select(f => Path.GetFileName(f))
                                .Where(f => f.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) || 
                                           f.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) || 
                                           f.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase));
            
                            LoggingManager.Log($"[AudioManager] Available audio files:");
                            foreach (var file in availableFiles)
                            {
                                LoggingManager.Log($"[AudioManager]   - {file}");
                            }
                        }
                        else
                        {
                            LoggingManager.Log($"[AudioManager] Audio directory does not exist: {audioDir}");
                        }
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
                                Game.LogTrivial($"[AudioManager] Playing audio: {Path.GetFileName(filePath)}");
                                LoggingManager.Log($"[AudioManager] Playing audio: {Path.GetFileName(filePath)}");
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
        /// Automatically tries different extensions if file not found.
        /// </summary>
        /// <param name="subfolder">The subfolder name (e.g., "OfficerGoneRogue")</param>
        /// <param name="fileName">The name of the audio file</param>
        /// <param name="volume">Volume level from 0.0 to 1.0 (default is 1.0)</param>
        public static void PlayAudioFromFolder(string subfolder, string fileName, float volume = 1.0f)
        {
            try
            {
                string filePath = ResolveAudioFilePath(fileName, subfolder);
                
                if (string.IsNullOrEmpty(filePath))
                {
                    Game.LogTrivial($"[AudioManager] Audio file not found: {subfolder}/{fileName}");
                    if (Settings.EnableDebugLogging)
                    {
                        LoggingManager.Log($"[AudioManager] Audio file not found in subfolder: {subfolder}/{fileName}");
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
                                Game.LogTrivial($"[AudioManager] Playing audio: {subfolder}/{Path.GetFileName(filePath)}");
                                LoggingManager.Log($"[AudioManager] Playing audio: {subfolder}/{Path.GetFileName(filePath)}");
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
        /// Resolves the full path to an audio file, trying multiple extensions
        /// </summary>
        /// <param name="fileName">File name with or without extension</param>
        /// <param name="subfolder">Optional subfolder</param>
        /// <returns>Full path if found, null otherwise</returns>
        private static string ResolveAudioFilePath(string fileName, string subfolder = null)
        {
            string baseDir = string.IsNullOrEmpty(subfolder)
                ? Path.Combine("Plugins", "LSPDFR", "JMCalloutsRemastered", "audio")
                : Path.Combine("Plugins", "LSPDFR", "JMCalloutsRemastered", "audio", subfolder);

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial($"[AudioManager] Resolving audio file: {fileName} in {baseDir}");
                LoggingManager.Log($"[AudioManager] Base directory exists: {Directory.Exists(baseDir)}");
            }

            // If file already has an extension, try it directly
            if (Path.HasExtension(fileName))
            {
                string fullPath = Path.Combine(baseDir, fileName);
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[AudioManager] Trying exact path: {fullPath}");
                    LoggingManager.Log($"[AudioManager] File exists: {File.Exists(fullPath)}");
                }
                if (File.Exists(fullPath))
                    return fullPath;
            }
            else
            {
                // Try common audio extensions (.wav is first priority)
                string[] extensions = { ".wav", ".mp3", ".ogg" };
                
                foreach (string ext in extensions)
                {
                    string fullPath = Path.Combine(baseDir, fileName + ext);
                    if (Settings.EnableDebugLogging)
                    {
                        Game.LogTrivial($"[AudioManager] Trying: {fullPath}");
                        LoggingManager.Log($"[AudioManager] File exists: {File.Exists(fullPath)}");
                    }
                    if (File.Exists(fullPath))
                    {
                        Game.LogTrivial($"[AudioManager] Resolved {fileName} to {fileName}{ext}");
                        if (Settings.EnableDebugLogging)
                        {
                            LoggingManager.Log($"[AudioManager] Successfully resolved to: {fullPath}");
                        }
                        return fullPath;
                    }
                }
            }

            return null; // File not found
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