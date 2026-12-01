using Rage;
using Rage.Attributes;
using Rage.ConsoleCommands.AutoCompleters;

namespace JMCalloutsRemastered.Utilities
{
    internal static class ConsoleCommand
    {
        // Credit to Rich for the original code for this command. Source: https://www.lcpdfr.com/forums/topic/148138-lspdfr-plugin-visual-studio-project-template/#comment-797893

        [ConsoleCommand("EndCurrentJMCalloutsCallout", Description = "Ends the currently running callout")]
        internal static void Command_EndCurrentJMCalloutsCallout([ConsoleCommandParameter(AutoCompleterType = typeof(ConsoleCommandAutoCompleterBoolean))] bool endCallout = true)
        {
            if (!endCallout)
            {
                return;
            }

            if (!Functions.IsCalloutRunning())
            {
                Game.DisplayNotification("No callout is currently running.");
                return;
            }

            Functions.StopCurrentCallout();
        }

        [ConsoleCommand("ReloadJMCalloutsRemasteredConfig", Description = "Reloads the JMCalloutsRemastered configuration file")]
        internal static void Command_ReloadJMCalloutsRemasteredConfig([ConsoleCommandParameter(AutoCompleterType = typeof(ConsoleCommandAutoCompleterBoolean))] bool reloadConfig = true)
        {
            if (!reloadConfig)
            {
                return;
            }

            try
            {
                Settings.LoadSettings();
                Game.DisplayNotification("~g~JMCalloutsRemastered~s~: Configuration reloaded successfully.");
                LoggingManager.Log("Configuration reloaded successfully.");
            }
            catch (System.Exception exception)
            {
                Game.DisplayNotification("~r~JMCalloutsRemastered~s~: Failed to reload the configuration.");
                LoggingManager.Log($"Failed to reload the configuration: {exception}", LoggingManager.LogLevel.Error);
            }
        }

        [ConsoleCommand("OpenJMCRMenu", Description = "Opens the JM Callouts Remastered menu")]
        internal static void Command_OpenJMCRMenu([ConsoleCommandParameter(AutoCompleterType = typeof(ConsoleCommandAutoCompleterBoolean))] bool openMenu = true)
        {
            if (!openMenu)
            {
                return;
            }

            PoliceToolsMenu.Initialize();
        }
    }
}
