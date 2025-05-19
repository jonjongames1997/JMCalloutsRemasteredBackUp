using JMCalloutsRemastered.Callouts;
using JMCalloutsRemastered.VersionChecker;
using LSPD_First_Response.Mod.Utils;
using IniParser;
using IniParser.Model;
using JMCalloutsRemastered.Stuff;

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
            }
            catch (Exception ex)
            {
                Game.LogTrivial("JMCalloutsRemastered [LOG]: An error occurred while initializing the plugin: " + ex.Message);
            }
        }



        private static void Functions_OnOnDutyStateChanged(bool onDuty)
        {
            bool flag = !onDuty;
            if (!flag)
            {

                GameFiber.StartNew(delegate
                {
                    Localization.SetLanguage(Settings.Language);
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


                    bool helpMessages = Settings.HelpMessages;
                    if (helpMessages == true)
                    {
                        Game.DisplayHelp("You can change the settings in the JMCalloutsRemastered.ini at anytime" + "If you are having issues with the ~y~" + 
                            Settings.EndCall.ToString() + "~w~ key, You can use the console command 'EndCurrentJMCalloutsRemasteredCallout' to end the current callout.", 5000);
                    }
                    else
                    {
                        helpMessages = false;
                        return;
                    }

                    bool missionMessages = Settings.MissionMessages;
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
            if (Settings._911HangUp) { Functions.RegisterCallout(typeof(_911HangUp)); }
            if (Settings.CodeKaren) { Functions.RegisterCallout(typeof(CodeKaren)); }
            if (Settings.IllegalCampfireOnPublicBeach) { Functions.RegisterCallout(typeof(IllegalCampfireOnPublicBeach)); }
            if (Settings.IllegalProstitution) { Functions.RegisterCallout(typeof(IllegalProstitution)); }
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
            if (Settings.StolenEmergencyVehicle) { Functions.RegisterCallout(typeof(StolenEmergencyVehicle)); }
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
            if (Settings.Rocketman) { Functions.RegisterCallout(typeof(Rocketman)); }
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
            if (Settings.PersonWithAKnife) { Functions.RegisterCallout(typeof(PersonWithAKnife)); }
            if (Settings.MaritalDispute) { Functions.RegisterCallout(typeof(MaritalDispute)); }
            if (Settings.SupervisorRequested) { Functions.RegisterCallout(typeof(SupervisorRequested)); }
            if (Settings.OfficerInvolvedShooting) { Functions.RegisterCallout(typeof(OfficerInvolvedShooting)); }
            if (Settings.TrespassingOnCasinoTrack) { Functions.RegisterCallout(typeof(TrespassingOnCasinoTrack)); }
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
    }

}