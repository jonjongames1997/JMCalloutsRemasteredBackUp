using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.CSharp.RuntimeBinder;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace JMCalloutsRemastered.Stuff
{
    internal class DialogManager
    {

        // Shoutout to Pinx for letting me use some of his AI Voice code.

        internal static void StartSyncDialogue(string AudioFolder, bool WaitEnd, bool insideCar, Ped Suspect)
        {
            InitializationFile initializationFile = new InitializationFile("plugins\\LSPDFR\\JMCalloutsRemastered\\JMCalloutsRemastered.ini");
            bool flag = initializationFile.ReadBoolean("Settings", "CivVoices", true);
            if (flag)
            {
                string text = "plugins\\LSPDFR\\JMCalloutsRemastered\\dialogues\\" + AudioFolder;
                string[] array = (from dir in Directory.GetDirectories(text, "Dialgue") where Path.GetFileName(dir).StartsWith("Dialogue") select dir).ToArray<string>();
                int num = array.Length;
                string str = "\\Dialogue" + new Random().Next(1, num + 1).ToString();
                AudioFileReader audioFileReader = new AudioFileReader(text + str + "\\CopPlayer.wav");
                VolumeSampleProvider volumeSampleProvider = new VolumeSampleProvider(WaveExtensionMethods.ToSampleProvider(audioFileReader));
                AudioFileReader audioFileReader2 = new AudioFileReader(text + str + "\\Suspect.wav");
                VolumeSampleProvider suspect_volumeProvider = new VolumeSampleProvider(WaveExtensionMethods.ToSampleProvider(audioFileReader2));
                volumeSampleProvider.Volume = float.Parse(initializationFile.ReadString("Civ Voices", "Volume", "100")) / 100f;
                suspect_volumeProvider.Volume = float.Parse(initializationFile.ReadString("Civ Voices", "Volume", "100")) / 100f;
                WaveOutEvent cop_outputDevice = new WaveOutEvent();
                WaveExtensionMethods.Init(cop_outputDevice, volumeSampleProvider, false);
                WaveOutEvent suspect_outputDevice = new WaveOutEvent();
                WaveExtensionMethods.Init(suspect_outputDevice, suspect_volumeProvider, false);
                cop_outputDevice.Play();
                suspect_outputDevice.Play();
                GameFiber.StartNew(delegate ()
                {
                    while (suspect_outputDevice.PlaybackState.Equals(1))
                    {
                        GameFiber.Yield();
                        bool insideCar2 = insideCar;
                        double num2;
                        if (insideCar2)
                        {
                            num2 = 1.0 / (1.0 + Math.Exp(0.5 * (double)(Game.LocalPlayer.Character.Position.DistanceTo(Suspect.Position) - 1f)));
                        }
                        else
                        {
                            num2 = 1.0 / (1.0 + Math.Exp(0.5 * (double)(Game.LocalPlayer.Character.Position.DistanceTo(Suspect.Position) - 2f)));
                        }
                        suspect_volumeProvider.Volume = Math.Max(0f, Math.Min(1f, (float)num2));
                    }
                });
                if (WaitEnd)
                {
                    GameFiber.WaitUntil(() => !cop_outputDevice.PlaybackState.Equals(1) && !suspect_outputDevice.PlaybackState.Equals(1));
                }
            }
        }
    }
}
