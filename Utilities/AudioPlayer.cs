using System;
using NAudio.Wave;

namespace JMCalloutsRemastered.Utilities
{
    public static class AudioPlayer
    {
        private static IWavePlayer waveOut;
        private static AudioFileReader audioFileReader;

        public static void PlayDialogue(string filePath)
        {
            Stop(); // Stop any currently playing audio

            try
            {
                audioFileReader = new AudioFileReader(filePath);
                waveOut = new WaveOutEvent();
                waveOut.Init(audioFileReader);
                waveOut.Play();
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JM Callouts LOG]: Error playing audio file: {filePath}. Exception: {ex.Message}");
            }
        }

        public static void Stop()
        {
            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut.Dispose();
                waveOut = null;
            }
            if (audioFileReader != null)
            {
                audioFileReader.Dispose();
                audioFileReader = null;
            }
        }
    }
}