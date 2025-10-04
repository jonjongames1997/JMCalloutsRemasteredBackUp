using System;
using System.IO;
using System.Threading.Tasks;
using NAudio.Wave;
using Rage;

namespace JMCalloutsRemastered.Stuff
{
    public static class AudioManager
    {
        private static WaveOutEvent outputDevice;
        private static AudioFileReader audioFile;

        /// <summary>
        /// Plays a local audio file asynchronously (WAV/MP3).
        /// </summary>
        public static void PlayAudio(string fileName)
        {
            try
            {
                string filePath = Path.Combine("Plugins", "LSPDFR", "JMCalloutsRemastered", "audio", "OfficerGoneRogue", fileName);

                if (!File.Exists(filePath))
                {
                    Game.LogTrivial($"[AudioManager] Missing file: {filePath}");
                    return;
                }

                GameFiber.StartNew(() =>
                {
                    try
                    {
                        StopAudio(); // Ensure no overlap
                        audioFile = new AudioFileReader(filePath);
                        outputDevice = new WaveOutEvent();
                        outputDevice.Init(audioFile);
                        outputDevice.Play();
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial($"[AudioManager] Playback error: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[AudioManager] Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Stops any currently playing audio.
        /// </summary>
        public static void StopAudio()
        {
            try
            {
                if (outputDevice != null)
                {
                    outputDevice.Stop();
                    outputDevice.Dispose();
                    outputDevice = null;
                }

                if (audioFile != null)
                {
                    audioFile.Dispose();
                    audioFile = null;
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[AudioManager] Stop error: {ex.Message}");
            }
        }
    }
}
