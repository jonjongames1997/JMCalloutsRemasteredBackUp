using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.CSharp.RuntimeBinder;
using NAudio;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using Rage;
using Rage.Native;

namespace JMCalloutsRemastered.Utilities
{
    internal static class JMCommonFunctions
    {

        internal static float ToHeading(this Vector3 v)
        {
            return (float)((Math.Atan2((double)v.X, (double)(-(double)v.Y)) + 3.141592653589793) * 57.29577951308232);
        }

        internal static void StartSyncDialog(string AudioFolder, bool WaitEnd, bool outsideOfCar, Ped Suspect)
        {
            InitializationFile initializationFile = new InitializationFile("plugins\\LSPDFR\\JMCalloutsRemastered\\JMCalloutsRemastered.ini");
            bool flag = initializationFile.ReadBoolean("Misc Settings", "AIVoices", true);
            if (flag)
            {
                string text = "plugins\\LSPDFR\\JMCalloutsRemastered\\dialogs\\" + AudioFolder;
                int num = Directory.GetDirectories(text).Length;
                Game.DisplayNotification(num.ToString());
                string str = "\\Dialog" + new Random().Next(1, num + 1).ToString();
                AudioFileReader audioFileReader = new AudioFileReader(text + str + "\\Cop.wav");
                VolumeSampleProvider volumeSampleProvider = new VolumeSampleProvider(WaveExtensionMethods.ToSampleProvider(audioFileReader));
                AudioFileReader audioFileReader2 = new AudioFileReader(text + str + "\\Suspect.wav");
                VolumeSampleProvider suspect_volumeProvider = new VolumeSampleProvider(WaveExtensionMethods.ToSampleProvider(audioFileReader2));
                volumeSampleProvider.Volume = float.Parse(initializationFile.ReadString("AI Voice Volume Settings", "Volume", "100")) / 100f;
                suspect_volumeProvider.Volume = float.Parse(initializationFile.ReadString("AI Voice Volume Settings", "Volume", "100")) / 100f;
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
                        bool outsideOfCar2 = outsideOfCar;
                        double num2;
                        if (outsideOfCar)
                        {
                            num2 = 1.0 / (1.0 + Math.Exp(0.5 * (double)
                            (MainPlayer.Position.DistanceTo(Suspect.Position) - 1f)));
                        }
                        else
                        {
                            num2 = 1.0 / (1.0 + Math.Exp(0.5 * (double)
                            (MainPlayer.Position.DistanceTo(Suspect.Position) - 2f)));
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
