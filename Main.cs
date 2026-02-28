using Rage.Attributes;

[assembly: Rage.Attributes.Plugin("JMCalloutsRemastered", Description = "LSPDFR Callout Pack", Author = "JM Modifications")]

namespace JMCalloutsRemastered
{

    public class Main : Plugin
    {
        public static bool CalloutInterface;
        public static bool PolicingRedefined;

        public static bool IsDlcInstalled(string dlcName)
        {
            uint dlcHash = Game.GetHashKey(dlcName);
            return NativeFunction.CallByName<bool>("IS_DLC_PRESENT", dlcHash);
        }

        public override void Initialize()
        {
            try
            {
                string configPath = @"Plugins\LSPDFR\JMCalloutsRemastered\JMCalloutsRemastered.ini";
                string configDirectory = Path.GetDirectoryName(configPath);

                // Ensure directory exists
                if (!Directory.Exists(configDirectory))
                {
                    Game.LogTrivial("[JM Callouts Remastered]: Config directory not found. Creating directory...");
                    Directory.CreateDirectory(configDirectory);
                }

                // Check if INI file exists; if not, create it with default settings
                if (!File.Exists(configPath))
                {
                    Game.LogTrivial("[JM Callouts Remastered]: INI file not found. Creating with default settings...");
                    Settings.WriteConfig(); // Create the file with defaults
                    Game.LogTrivial("[JM Callouts Remastered]: INI file created successfully with default values.");
                }

                // Load settings
                Settings.LoadSettings();

                // Check Patreon status on duty
                if (Settings.EnablePatreonFeatures && Settings.PatreonCheckOnStartup && !string.IsNullOrEmpty(Settings.PatreonAccessToken))
                {
                    GameFiber.StartNew(async delegate
                    {
                        try
                        {
                            await PatreonCheckerManagerHelpers.ShowPatreonStatusNotificationAsync(Settings.PatreonAccessToken);
                        }
                        catch (Exception ex)
                        {
                            Game.LogTrivial($"[JMCallouts Patreon ERROR]: {ex.Message}");
                        }
                    });
                }

                Functions.OnOnDutyStateChanged += Functions_OnOnDutyStateChanged;
                Game.AddConsoleCommands();
                
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JMCallouts LOG]: JM Callouts Remastered initialized successfully.");
                    LoggingManager.Log("JM Callouts Remastered initialized successfully at startup.");
                }
            }
            catch (Exception ex)
            {
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JM Callouts Remastered", "~r~Error Found", "~w~Please check JMCalloutsRemastered.log file for more details.");
                Game.DisplayHelp("An error occurred while initializing the plugin. Please check the log file for more details.");
                Game.LogTrivial($"[JMCalloutsRemastered ERROR]: {ex.Message}");
                Game.LogTrivial($"[JMCalloutsRemastered ERROR]: {ex.StackTrace}");
            }
        }



        private static void Functions_OnOnDutyStateChanged(bool onDuty)
        {
            bool flag = !onDuty;
            if (!flag)
            {
                string configPath = @"Plugins\LSPDFR\JMCalloutsRemastered\JMCalloutsRemastered.ini";
                string configDirectory = Path.GetDirectoryName(configPath);

                // Ensure directory exists
                if (!Directory.Exists(configDirectory))
                {
                    Game.LogTrivial("[JM Callouts Remastered]: Config directory not found. Creating directory...");
                    Directory.CreateDirectory(configDirectory);
                }

                // Check if INI file exists; if not, create it with default settings
                if (!File.Exists(configPath))
                {
                    Game.LogTrivial("[JM Callouts Remastered]: INI file not found on duty. Creating with default settings...");
                    LoggingManager.Log("[JM Callouts Remastered]: INI file not found on duty. Creating with default settings...");
                    Settings.WriteConfig(); // Create the file with defaults
                    Game.LogTrivial("[JM Callouts Remastered]: INI file created successfully with default values.");
                    LoggingManager.Log("[JM Callouts Remastered]: INI file created successfully with default values.");
                }

                GameFiber.StartNew(delegate
                {
                    try
                    {
                        // Reload settings when going on duty (allows for runtime config changes)
                        Settings.LoadSettings();
                        if (Settings.EnableDebugLogging)
                        {
                            Game.Console.Print("[LOG]: Settings and localization reloaded on duty.");
                            LoggingManager.Log("Settings and localization reloaded on duty.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Game.LogTrivial("Failed to reload settings on duty: " + ex.Message);
                        Game.LogTrivial("Stack trace: " + ex.StackTrace);
                    }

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

                    if (Settings.HelpMessages)
                    {
                        Game.DisplayHelp("You can change the settings in the JMCalloutsRemastered.ini at anytime", 5000);
                    }
                    else
                    {
                        if (Settings.EnableDebugLogging)
                        {
                            LoggingManager.Log("Help messages are disabled. You can enable them in the JMCalloutsRemastered.ini file.");
                        }
                    }

                    
                    if (Settings.MissionMessages)
                    {
                        BigMessageThread bigMessage = new BigMessageThread();
                        bigMessage.MessageInstance.ShowColoredShard("MISSION STARTED!", $"{OnDutyMessage.PickRandom()}", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                    }
                    else
                    {
                        if (Settings.EnableDebugLogging)
                        {
                            LoggingManager.Log("Mission messages are disabled. You can enable them in the JMCalloutsRemastered.ini file.");
                        }
                    }

                    
                    if(Settings.ConsoleCommandHelp)
                    {
                        Game.DisplayHelp("If you are having issues with the ~y~" + Settings.EndCall.ToString() + "~w~ key, You can use the console command 'EndCurrentJMCalloutsRemasteredCallout' to end the current callout.");
                    }
                    else
                    {
                        if (Settings.EnableDebugLogging)
                        {
                            LoggingManager.Log("Console command help is disabled. You can enable it in the JMCalloutsRemastered.ini file.");
                        }
                    }

                    VersionChecker.VersionChecker.IsUpdateAvailable();

                    GameFiber.Wait(300);
                });
            }
        }

        private static void RegisterCallouts()
        {
            int registered = 0;

            if (DLCChecker.IsDLCInstalled("patch2025_02"))
            {
                if (Settings.StolenEmergencyVehicle) { Functions.RegisterCallout(typeof(StolenEmergencyVehicle)); }
                if (Settings.OfficerInvolvedShooting) { Functions.RegisterCallout(typeof(OfficerInvolvedShooting)); }
                if (Settings.SupervisorRequested) { Functions.RegisterCallout(typeof(SupervisorRequested)); }
                registered++;
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JMCallouts Remastered", "~g~DLC Pack Found!", "~b~patch2025_02~w~ DLC Pack detected! Loading related callout(s)...");
            }
            else
            {
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~w~JMCallouts Remastered", "~r~DLC Pack Missing!", "~b~patch2025_02~w~ DLC Pack not detected! Skipping related callout(s)...");
            }

            if (Functions.GetAllUserPlugins().ToList().Any(a => a != null && a.FullName.Contains("CalloutInterface")) == true)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("User has Callout Interface 1.4.1 by Opus INSTALLED. starting integration.......");
                    LoggingManager.Log("User has Callout Interface 1.4.1 by Opus INSTALLED. starting integration.......");
                }
                CalloutInterface = true;
            }
            else
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("User does NOT have CalloutInterface installed. Stopping integration....");
                    LoggingManager.Log("User does NOT have CalloutInterface installed. Stopping integration....");
                }
                CalloutInterface = false;
            }

            if (Functions.GetAllUserPlugins().ToList().Any(a => a != null && a.FullName.Contains("PolicingRedefined")) == true)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("User has Policing Redefined 1.0.0.2 by MarcelWRLD INSTALLED. starting integration.......");
                    LoggingManager.Log("User has Policing Redefined 1.0.0.2 by MarcelWRLD INSTALLED. starting integration.......");
                }
                Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JMCallouts Remastered", "~g~Policing Redefined Integration", "Policing Redefined Integration has started....");
                PolicingRedefined = true;
            }
            else
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("User does NOT have Policing Redefined installed. Stopping integration....");
                    LoggingManager.Log("User does NOT have Policing Redefined installed. Stopping integration....");
                }
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JMCallouts Remastered", "~r~Policing Redefined Integration", "Policing Redefined Integration has stopped....");
                PolicingRedefined = false;
            }

            Game.Console.Print();
            Game.Console.Print();
            Game.Console.Print("================================================== JM Callouts Remastered ===================================================");
            Game.Console.Print();
            try
            {
                if (Settings._911HangUp) { Functions.RegisterCallout(typeof(_911HangUp)); }
                if (Settings.IllegalCampfireOnPublicBeach) { Functions.RegisterCallout(typeof(IllegalCampfireOnPublicBeach)); }
                if (Settings.IntoxicatedIndividual) { Functions.RegisterCallout(typeof(IntoxicatedIndividual)); }
                if (Settings.PossibleProstitution) { Functions.RegisterCallout(typeof(PossibleProstitution)); }
                if (Settings.PublicDisturbance) { Functions.RegisterCallout(typeof(PublicDisturbance)); }
                if (Settings.RefuseToLeave) { Functions.RegisterCallout(typeof(RefuseToLeave)); }
                if (Settings.RefuseToPay) { Functions.RegisterCallout(typeof(RefuseToPay)); }
                if (Settings.Soliciting) { Functions.RegisterCallout(typeof(Soliciting)); }
                if (Settings.TrespassingOnPrivateProperty) { Functions.RegisterCallout(typeof(TrespassingOnPrivateProperty)); }
                if (Settings.TrespassingOnRailRoadProperty) { Functions.RegisterCallout(typeof(TrespassingOnRailRoadProperty)); }
                if (Settings.TrespassingOnConstructionProperty) { Functions.RegisterCallout(typeof(TrespassingOnConstructionProperty)); }
                if (Settings.LostIndividual) { Functions.RegisterCallout(typeof(LostIndividual)); }
                if (Settings.DeadBody) { Functions.RegisterCallout(typeof(DeadBody)); }
                if (Settings.SolicitingDelPerro) { Functions.RegisterCallout(typeof(SolicitingDelPerro)); }
                if (Settings.TrespassingOnSchoolGrounds) { Functions.RegisterCallout(typeof(TrespassingOnSchoolGrounds)); }
                if (Settings.PersonOnTheHighway) { Functions.RegisterCallout(typeof(PersonOnTheHighway)); }
                if (Settings.StolenConstructionEquipment) { Functions.RegisterCallout(typeof(StolenConstructionEquipment)); }
                if (Settings.DomesticDisturbance) { Functions.RegisterCallout(typeof(DomesticDisturbance)); }
                if (Settings.AbandonedCarOnRailroadTracks) { Functions.RegisterCallout(typeof(AbandonedCarOnRailroadTracks)); }
                if (Settings.Stalking) { Functions.RegisterCallout(typeof(Stalking)); }
                if (Settings.PurpleAlert) { Functions.RegisterCallout(typeof(PurpleAlert)); }
                if (Settings.PeepingTom) { Functions.RegisterCallout(typeof(PeepingTom)); }
                if (Settings.TheTacoDispute) { Functions.RegisterCallout(typeof(TheTacoDispute)); }
                if (Settings.SuspiciousPerson) { Functions.RegisterCallout(typeof(SuspiciousPerson)); }
                if (Settings.FirstAmendmentAuditors) { Functions.RegisterCallout(typeof(FirstAmendmentAuditors)); }
                if (Settings.PrankCall) { Functions.RegisterCallout(typeof(PrankCall)); }
                if (Settings.InjuredPerson) { Functions.RegisterCallout(typeof(InjuredPerson)); }
                if (Settings.PersonCarryingAnExplosiveWeapon) { Functions.RegisterCallout(typeof(PersonCarryingAnExplosiveWeapon)); }
                if (Settings.HomelessPerson) { Functions.RegisterCallout(typeof(HomelessPerson)); }
                if (Settings.DomesticDisturbanceGrapeseed) { Functions.RegisterCallout(typeof(DomesticDisturbanceGrapeSeed)); }
                if (Settings.DomesticDistrubancePaletoBay) { Functions.RegisterCallout(typeof(DomesticDisturbancePaletoBay)); }
                if (Settings.DomesticDisturbanceSandyShores) { Functions.RegisterCallout(typeof(DomesticDisturbanceSandyShores)); }
                if (Settings.DomesticDisturbanceHarmony) { Functions.RegisterCallout(typeof(DomesticDisturbanceHarmony)); }
                if (Settings.PublicOrdinanceEasterEgg1) { Functions.RegisterCallout(typeof(PublicOrdinanceEasterEgg1)); }
                if (Settings.PublicOrdinanceEasterEgg2) { Functions.RegisterCallout(typeof(PublicOrdinanceEasterEgg2)); }
                if (Settings.BicycleBlockingRoadway) { Functions.RegisterCallout(typeof(BicycleBlockingRoadway)); }
                if (Settings.UnauthorizedAccessMovieStudio) { Functions.RegisterCallout(typeof(UnauthorizedAccessMovieStudio)); }
                if (Settings.StolenMoneyTruck) { Functions.RegisterCallout(typeof(StolenMoneyTruck)); }
                if (Settings.MaritalDispute) { Functions.RegisterCallout(typeof(MaritalDispute)); }
                if (Settings.TrespassingOnCasinoTrack) { Functions.RegisterCallout(typeof(TrespassingOnCasinoTrack)); }
                if (Settings.IllegalProstitution) { Functions.RegisterCallout(typeof(IllegalProstitution)); }
                if (Settings.SquattersTrespassingOnAbandonedMotelProperty) { Functions.RegisterCallout(typeof(SquattersTrespassingOnAbandonedMotelProperty)); }
                if (Settings.PoliceAmbush) { Functions.RegisterCallout(typeof(PoliceAmbush)); }
                if (Settings.ProstitutionSting) { Functions.RegisterCallout(typeof(ProstitutionSting)); }
                if (Settings.SuspiciousActivity) { Functions.RegisterCallout(typeof(SuspiciousActivity)); }
            }
            catch (Exception ex)
            {
                Game.Console.Print("[ERROR]: An error occurred while loading the callouts. Please check the log file for more details.");
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("JM Callouts Remastered [LOG]: An error occurred while loading the callouts: " + ex.Message);
                    LoggingManager.Log("JM Callouts Remastered [LOG]: An error occurred while loading the callouts: " + ex.Message);
                    Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JM Callouts Remastered", "~r~Error Found", "~w~Please check JMCalloutsRemastered.log and RagePluginHook.log file for more details.");
                }
            }
            Game.Console.Print("[LOG]: All callouts of the JMCalloutsRemastered.ini were loaded successfully.");
            Game.Console.Print();
            Game.Console.Print("================================================== JM Callouts Remastered ===================================================");
            Game.Console.Print();

            if (Settings.EnableDebugLogging)
            {
                Game.Console.Print("[LOG]: All callouts of the JMCalloutsRemastered.ini were loaded successfully.");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }
        }

        public override void Finally()
        {
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", " ~r~by ~o~JM Modifications", "~b~successfully unloaded!");
            
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JMCallouts LOG]: JM Callouts Remastered has successfully unloaded! Unregistering callouts.");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }


            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);

                bigMessage.MessageInstance.ShowColoredShard("Mission Passed:", $"{OffDutyMessage.PickRandom()}", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
            }
            else
            {
                Settings.MissionMessages = false;
            }
        }

        [ConsoleCommand("PatreonTest", Description = "Checks for a valid Patreon Membership", Name = "patreoncheck")]
        private static void Command_GetPatreonTierIDs()
        {
            if (string.IsNullOrEmpty(Settings.PatreonCreatorAccessToken))
            {
                Game.Console.Print("[ERROR]: Please set PatreonCreatorAccessToken in your INI file first.");
                Game.Console.Print("[INFO]: This is your CREATOR access token, not a user token.");
                Game.Console.Print("[INFO]: Get it from: https://www.patreon.com/portal/registration/register-clients");
                return;
            }

            GameFiber.StartNew(async delegate
            {
                try
                {
                    await PatreonTierIdRetriever.RetrieveAndLogTierIdsAsync(Settings.PatreonCreatorAccessToken);
                }
                catch (Exception ex)
                {
                    Game.LogTrivial($"[JMCallouts Patreon Setup ERROR]: {ex.Message}");
                    Game.Console.Print($"[ERROR]: {ex.Message}");
                }
            });
        }
    }
}