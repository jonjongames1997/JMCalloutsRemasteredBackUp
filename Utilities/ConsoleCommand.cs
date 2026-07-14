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

        // New: runtime language switch command (examples: "en", "es")
        [ConsoleCommand("SetJMCalloutsLanguage", Description = "Set JMCallouts Remastered localization (e.g. en, es).")]
        internal static void Command_SetJMCalloutsLanguage(string language = "es")
        {
            if (string.IsNullOrWhiteSpace(language))
            {
                Game.DisplayNotification("JMCalloutsRemastered: Invalid language code.");
                return;
            }

            // Persist language setting and reload localization at runtime
            try
            {
                Settings.Language = language;
                // Save to INI immediately so change persists across sessions
                Settings.WriteConfig();

                LocalizationManager.Load(language);

                Game.DisplayNotification($"JMCalloutsRemastered: Language set to {language}.");
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JM Callouts Remastered] Language switched to '{language}' at runtime.");
                }
            }
            catch (System.Exception ex)
            {
                Game.DisplayNotification("JMCalloutsRemastered: Failed to set language. See log.");
                Game.LogTrivial($"[JM Callouts Remastered] Error switching language: {ex}");
            }
        }
    }
}
