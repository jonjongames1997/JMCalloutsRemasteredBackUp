using JMCalloutsRemastered.Callouts;
using JMCalloutsRemastered.VersionChecker;
using LSPD_First_Response.Mod.Utils;
using IniParser;
using IniParser.Model;
using JMCalloutsRemastered.Stuff;
using Albo1125.Common;

[assembly: Rage.Attributes.Plugin("JMCalloutsRemastered", Description = "LSPDFR Callout Pack", Author = "JM Modifications")]
namespace JMCalloutsRemastered
{

    public class Main : Plugin
    {
        public static bool CalloutInterface;
        public static bool TrafficPolicer;
        public static bool LSPDFRPlus;
        public static bool ArrestManager;

        public override void Initialize()
        {
            try
            {
                Functions.OnOnDutyStateChanged += Functions_OnOnDutyStateChanged;
                Settings.LoadSettings();
                Game.AddConsoleCommands();
                Albo1125.Common.UpdateChecker.VerifyXmlNodeExists(PluginName, FileID, DownloadURL, Path);
                Albo1125.Common.DependencyChecker.RegisterPluginForDependencyChecks(PluginName);

            }
            catch (Exception ex)
            {
                Game.LogTrivial("JMCalloutsRemastered [LOG]: An error occurred while initializing the plugin: " + ex.Message);
            }
        }

        // Credit to Albo1125's Open Source code on GitHub: https://github.com/Albo1125/LSPDFRPlus/blob/master/LSPDFR%2B/Main.cs

        internal static Version Albo1125CommonVer = new Version("6.6.4.0");
        internal static Version MadeForGTAVersion = new Version("1.0.3521.0"); // Checks if User has Latest version of GTA V: Legacy
        internal const float MinimumRPHVersion = 0.51f;
        internal static string[] AudioFilesToCheckFor = new string[] { };
        internal static string[] OtherFilesToCheckFor = new string[] { }; //"Plugins/LSPDFR/LSPDFR+/CourtCases.xml"
        internal static Version RAGENativeUIVersion = new Version("1.9.3.0"); // Latest Version of RAGENativeUI
        internal static Version MadeForLSPDFRVersion = new Version("0.4.9"); // Current version of LSPDFR

        internal const string DownloadURL = "https://www.lcpdfr.com/downloads/gta5mods/scripts/50956-traffic-policer-2025/"; // Checks for latest version of Updated LSPDFR+ by Sparky

        internal const string FileID = "50956"; // Updated LSPDFR+ file ID

        // Checks if the user has the updated LSPDFR+ installed in LSPDFR directory
        internal const string PluginName = "LSPDFR+";
        internal const string Path = "Plugins/LSPDFR/LSPDFR+.dll";

        // Detects Conflicting Files 
        internal static string[] ConflictingFiles = new string[] { "Plugins/LSPDFR/AutoPursuitBackupDisabler.dll", "Plugins/LSPDFR/SaferChasesRPH.dll", "Plugins/LSPDFR/StopThePed.dll" };



        private static void Functions_OnOnDutyStateChanged(bool onDuty)
        {
            bool flag = !onDuty;
            if (!flag)
            {
                // Credit to Albo1125

                Albo1125.Common.UpdateChecker.InitialiseUpdateCheckingProcess();
                if (Albo1125.Common.DependencyChecker.DependencyCheckMain(PluginName, Albo1125CommonVer, MinimumRPHVersion, MadeForGTAVersion, MadeForLSPDFRVersion, RAGENativeUIVersion, AudioFilesToCheckFor, OtherFilesToCheckFor))
                {
                    Albo1125.Common.DependencyChecker.CheckIfThereAreNoConflictingFiles(PluginName, ConflictingFiles);
                }

                GameFiber.StartNew(delegate
                {
                    Localization.SetLanguage(Settings.LanguageLocalization.LanguageFile);
                    RegisterCallouts();
                    Game.Console.Print();
                    Game.Console.Print("=============================================== JM Callouts Remastered by JM Modifications ================================================");
                    Game.Console.Print();
                    Game.Console.Print("[LOG]: Callouts and settings were loaded successfully.");
                    Game.Console.Print("[LOG]: The config file was loaded successfully.");
                    Game.Console.Print("[VERSION]: Detected Version: " + Assembly.GetExecutingAssembly().GetName().Version.ToString());
                    Game.Console.Print("[LOG]: Checking for a new JM Callouts Remastered version...");
                    Game.Console.Print();
                    Game.Console.Print();
                    Game.Console.Print("For support, Join the official Jon Jon Games Discord: https://discord.gg/N9KgZx4KUn");
                    Game.Console.Print();
                    Game.Console.Print();
                    Game.Console.Print("If you're banned from the Discord and want to appeal, file an appeal here: https://appeal.gg/N9KgZx4KUn");
                    Game.Console.Print();
                    Game.Console.Print();
                    Game.Console.Print("=============================================== JM Callouts Remastered by JM Modifications ================================================");
                    Game.Console.Print();

                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~g~v" + Assembly.GetExecutingAssembly().GetName().Version.ToString() + " ~r~by ~o~JM Modifications", "~b~successfully loaded!");


                    bool helpMessages = Settings.Messages.HelpMessages;
                    if (helpMessages == true)
                    {
                        Game.DisplayHelp("You can change the settings in the JMCalloutsRemastered.ini at anytime" + "If you are having issues with the ~y~" + 
                            Settings.KeysConfig.EndCall.ToString() + "~w~ key, You can use the console command 'EndCurrentJMCalloutsRemasteredCallout' to end the current callout.", 5000);
                    }
                    else
                    {
                        helpMessages = false;
                        return;
                    }

                    bool missionMessages = Settings.Messages.MissionMessages;
                    if(missionMessages == true)
                    {
                        BigMessageThread bigMessage = new BigMessageThread();
                        bigMessage.MessageInstance.ShowColoredShard("MISSION STARTED!", "Goal: Don't Die on the department.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                    }
                    else
                    {
                        missionMessages = false;
                        return;
                    }

                    // Credit to Astro. Source Code on GitHub: https://github.com/AstroBurgers/RiskierTrafficStops/blob/master/RiskierTrafficStops/Main.cs
                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", " ~r~by ~o~JM Modifications", $"{LoadText.PickRandom()}");

                    VersionChecker.PluginCheck.IsUpdateAvailableAsync().GetAwaiter().GetResult();

                    GameFiber.Wait(300);
                });
            }
        }

        private static void RegisterCallouts()
        {
            if (Functions.GetAllUserPlugins().ToList().Any(a => a != null && a.FullName.Contains("CalloutInterface")) == true)
            {
                Game.LogTrivial("User has Callout Interface 1.4.1 by Opus INSTALLED. starting integration.......");
                CalloutInterface = true;
            }
            else
            {
                Game.LogTrivial("User does NOT have CalloutInterface installed. Stopping integration....");
                CalloutInterface = false;
            }
            if(Functions.GetAllUserPlugins().ToList().Any(a => a != null && a.FullName.Contains("TrafficPolicer")) == true)
            {
                Game.LogTrivial("User has Traffic Policer by Albo1125 (Sparky Edition) INSTALLED. Starting integration....");
                TrafficPolicer = true;
            }
            else
            {
                Game.LogTrivial("User does NOT have Traffic Policer installed. Stopping integration....");
                TrafficPolicer = false;
            }
            if (Functions.GetAllUserPlugins().ToList().Any(a => a != null && a.FullName.Contains("LSPDFR+")) == true)
            {
                Game.LogTrivial("User has LSPDFR+ by Albo1125 (Sparky Edition) INSTALLED. Starting integration....");
                LSPDFRPlus = true;
            }
            else
            {
                Game.LogTrivial("User does NOT have LSPDFR+ installed. Stopping integration....");
                LSPDFRPlus = false;
            }
            if (Functions.GetAllUserPlugins().ToList().Any(a => a != null && a.FullName.Contains("ArrestManager")) == true)
            {
                Game.LogTrivial("User has Arrest Manager by Albo1125 (Sparky Edition) INSTALLED. Starting integration....");
                ArrestManager = true;
            }
            else
            {
                Game.LogTrivial("User does NOT have Arrest Manager installed. Stopping integration....");
                ArrestManager = false;
            }
            Game.Console.Print();
            Game.Console.Print();
            Game.Console.Print("================================================== JM Callouts Remastered ===================================================");
            Game.Console.Print();
            if (Settings.Callouts._911Hangup) { Functions.RegisterCallout(typeof(_911HangUp)); }
            if (Settings.Callouts.CodeKaren) { Functions.RegisterCallout(typeof(CodeKaren)); }
            if (Settings.Callouts.IllegalCampfireOnPublicBeach) { Functions.RegisterCallout(typeof(IllegalCampfireOnPublicBeach)); }
            if (Settings.Callouts.IllegalProstitution) { Functions.RegisterCallout(typeof(IllegalProstitution)); }
            if (Settings.Callouts.IntoxicatedIndividual) { Functions.RegisterCallout(typeof(IntoxicatedIndividual)); }
            if (Settings.Callouts.PossibleProstitution) { Functions.RegisterCallout(typeof(PossibleProstitution)); }
            if (Settings.Callouts.PublicDisturbance) { Functions.RegisterCallout(typeof(PublicDisturbance)); }
            if (Settings.Callouts.RefuseToLeave) { Functions.RegisterCallout(typeof(RefuseToLeave)); }
            if (Settings.Callouts.RefuseToPay) { Functions.RegisterCallout(typeof(RefuseToPay)); }
            if (Settings.Callouts.Soliciting) { Functions.RegisterCallout(typeof(Soliciting)); }
            if (Settings.Callouts.TrespassingOnPrivateProperty) { Functions.RegisterCallout(typeof(TrespassingOnPrivateProperty)); }
            if (Settings.Callouts.TrespassingOnRailRoadProperty) { Functions.RegisterCallout(typeof(TrespassingOnRailRoadProperty)); }
            if (Settings.Callouts.TrespassingOnConstructionProperty) { Functions.RegisterCallout(typeof(TrespassingOnConstructionProperty)); }
            if (Settings.Callouts.LostIndividual) { Functions.RegisterCallout(typeof(LostIndividual)); }
            if (Settings.Callouts.DeadBody) { Functions.RegisterCallout(typeof(DeadBody)); }
            if (Settings.Callouts.SolicitingDelPerro) { Functions.RegisterCallout(typeof(SolicitingDelPerro)); }
            if (Settings.Callouts.StolenEmergencyVehicle) { Functions.RegisterCallout(typeof(StolenEmergencyVehicle)); }
            if (Settings.Callouts.TrespassingOnSchoolGrounds) { Functions.RegisterCallout(typeof(TrespassingOnSchoolGrounds)); }
            if (Settings.Callouts.PersonOnTheHighway) { Functions.RegisterCallout(typeof(PersonOnTheHighway)); }
            if (Settings.Callouts.StolenConstructionEquipment) { Functions.RegisterCallout(typeof(StolenConstructionEquipment)); }
            if (Settings.Callouts.DomesticDisturbance) { Functions.RegisterCallout(typeof(DomesticDisturbance)); }
            if (Settings.Callouts.AbandonedCarOnRailroadTracks) { Functions.RegisterCallout(typeof(AbandonedCarOnRailroadTracks)); }
            if (Settings.Callouts.Stalking) { Functions.RegisterCallout(typeof(Stalking)); }
            if (Settings.Callouts.PurpleAlert) { Functions.RegisterCallout(typeof(PurpleAlert)); }
            if (Settings.Callouts.PeepingTom) { Functions.RegisterCallout(typeof(PeepingTom)); }
            if (Settings.Callouts.TheTacoDispute) { Functions.RegisterCallout(typeof(TheTacoDispute)); }
            if (Settings.Callouts.SuspiciousPerson) { Functions.RegisterCallout(typeof(SuspiciousPerson)); }
            if (Settings.Callouts.FirstAmendmentAuditors) { Functions.RegisterCallout(typeof(FirstAmendmentAuditors)); }
            if (Settings.Callouts.Rocketman) { Functions.RegisterCallout(typeof(Rocketman)); }
            if (Settings.Callouts.PrankCall) { Functions.RegisterCallout(typeof(PrankCall)); }
            if (Settings.Callouts.InjuredPerson) { Functions.RegisterCallout(typeof(InjuredPerson)); }
            if (Settings.Callouts.PersonCarryingAnExplosiveWeapon) { Functions.RegisterCallout(typeof(PersonCarryingAnExplosiveWeapon)); }
            if (Settings.Callouts.HomelessPerson) { Functions.RegisterCallout(typeof(HomelessPerson)); }
            if (Settings.Callouts.DomesticDisturbanceGrapeseed) { Functions.RegisterCallout(typeof(DomesticDisturbanceGrapeSeed)); }
            if (Settings.Callouts.DomesticDistrubancePaletoBay) { Functions.RegisterCallout(typeof(DomesticDisturbancePaletoBay)); }
            if (Settings.Callouts.DomesticDisturbanceSandyShores) { Functions.RegisterCallout(typeof(DomesticDisturbanceSandyShores)); }
            if (Settings.Callouts.DomesticDisturbanceHarmony) { Functions.RegisterCallout(typeof(DomesticDisturbanceHarmony)); }
            if (Settings.Callouts.PublicOrdinanceEasterEgg1) { Functions.RegisterCallout(typeof(PublicOrdinanceEasterEgg1)); }
            if (Settings.Callouts.PublicOrdinanceEasterEgg2) { Functions.RegisterCallout(typeof(PublicOrdinanceEasterEgg2)); }
            if (Settings.Callouts.BicycleBlockingRoadway) { Functions.RegisterCallout(typeof(BicycleBlockingRoadway)); }
            if (Settings.Callouts.UnauthorizedAccessMovieStudio) { Functions.RegisterCallout(typeof(UnauthorizedAccessMovieStudio)); }
            if (Settings.Callouts.StolenMoneyTruck) { Functions.RegisterCallout(typeof(StolenMoneyTruck)); }
            if (Settings.Callouts.PersonWithAKnife) { Functions.RegisterCallout(typeof(PersonWithAKnife)); }
            if (Settings.Callouts.MaritalDispute) { Functions.RegisterCallout(typeof(MaritalDispute)); }
            if (Settings.Callouts.SupervisorRequested) { Functions.RegisterCallout(typeof(SupervisorRequested)); }
            if (Settings.Callouts.OfficerInvolvedShooting) { Functions.RegisterCallout(typeof(OfficerInvolvedShooting)); }
            if (Settings.Callouts.TrespassingOnCasinoTrack) { Functions.RegisterCallout(typeof(TrespassingOnCasinoTrack)); }
            Game.Console.Print("[LOG]: All callouts of the JMCalloutsRemastered.ini were loaded successfully.");
            Game.Console.Print();
            Game.Console.Print("================================================== JM Callouts Remastered ===================================================");
            Game.Console.Print();

            Game.Console.Print("[LOG]: All callouts of the JMCalloutsRemastered.ini were loaded successfully.");
        }

        public override void Finally()
        {
            Game.LogTrivial("[JMCallouts LOG]: JM Callouts Remastered has successfully unloaded! Unregistering callouts.");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "By ~o~JM Modifications", $"{unloadText.PickRandom()}");
            BigMessageThread bigMessage = new BigMessageThread();

            bigMessage.MessageInstance.ShowColoredShard("MISSION PASSED", "You want a cookie?", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
        }

        private static void LoadConfig()
        {
            // Load the configuration file
            Settings.LoadSettings();
        }

        // Credit to Albo1125

        public static Assembly LSPDFRResolveEventHandler(object sender, ResolveEventArgs args)
        {
            foreach (Assembly assembly in Functions.GetAllUserPlugins())
            {
                if (args.Name.ToLower().Contains(assembly.GetName().Name.ToLower()))
                {
                    return assembly;
                }
                AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(LSPDFRResolveEventHandler);
            }
            return null;
        }

        public static bool IsLSPDFRPluginRunning(string Plugin, Version minversion = null)
        {
            foreach (Assembly assembly in Functions.GetAllUserPlugins())
            {
                AssemblyName an = assembly.GetName();
                if (an.Name.ToLower() == Plugin.ToLower())
                {
                    if (minversion == null || an.Version.CompareTo(minversion) >= 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }

}