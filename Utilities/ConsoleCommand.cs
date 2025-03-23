using Rage;
using Rage.Attributes;
using Rage.ConsoleCommands.AutoCompleters;

namespace JMCalloutsRemastered.Utilities
{
    internal static class ConsoleCommand
    {
        // Credit to Rich for the original code for this command. Source: https://www.lcpdfr.com/forums/topic/148138-lspdfr-plugin-visual-studio-project-template/#comment-797893

        [ConsoleCommand("EndCallout", Description = "End the current callout")]
        
        internal static void Command_EndCallout([ConsoleCommandParameter(AutoCompleterType = typeof(ConsoleCommandAutoCompleterBoolean))] bool endCallout = true)
        {
            if (!endCallout)
            {
                return;
            }

            // Check if a callout is currently running or not
            if (!Functions.IsCalloutRunning())
            {
                Game.DisplayNotification("No callout is currently running at the moment.");
                return;
            }

            Functions.StopCurrentCallout(); // Stops the current callout
        }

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
        }

        [ConsoleCommand("PoliceLoadOutMenu", Description = "Open the Police Load Out Menu")]
        internal static void Command_PoliceLoadOutMenu([ConsoleCommandParameter(AutoCompleterType = typeof(ConsoleCommandAutoCompleterBoolean))] bool openMenu = true)
        {
            if (!openMenu)
            {
                return;
            }
            // Open the Police Load Out Menu
            PoliceLoadOutMenu.LoadOutMenu();
        }
    }
}
