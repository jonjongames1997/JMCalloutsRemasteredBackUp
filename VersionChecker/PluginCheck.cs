using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace JMCalloutsRemastered.VersionChecker
{
    public class PluginCheck
    {
        private static readonly HttpClient httpClient = new();

        public static async Task<bool> IsUpdateAvailableAsync(CancellationToken cancellationToken = default)
        {
            string curVersion = Settings.PluginVersion?.Trim() ?? string.Empty;
            Uri latestVersionUri = new("https://www.lcpdfr.com/applications/downloadsng/interface/api.php?do=checkForUpdates&fileId=43616&textOnly=1");
            string receiveData;

            try
            {
                using var response = await httpClient.GetAsync(latestVersionUri, cancellationToken).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();

                // .NET Framework 4.8 HttpContent.ReadAsStringAsync has no CancellationToken overload
                receiveData = (await response.Content.ReadAsStringAsync().ConfigureAwait(false))?.Trim() ?? string.Empty;
            }
            catch (OperationCanceledException ex)
            {
                HandleUpdateCheckFailure(ex);
                return false;
            }
            catch (HttpRequestException ex)
            {
                HandleUpdateCheckFailure(ex);
                return false;
            }
            catch (Exception ex)
            {
                // Unexpected errors
                HandleUpdateCheckFailure(ex);
                return false;
            }

            if (IsNewerVersion(curVersion, receiveData))
            {
                NotifyUpdateAvailable(curVersion, receiveData);
                return true;
            }
            else
            {
                NotifyLatestVersion();
                return false;
            }
        }

        private static bool IsNewerVersion(string current, string latest)
        {
            if (string.IsNullOrEmpty(latest))
            {
                return false;
            }

            // Try to compare as semantic versions first
            if (Version.TryParse(current, out var curV) && Version.TryParse(latest, out var latV))
            {
                return latV.CompareTo(curV) > 0;
            }

            // Fallback to string comparison if parsing fails
            return !string.Equals(current, latest, StringComparison.OrdinalIgnoreCase);
        }

        private static void HandleUpdateCheckFailure(Exception ex)
        {
            Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered Warning", "~r~Failed to check for an update", "Please make sure you're ~y~connected~w~ to your WiFi Network or try to reload the plugin");

            // Consolidated console output
            Game.Console.Print();
            Game.Console.Print("===================================================== JM Callouts Remastered ===========================================");
            Game.Console.Print();
            Game.Console.Print("[WARNING!]: Failed to check for an update!");
            Game.Console.Print("[LOG]: Please make sure you are connected to the internet or try to reload the plugin.");
            Game.Console.Print("[ERROR]: " + ex.Message);
            Game.Console.Print();
            Game.Console.Print("==================================================== JM Callouts Remastered ============================================");
            Game.Console.Print();
        }

        private static void NotifyUpdateAvailable(string curVersion, string newVersion)
        {
            Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered Warning", "~y~A new update is available!", $"Current Version: ~r~{curVersion}~w~<br>New Version: ~y~{newVersion}<br>~w~Please Update to the latest build for new ~p~callouts~w~ and ~g~improvements~w~!:-)");
            Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered Warning", "~y~Important Info", "v5.0.21.2 and lower is ~r~NO LONGER SUPPORTED~w~. Please update for guaranteed support.");

            Game.Console.Print();
            Game.Console.Print("===================================================== JM Callouts Remastered ===========================================");
            Game.Console.Print();
            Game.Console.Print("[WARNING!]: A new version of JM Callouts Remastered is ~y~NOW AVAILABLE~w~ to download! Update to latest build! v5.0.21.2 or lower is NOT SUPPORTED due to LSPDFR API Changes.");
            Game.Console.Print($"[LOG]: Current Version: {curVersion}");
            Game.Console.Print($"[LOG]: New Version: {newVersion}");
            Game.Console.Print();
            Game.Console.Print("===================================================== JM Callouts Remastered ===========================================");
            Game.Console.Print();
        }

        private static void NotifyLatestVersion()
        {
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~o~JM Callouts Notification~w~", "~w~Detected the ~g~latest~w~ build of ~o~JM Callouts Remastered~w~! Thank you for downloading! :-)");
        }
    }
}