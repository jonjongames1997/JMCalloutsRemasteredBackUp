using Rage;
using JMCalloutsRemastered.Utilities;

namespace JMCalloutsRemastered.Stuff
{
    internal static class LoggingManager
    {
        private const string loggingPrefix = "JMCalloutsRemastered";

        internal static void Logging(string message)
        {
            if(Globals.theApplication.debugLogging)
            {
                Game.LogTrivial($"{loggingPrefix}: {message}");
            }

            Game.LogTrivial($"{loggingPrefix}: {message}");
        }
    }
}
