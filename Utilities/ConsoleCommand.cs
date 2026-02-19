using Rage;
using Rage.Attributes;
using Rage.ConsoleCommands.AutoCompleters;
using System.IO;
using System.Linq;

namespace JMCalloutsRemastered.Utilities
{
    internal static class ConsoleCommand
    {
        // Credit to Rich for the original code for this command. Source: https://www.lcpdfr.com/forums/topic/148138-lspdfr-plugin-visual-studio-project-template/#comment-797893

        [ConsoleCommand("EndCurrentJMCalloutsCallout", Description = "End the current callout from JMCallouts Remastered")]
        
        internal static void Command_EndCurrentJMCalloutsCallout([ConsoleCommandParameter(AutoCompleterType = typeof(ConsoleCommandAutoCompleterBoolean))] bool endCallout = true)
        {
            if (!endCallout)
            {
                return;
            }

            // Check if a callout is currently running or not
            if (!Functions.IsCalloutRunning())
            {
                Game.DisplayNotification("No callout from JMCallouts Remastered is currently running at the moment.");
                return;
            }

            Functions.StopCurrentCallout(); // Stops the current callout
        }

        // This command reloads the configuration file for the plugin
        [ConsoleCommand("ReloadJMCalloutsRemasteredConfig", Description = "Reloads the JMCalloutsRemastered configuration file")]

        internal static void Command_ReloadJMCalloutsRemasteredConfig([ConsoleCommandParameter(AutoCompleterType = typeof(ConsoleCommandAutoCompleterBoolean))] bool reloadConfig = true)
        {
            if (!reloadConfig)
            {
                return;
            }
            // Reload the configuration file
            Settings.LoadSettings();
            Game.DisplayNotification("~g~JMCalloutsRemastered~s~: Configuration reloaded successfully.");
            LoggingManager.Log("[JM Callouts Remastered Log]: " + LogLevel.Debug);
            LoggingManager.Log("[JM Callouts Remastered Log]: " + LogLevel.Info);
        }

        [ConsoleCommand]
        public static void ListAudioFiles(string filter = "")
        {
            try
            {
                string audioDir = Path.Combine("Plugins", "LSPDFR", "JMCalloutsRemastered", "audio");
                
                if (!Directory.Exists(audioDir))
                {
                    Game.Console.Print("~r~Audio directory not found!");
                    return;
                }

                Game.Console.Print("=== JM CALLOUTS AUDIO FILES ===");
                
                var files = Directory.GetFiles(audioDir, "*.*", SearchOption.AllDirectories)
                    .Where(f => string.IsNullOrEmpty(filter) ||
                           Path.GetFileName(f).IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0);

                int count = 0;
                foreach (var file in files)
                {
                    string relativePath = file.Replace(audioDir + "\\", "");
                    Game.Console.Print($"  {relativePath}");
                    count++;
                }

                Game.Console.Print($"Total: {count} files");
            }
            catch (Exception ex)
            {
                Game.Console.Print($"~r~Error: {ex.Message}");
            }
        }

        [ConsoleCommand]
        public static void TestAudio(string fileName)
        {
            try
            {
                Game.Console.Print($"Testing audio: {fileName}");
                AudioManager.PlayAudio(fileName, 0.5f);
                Game.Console.Print("~g~Audio playback started (if file found)");
            }
            catch (Exception ex)
            {
                Game.Console.Print($"~r~Error: {ex.Message}");
            }
        }
    }
}
