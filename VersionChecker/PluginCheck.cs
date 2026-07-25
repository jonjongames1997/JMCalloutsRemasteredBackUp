using System.Net;

namespace JMCalloutsRemastered.VersionChecker
{
    public class VersionChecker
    {
        public static bool IsUpdateAvailable()
        {
            string curVersion = Settings.PluginVersion;
            Uri latestVersionUri = new("https://api-prod.lcpdfr.com/api/downloadsng/files/43616/version");
            WebClient webClient = new WebClient();
            string receivedData = string.Empty;
            try
            {
                receivedData = webClient.DownloadString(latestVersionUri).Trim();
            }
            catch (WebException)
            {
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered Warning", "~r~Failed to check for an update", "Please make sure you're ~y~connected~w~ to your WiFi Network or try to reload the plugin");
                Game.Console.Print();
                Game.Console.Print("===================================================== JM Callouts Remastered ===========================================");
                Game.Console.Print();
                Game.Console.Print("[WARNING!]: Failed to check for an update!");
                Game.Console.Print("[LOG]: Please make sure you are connected to the internet or try to reload the plugin.");
                Game.Console.Print();
                Game.Console.Print();
                Game.Console.Print("==================================================== JM Callouts Remastered ============================================");
                Game.Console.Print();
                LoggingManager.Log("JMCallouts Remmastered [LOG]: Failed to check for an update. Please make sure you are connected to the internet or try to reload the plugin.");
                return false;
            }
            if (receivedData != Settings.PluginVersion)
            {
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JM Callouts Remastered Warning", "~y~A new update is available!", "Current Version: ~r~" + curVersion + "~w~<br>New Version: ~y~" + receivedData + "<br>~r~Please Update to the latest build for new callouts and improvments~w~! :-)");
                Game.Console.Print();
                Game.Console.Print("===================================================== JM Callouts Remastered ===========================================");
                Game.Console.Print();
                Game.Console.Print("[WARNING!]: A new version of JM Callouts Remastered is NOW AVAILABLE to download! Update to latest build! Remove OLD UNSTABLE Versions as they will cause Performance/FPS Loss and/or cause crashes to LSPDFR. Thank you!");
                Game.Console.Print("[LOG]: Current Version: " + curVersion);
                Game.Console.Print("[LOG]: New Version: " + receivedData);
                Game.Console.Print();
                Game.Console.Print("[LOG]: v5.2.5.0 or Lower is NO Longer Supported. Please Update to latest version for guaranteed support.");
                Game.Console.Print();
                Game.Console.Print("===================================================== JM Callouts Remastered ===========================================");
                Game.Console.Print();
                LoggingManager.Log("[LOG]: Current Version: " + curVersion);
                LoggingManager.Log("[LOG]: New Version: " + receivedData);
                LoggingManager.Log("JM Callouts Remastered [LOG]: v5.2.6.1 or Lower is NO Longer Supported. Please Update to latest version for guaranteed support.");


                return true;
            }
            else
            {
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "", "Detected the ~g~latest~w~ build of ~o~JM Callouts Remastered~w~! Thank you for downloading! :-)");
                LoggingManager.Log("JMCallouts Remastered [LOG]: Latest version detected: " + curVersion);
                return false;
            }
        }
    }
}