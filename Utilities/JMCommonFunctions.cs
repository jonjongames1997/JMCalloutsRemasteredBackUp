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

        internal static void StartSyncVoiceDialog(string AudioFolder, bool WaitEnd, bool outsideOfCar, Ped Suspect)
        {

        }
       
    }
}
