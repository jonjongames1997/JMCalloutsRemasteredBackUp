using System;
using System.IO;
using Rage;
using JMCalloutsRemastered.Utilities;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace JMCalloutsRemastered.Stuff
{
    internal static class LoggingManager
    {
        private const string LoggingPrefix = "JMCalloutsRemastered";
        private static readonly string LogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins/LSPDFR/JMCalloutsRemastered/Log/JMCalloutsRemastered.log");
        private static readonly string FailoverLogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins/LSPDFR/JMCalloutsRemastered/Log/JMCalloutsRemastered.log.failover");
        private static readonly object FileLock = new object();
        private static readonly ConcurrentDictionary<string, DateTime> LastLogTimes = new();
        private static readonly TimeSpan LogThrottleInterval = TimeSpan.FromSeconds(5); // Adjust as needed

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

            try
            {
                // Throttle duplicate messages
                var now = DateTime.Now;
                if (LastLogTimes.TryGetValue(logMessage, out DateTime lastTime))
                {
                    if ((now - lastTime) < LogThrottleInterval)
                        return; // Skip logging if within throttle interval
                }
                LastLogTimes[logMessage] = now;

                // Log to file (thread-safe)
                SafeAppendToLogFile($"{now:yyyy-MM-dd HH:mm:ss} {logMessage}{Environment.NewLine}");

                // Log based on level
                switch (level)
                {
                    case LogLevel.Debug:
                        if (Globals.TheApplication.DebugLogging)
                        {
                            SafeGameLog(logMessage);
                        }
                        break;

                    case LogLevel.Info:
                    case LogLevel.Warning:
                    case LogLevel.Error:
                        SafeGameLog(logMessage);
                        break;
                }
            }
            catch (Exception ex)
            {
                // Ensure any exceptions are also persisted to the log file
                try
                {
                    SafeAppendToLogFile($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {LoggingPrefix} [LoggingError]: Failed to log message. Exception: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}");
                }
                catch
                {
                    // If even failover writes fail, write minimal info to the game's console
                    try { Game.LogTrivial($"{LoggingPrefix} [Critical]: Logging failure: {ex.Message}"); } catch { }
                }
            }
        }

        internal static void Normal(string msg)
        {
            string logMessage = $"[NORMAL] {LoggingPrefix}: {msg}";
            try
            {
                SafeAppendToLogFile($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {logMessage}{Environment.NewLine}");
                SafeGameLog(logMessage);
            }
            catch (Exception ex)
            {
                try
                {
                    SafeAppendToLogFile($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {LoggingPrefix} [NormalLoggingError]: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}");
                }
                catch
                {
                    try { Game.LogTrivial($"{LoggingPrefix} [Critical]: Normal logging failure: {ex.Message}"); } catch { }
                }
            }
        }

        private static void SafeAppendToLogFile(string content)
        {
            try
            {
                var dir = Path.GetDirectoryName(LogFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                lock (FileLock)
                {
                    // Use File.AppendAllText which is simple and sufficient when locked
                    File.AppendAllText(LogFilePath, content);
                }
            }
            catch (Exception ex)
            {
                // Attempt a failover write to a separate file
                try
                {
                    var failDir = Path.GetDirectoryName(FailoverLogFilePath);
                    if (!string.IsNullOrEmpty(failDir) && !Directory.Exists(failDir))
                    {
                        Directory.CreateDirectory(failDir);
                    }

                    lock (FileLock)
                    {
                        File.AppendAllText(FailoverLogFilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [Failover] Failed to write to primary log. Original error: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}");
                    }
                }
                catch
                {
                    // As a last resort, log to game's console
                    try { Game.LogTrivial($"{LoggingPrefix} [Critical]: Failed to write to log files: {ex.Message}"); } catch { }
                }

                // Re-throw nothing; swallowing is intentional because logging should not crash the game
            }
        }

        private static void SafeGameLog(string message)
        {
            try
            {
                Game.LogTrivial(message);
            }
            catch { /* ignore errors from game logging */ }
        }
    }
}
