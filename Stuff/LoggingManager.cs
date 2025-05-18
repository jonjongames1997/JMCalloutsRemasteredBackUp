using Rage;
using JMCalloutsRemastered.Utilities;

namespace JMCalloutsRemastered.Stuff
{
    internal static class LoggingManager
    {
        private const string LoggingPrefix = "JMCalloutsRemastered";

        internal enum LogLevel
        {
            Debug,
            Info,
            Warning,
            Error
        }

        internal static void Log(string message, LogLevel level = LogLevel.Info)
        {
            string logMessage = $"{LoggingPrefix} [{level}]: {message}";

            // Log based on level
            switch (level)
            {
                case LogLevel.Debug:
                    if (Globals.theApplication.debugLogging)
                    {
                        Game.LogTrivial(logMessage);
                    }
                    break;

                case LogLevel.Info:
                    Game.LogTrivial(logMessage);
                    break;

                case LogLevel.Warning:
                    Game.LogTrivial(logMessage);
                    break;

                case LogLevel.Error:
                    Game.LogTrivial(logMessage);
                    break;
            }
        }

        internal static void Normal(string msg) => Game.LogTrivial($"[NORMAL] JMCallouts Remasterd: {msg}");
    }
}
