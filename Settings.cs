using System.Windows.Forms;
using System.Xml;
using Rage;
using Newtonsoft.Json;
using System.IO;
using System.Text;
using System.Reflection;
using System.Collections.Generic;

namespace JMCalloutsRemastered
{
    internal static class Settings
    {
        internal static bool IllegalCampfireOnPublicBeach { get; set; } = true;
        internal static bool IllegalProstitution { get; set; } = true;
        internal static bool IntoxicatedIndividual { get; set; } = true;
        internal static bool _911HangUp { get; set; } = true;
        internal static bool PossibleProstitution { get; set; } = true;
        internal static bool PublicDisturbance { get; set; } = true;
        internal static bool RefuseToPay { get; set; } = true;
        internal static bool RefuseToLeave { get; set; } = true;
        internal static bool Soliciting { get; set; } = true;
        internal static bool TrespassingOnPrivateProperty { get; set; } = true;
        internal static bool TrespassingOnRailRoadProperty { get; set; } = true;
        internal static bool CodeKaren { get; set; } = true;
        internal static bool TrespassingOnConstructionProperty { get; set; } = false;
        internal static bool LostIndividual { get; set; } = true;
        internal static bool UnauthorizedAccessMovieStudio { get; set; } = true;
        internal static bool DeadBody { get; set; } = true;
        internal static bool SolicitingDelPerro { get; set; } = false;
        internal static bool StolenEmergencyVehicle { get; set; } = true;
        internal static bool TrespassingOnSchoolGrounds { get; set; } = true;
        internal static bool PersonOnTheHighway { get; set; } = true;
        internal static bool StolenConstructionEquipment { get; set; } = true;
        internal static bool DomesticDisturbance { get; set; } = true;
        internal static bool StolenMilitaryEquipment { get; set; } = true;
        internal static bool MovieHopping { get; set; } = true;
        internal static bool AbandonedVehicleOnRailRoadTracks { get; set; } = true;
        internal static bool Stalking { get; set; } = true;
        internal static bool PurpleAlert { get; set; } = true;
        internal static bool PeepingTom { get; set; } = true;
        internal static bool TheTacoDispute { get; set; } = false; // Disabled for a complete rewrite //
        internal static bool SuspiciousPerson { get; set; } = false;
        internal static bool FirstAmendmentAuditors { get; set; } = true;
        internal static bool PrankCall { get; set; } = true;
        internal static bool InjuredPerson { get; set; } = true;
        internal static bool PersonCarryingAnExplosiveWeapon { get; set; } = true;
        internal static bool BountyHunterRequiringAssistance { get; set; } = false;
        internal static bool HomelessPerson { get; set; } = false; // Getting a complete rewrite //
        internal static bool DomesticDisturbanceGrapeseed { get; set; } = true;
        internal static bool DomesticDistrubancePaletoBay { get; set; } = true;
        internal static bool DomesticDisturbanceHarmony { get; set; } = true;
        internal static bool DomesticDisturbanceSandyShores { get; set; } = true;
        internal static bool PublicOrdinanceEasterEgg1 { get; set; } = true;
        internal static bool PublicOrdinanceEasterEgg2 { get; set; } = true;
        internal static bool AbandonedCarOnRailroadTracks { get; set; } = true;
        internal static bool BicycleBlockingRoadway { get; set; } = true;
        internal static bool StolenMoneyTruck { get; set; } = true;
        internal static bool PersonWithAKnife { get; set; } = true;
        internal static bool MaritalDispute { get; set; } = true;
        internal static bool SupervisorRequested { get; set; } = true;
        internal static bool OfficerInvolvedShooting { get; set; } = true;
        internal static bool TrespassingOnCasinoTrack { get; set; } = true;
        internal static bool OfficerNotResponding { get; set; } = false;
        internal static bool SquattersTrespassingOnAbandonedMotelProperty { get; set; } = true;
        internal static bool HelpMessages { get; set; }
        internal static bool MissionMessages { get; set; }
        internal static Keys EndCall { get; set; } = Keys.End;
        internal static Keys Dialog { get; set; } = Keys.Y; 
        internal static Keys CallCoronerKey { get; set; } = Keys.Multiply;
        internal static Keys CallTowTruckKey { get; set; } = Keys.Divide;
        internal static Keys CallAmbulanceKey { get; set; } = Keys.Add; // Key to call an ambulance, default is Add key on the numpad //
        internal static Keys CallBackUpUnitKey { get; set; } = Keys.Subtract; // Key to call a backup unit, default is OemMinus key on the numpad //
        internal static string AIOfficerName { get; set; } = "Officer McJackelson";
        internal static string Rank { get; set; } = "Sergeant";
        internal static string OfficerPlayerName { get; set; } = "Officer Noobie";
        internal static string ProstitutionWorkerBlipName { get; set; } = "Worker - Talk";
        internal static string ProstitutionCustomerBlipName { get; set; } = "Customer - Talk";
        internal static string ProstitutionOfficerBlipName { get; set; } = "Undercover - Reveal";
        internal static string Language { get; set; }
        internal static bool EnableFloatingMarkers { get; set; } = true;
        internal static bool EnableHudTaskMessages { get; set; } = true;
        internal static string ProstitutionTaskWorkerText { get; set; } = "Task: Speak to the worker ({0})";
        internal static string ProstitutionTaskCustomerText { get; set; } = "Task: Speak to the customer ({0})";
        internal static string ProstitutionTaskOfficerText { get; set; } = "Task: Prompt the undercover officer ({0})";
        internal static string ProstitutionTaskHandleText { get; set; } = "Task: Handle the situation as you see fit";
        internal static bool ConsoleCommandHelp { get; set; } 
        internal static bool EnableDebugLogging { get; set; }
        internal static bool PoliceAmbush { get; set; } = true;
        internal static bool PolicingRedefinedWarningShown { get; set; } = true;
        internal static bool ProstitutionSting { get; set; } = true;
        internal static bool WarningDisclaimerShown { get; set; } = true;
        internal static bool EndCalloutAutomatically { get; set; } // Requested by user on LCPDFR. Don't know why they requested it. It's whatever.
        internal static bool SuspiciousActivity { get; set; } = true;

        internal static void LoadSettings()
        {
            Game.Console.Print("[LOG]: Loading config file from JM Callouts Remastered.");
            var ini = new InitializationFile("Plugins\\LSPDFR\\JMCalloutsRemastered\\JMCalloutsRemastered.ini");
            ini.Create();
            Game.LogTrivial("Initializing Config for JMCalloutsRemastered....");

            // keep an explicit list of properties we've handled so reflection doesn't duplicate work
            var handled = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            // Explicit reads (preserve defaults and backward compatibility)
            Settings.CodeKaren = ini.ReadBoolean("Callouts", "CodeKaren", true); handled.Add(nameof(CodeKaren));
            Settings.IllegalCampfireOnPublicBeach = ini.ReadBoolean("Callouts", "IllegalCampfireOnPublicBeach", true); handled.Add(nameof(IllegalCampfireOnPublicBeach));
            Settings.IllegalProstitution = ini.ReadBoolean("Callouts", "IllegalProstitution", true); handled.Add(nameof(IllegalProstitution));
            Settings.IntoxicatedIndividual = ini.ReadBoolean("Callouts", "IntoxicatedIndividual", true); handled.Add(nameof(IntoxicatedIndividual));
            Settings.PossibleProstitution = ini.ReadBoolean("Callouts", "PossibleProstitution", true); handled.Add(nameof(PossibleProstitution));
            Settings.PublicDisturbance = ini.ReadBoolean("Callouts", "PublicDisturbance", true); handled.Add(nameof(PublicDisturbance));
            Settings.RefuseToLeave = ini.ReadBoolean("Callouts", "RefuseToLeave", true); handled.Add(nameof(RefuseToLeave));
            Settings.Soliciting = ini.ReadBoolean("Callouts", "Soliciting", true); handled.Add(nameof(Soliciting));
            Settings.TrespassingOnPrivateProperty = ini.ReadBoolean("Callouts", "TrespassingOnPrivateProperty", true); handled.Add(nameof(TrespassingOnPrivateProperty));
            Settings.TrespassingOnRailRoadProperty = ini.ReadBoolean("Callouts", "TrespassingOnRailRoadProperty", true); handled.Add(nameof(TrespassingOnRailRoadProperty));
            Settings._911HangUp = ini.ReadBoolean("Callouts", "_911HangUp", true); handled.Add(nameof(_911HangUp));
            Settings.TrespassingOnConstructionProperty = ini.ReadBoolean("Callouts", "TrespassingOnConstructionProperty", false); handled.Add(nameof(TrespassingOnConstructionProperty));
            Settings.LostIndividual = ini.ReadBoolean("Callouts", "LostIndividual", true); handled.Add(nameof(LostIndividual));
            Settings.UnauthorizedAccessMovieStudio = ini.ReadBoolean("Callouts", "UnauthorizedAccessMovieStudio", true); handled.Add(nameof(UnauthorizedAccessMovieStudio));
            Settings.DeadBody = ini.ReadBoolean("Callouts", "DeadBody", true); handled.Add(nameof(DeadBody));
            Settings.SolicitingDelPerro = ini.ReadBoolean("Callouts", "SolicitingDelPerro", false); handled.Add(nameof(SolicitingDelPerro));
            Settings.StolenEmergencyVehicle = ini.ReadBoolean("Callouts", "StolenEmergencyVehicle", true); handled.Add(nameof(StolenEmergencyVehicle));
            Settings.TrespassingOnSchoolGrounds = ini.ReadBoolean("Callouts", "TrespassingOnSchoolGrounds", true); handled.Add(nameof(TrespassingOnSchoolGrounds));
            Settings.PersonOnTheHighway = ini.ReadBoolean("Callouts", "PersonOnTheHighway", true); handled.Add(nameof(PersonOnTheHighway));
            Settings.StolenConstructionEquipment = ini.ReadBoolean("Callouts", "StolenConstructionEquipment", true); handled.Add(nameof(StolenConstructionEquipment));
            Settings.DomesticDisturbance = ini.ReadBoolean("Callouts", "DomesticDisturbance", true); handled.Add(nameof(DomesticDisturbance));
            Settings.StolenMilitaryEquipment = ini.ReadBoolean("Callouts", "StolenMilitaryEquipment", true); handled.Add(nameof(StolenMilitaryEquipment));
            Settings.MovieHopping = ini.ReadBoolean("Callouts", "MovieHopping", true); handled.Add(nameof(MovieHopping));
            Settings.Stalking = ini.ReadBoolean("Callouts", "Stalking", false); handled.Add(nameof(Stalking));
            Settings.PurpleAlert = ini.ReadBoolean("Callouts", "PurpleAlert", true); handled.Add(nameof(PurpleAlert));
            Settings.PeepingTom = ini.ReadBoolean("Callouts", "PeepingTom", true); handled.Add(nameof(PeepingTom));
            Settings.TheTacoDispute = ini.ReadBoolean("Callouts", "TheTacoDispute", false); handled.Add(nameof(TheTacoDispute));
            Settings.SuspiciousPerson = ini.ReadBoolean("Callouts", "SuspiciousPerson", false); handled.Add(nameof(SuspiciousPerson));
            Settings.PrankCall = ini.ReadBoolean("Callouts", "PrankCall", true); handled.Add(nameof(PrankCall));
            Settings.InjuredPerson = ini.ReadBoolean("Callouts", "InjuredPerson", true); handled.Add(nameof(InjuredPerson));
            Settings.PersonCarryingAnExplosiveWeapon = ini.ReadBoolean("Callouts", "PersonCarryingAnExplosiveWeapon", true); handled.Add(nameof(PersonCarryingAnExplosiveWeapon));
            Settings.BountyHunterRequiringAssistance = ini.ReadBoolean("Callouts", "BountyHunterRequiringAssistance", false); handled.Add(nameof(BountyHunterRequiringAssistance));
            Settings.HomelessPerson = ini.ReadBoolean("Callouts", "HomelessPerson", false); handled.Add(nameof(HomelessPerson));
            Settings.DomesticDisturbanceGrapeseed = ini.ReadBoolean("Callouts", "DomesticDisturbanceGrapeseed", true); handled.Add(nameof(DomesticDisturbanceGrapeseed));
            Settings.DomesticDistrubancePaletoBay = ini.ReadBoolean("Callouts", "DomesticDistrubancePaletoBay", true); handled.Add(nameof(DomesticDistrubancePaletoBay));
            Settings.DomesticDisturbanceHarmony = ini.ReadBoolean("Callouts", "DomesticDisturbanceHarmony", true); handled.Add(nameof(DomesticDisturbanceHarmony));
            Settings.DomesticDistrubancePaletoBay = ini.ReadBoolean("Callouts", "DomesticDistrubancePaletoBay", false); handled.Add(nameof(DomesticDistrubancePaletoBay));
            Settings.PublicOrdinanceEasterEgg1 = ini.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg1", true); handled.Add(nameof(PublicOrdinanceEasterEgg1));
            Settings.PublicOrdinanceEasterEgg2 = ini.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg2", true); handled.Add(nameof(PublicOrdinanceEasterEgg2));
            Settings.AbandonedCarOnRailroadTracks = ini.ReadBoolean("Callouts", "AbandonedCarOnRailroadTracks", true); handled.Add(nameof(AbandonedCarOnRailroadTracks));
            Settings.BicycleBlockingRoadway = ini.ReadBoolean("Callouts", "BicycleBlockingRoadway", true); handled.Add(nameof(BicycleBlockingRoadway));
            Settings.StolenMoneyTruck = ini.ReadBoolean("Callouts", "StolenMoneyTruck", true); handled.Add(nameof(StolenMoneyTruck));
            Settings.MaritalDispute = ini.ReadBoolean("Callouts", "MaritalDispute", true); handled.Add(nameof(MaritalDispute));
            Settings.SupervisorRequested = ini.ReadBoolean("Callouts", "SupervisorRequested", true); handled.Add(nameof(SupervisorRequested));
            Settings.TrespassingOnCasinoTrack = ini.ReadBoolean("Callouts", "TrespassingOnCasinoTrack", true); handled.Add(nameof(TrespassingOnCasinoTrack));
            Settings.SquattersTrespassingOnAbandonedMotelProperty = ini.ReadBoolean("Callouts", "SquattersTrespassingOnAbandonedMotelProperty", true); handled.Add(nameof(SquattersTrespassingOnAbandonedMotelProperty));

            Settings.HelpMessages = ini.ReadBoolean("Settings", "HelpMessages", true); handled.Add(nameof(HelpMessages));
            Settings.MissionMessages = ini.ReadBoolean("Settings", "MissionMessages", true); handled.Add(nameof(MissionMessages));

            Settings.EndCall = ini.ReadEnum<Keys>("Keys", "EndCall", Keys.End); handled.Add(nameof(EndCall));
            Settings.Dialog = ini.ReadEnum<Keys>("Keys", "Dialog", Keys.Y); handled.Add(nameof(Dialog));
            Settings.CallCoronerKey = ini.ReadEnum<Keys>("Keys", "CallCoronerKey", Keys.Multiply); handled.Add(nameof(CallCoronerKey));
            Settings.CallTowTruckKey = ini.ReadEnum<Keys>("Keys", "CallTowTruckKey", Keys.Divide); handled.Add(nameof(CallTowTruckKey));
            Settings.CallAmbulanceKey = ini.ReadEnum<Keys>("Keys", "CallAmbulanceKey", Keys.Add); handled.Add(nameof(CallAmbulanceKey));
            Settings.CallBackUpUnitKey = ini.ReadEnum<Keys>("Keys", "CallBackUpUnitKey", Keys.OemMinus); handled.Add(nameof(CallBackUpUnitKey));

            Settings.OfficerPlayerName = ini.ReadString("Settings", "OfficerPlayerName", ""); handled.Add(nameof(OfficerPlayerName));
            Settings.ProstitutionWorkerBlipName = ini.ReadString("Settings", "ProstitutionWorkerBlipName", "Worker - Talk"); handled.Add(nameof(ProstitutionWorkerBlipName));
            Settings.ProstitutionCustomerBlipName = ini.ReadString("Settings", "ProstitutionCustomerBlipName", "Customer - Talk"); handled.Add(nameof(ProstitutionCustomerBlipName));
            Settings.ProstitutionOfficerBlipName = ini.ReadString("Settings", "ProstitutionOfficerBlipName", "Undercover - Reveal"); handled.Add(nameof(ProstitutionOfficerBlipName));
            Settings.EnableFloatingMarkers = ini.ReadBoolean("Settings", "EnableFloatingMarkers", true); handled.Add(nameof(EnableFloatingMarkers));
            Settings.EnableHudTaskMessages = ini.ReadBoolean("Settings", "EnableHudTaskMessages", true); handled.Add(nameof(EnableHudTaskMessages));
            Settings.ProstitutionTaskWorkerText = ini.ReadString("Settings", "ProstitutionTaskWorkerText", "Task: Speak to the worker ({0})"); handled.Add(nameof(ProstitutionTaskWorkerText));
            Settings.ProstitutionTaskCustomerText = ini.ReadString("Settings", "ProstitutionTaskCustomerText", "Task: Speak to the customer ({0})"); handled.Add(nameof(ProstitutionTaskCustomerText));
            Settings.ProstitutionTaskOfficerText = ini.ReadString("Settings", "ProstitutionTaskOfficerText", "Task: Prompt the undercover officer ({0})"); handled.Add(nameof(ProstitutionTaskOfficerText));
            Settings.ProstitutionTaskHandleText = ini.ReadString("Settings", "ProstitutionTaskHandleText", "Task: Handle the situation as you see fit"); handled.Add(nameof(ProstitutionTaskHandleText));
            Settings.Language = ini.ReadString("Settings", "Language", "en"); handled.Add(nameof(Language));
            Settings.ConsoleCommandHelp = ini.ReadBoolean("Settings", "ConsoleCommandHelp", true); handled.Add(nameof(ConsoleCommandHelp));
            Settings.EnableDebugLogging = ini.ReadBoolean("Settings", "EnableDebugLogging", false); handled.Add(nameof(EnableDebugLogging));
            Settings.PoliceAmbush = ini.ReadBoolean("Settings", "PoliceAmbush", true); handled.Add(nameof(PoliceAmbush));
            Settings.PolicingRedefinedWarningShown = ini.ReadBoolean("Settings", "PolicingRedefinedWarningShown", true); handled.Add(nameof(PolicingRedefinedWarningShown));
            Settings.ProstitutionSting = ini.ReadBoolean("Settings", "ProstitutionSting", true); handled.Add(nameof(ProstitutionSting));
            Settings.WarningDisclaimerShown = ini.ReadBoolean("Settings", "WarningDisclaimerShown", true); handled.Add(nameof(WarningDisclaimerShown));
            Settings.EndCalloutAutomatically = ini.ReadBoolean("Settings", "EndCalloutAutommatically", true); handled.Add(nameof(EndCalloutAutomatically));
            Settings.SuspiciousActivity = ini.ReadBoolean("Settings", "SuspiciousActivity", true); handled.Add(nameof(SuspiciousActivity));

            // Use reflection to load any additional properties that were not explicitly handled above.
            var type = typeof(Settings);
            var props = type.GetProperties(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (var p in props)
            {
                if (handled.Contains(p.Name)) continue;
                try
                {
                    if (p.PropertyType == typeof(bool))
                    {
                        bool defaultVal = (bool)p.GetValue(null);
                        bool val = ini.ReadBoolean("Callouts", p.Name, defaultVal);
                        p.SetValue(null, val);
                    }
                    else if (p.PropertyType == typeof(Keys))
                    {
                        Keys defaultVal = (Keys)p.GetValue(null);
                        var read = ini.ReadEnum<Keys>("Keys", p.Name, defaultVal);
                        p.SetValue(null, read);
                    }
                    else if (p.PropertyType == typeof(string))
                    {
                        string defaultVal = (string)p.GetValue(null);
                        var read = ini.ReadString("Settings", p.Name, defaultVal);
                        p.SetValue(null, read);
                    }
                }
                catch { }
            }
        }

        internal static void WriteConfig()
        {
            var ini = new InitializationFile("Plugins\\LSPDFR\\JMCalloutsRemastered\\JMCalloutsRemastered.ini");
            ini.Create();

            var written = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            // Explicit writes (preserve current layout)
            ini.Write("Callouts", "CodeKaren", true); written.Add("CodeKaren");
            ini.Write("Callouts", "IllegalCampfireOnPublicBeach", true); written.Add("IllegalCampfireOnPublicBeach");
            ini.Write("Callouts", "IllegalProstitution", true); written.Add("IllegalProstitution");
            ini.Write("Callouts", "IntoxicatedIndividual", true); written.Add("IntoxicatedIndividual");
            ini.Write("Callouts", "PossibleProstitution", true); written.Add("PossibleProstitution");
            ini.Write("Callouts", "PublicDisturbance", true); written.Add("PublicDisturbance");
            ini.Write("Callouts", "RefuseToLeave", true); written.Add("RefuseToLeave");
            ini.Write("Callouts", "Soliciting", true); written.Add("Soliciting");
            ini.Write("Callouts", "TrespassingOnPrivateProperty", true); written.Add("TrespassingOnPrivateProperty");
            ini.Write("Callouts", "TrespassingOnRailRoadProperty", true); written.Add("TrespassingOnRailRoadProperty");
            ini.Write("Callouts", "_911HangUp", true); written.Add("_911HangUp");
            ini.Write("Callouts", "TrespassingOnConstructionProperty", false); written.Add("TrespassingOnConstructionProperty");
            ini.Write("Callouts", "LostIndividual", true); written.Add("LostIndividual");
            ini.Write("Callouts", "UnauthorizedAccessMovieStudio", true); written.Add("UnauthorizedAccessMovieStudio");
            ini.Write("Callouts", "DeadBody", true); written.Add("DeadBody");
            ini.Write("Callouts", "SolicitingDelPerro", true); written.Add("SolicitingDelPerro");
            ini.Write("Callouts", "StolenEmergencyVehicle", true); written.Add("StolenEmergencyVehicle");
            ini.Write("Callouts", "TrespassingOnSchoolGrounds", true); written.Add("TrespassingOnSchoolGrounds");
            ini.Write("Callouts", "PersonOnTheHighway", true); written.Add("PersonOnTheHighway");
            ini.Write("Callouts", "StolenConstructionEquipment", true); written.Add("StolenConstructionEquipment");
            ini.Write("Callouts", "DomesticDisturbance", true); written.Add("DomesticDisturbance");
            ini.Write("Callouts", "StolenMilitaryEquipment", true); written.Add("StolenMilitaryEquipment");
            ini.Write("Callouts", "MovieHopping", false); written.Add("MovieHopping");
            ini.Write("Callouts", "Stalking", false); written.Add("Stalking");
            ini.Write("Callouts", "PurpleAlert", true); written.Add("PurpleAlert");
            ini.Write("Callouts", "PeepingTom", true); written.Add("PeepingTom");
            ini.Write("Callouts", "TheTacoDispute", false); written.Add("TheTacoDispute");
            ini.Write("Callouts", "SuspiciousPerson", false); written.Add("SuspiciousPerson");
            ini.Write("Callouts", "PrankCall", true); written.Add("PrankCall");
            ini.Write("Callouts", "InjuredPerson", true); written.Add("InjuredPerson");
            ini.Write("Callouts", "PersonCarryingAnExplosiveWeapon", true); written.Add("PersonCarryingAnExplosiveWeapon");
            ini.Write("Callouts", "HomelessPerson", true); written.Add("HomelessPerson");
            ini.Write("Callouts", "DomesticDisturbanceGrapeseed", true); written.Add("DomesticDisturbanceGrapeseed");
            ini.Write("Callouts", "DomesticDistrubancePaletoBay", true); written.Add("DomesticDistrubancePaletoBay");
            ini.Write("Callouts", "DomesticDisturbanceHarmony", true); written.Add("DomesticDisturbanceHarmony");
            ini.Write("Callouts", "DomesticDistrubancePaletoBay", true); written.Add("DomesticDistrubancePaletoBay");
            ini.Write("Callouts", "PublicOrdinanceEasterEgg1", true); written.Add("PublicOrdinanceEasterEgg1");
            ini.Write("Callouts", "PublicOrdinanceEasterEgg2", true); written.Add("PublicOrdinanceEasterEgg2");
            ini.Write("Callouts", "AbandonedCarOnRailroadTracks", true); written.Add("AbandonedCarOnRailroadTracks");
            ini.Write("Callouts", "BicycleBlockingRoadway", true); written.Add("BicycleBlockingRoadway");
            ini.Write("Callouts", "StolenMoneyTruck", true); written.Add("StolenMoneyTruck");
            ini.Write("Callouts", "MaritalDispute", true); written.Add("MaritalDispute");
            ini.Write("Callouts", "SupervisorRequested", true); written.Add("SupervisorRequested");
            ini.Write("Callouts", "TrespassingOnCasinoTrack", true); written.Add("TrespassingOnCasinoTrack");
            ini.Write("Callouts", "SquattersTrespassingOnAbandonedMotelProperty", true); written.Add("SquattersTrespassingOnAbandonedMotelProperty");

            ini.Write("Settings", "HelpMessages", true); written.Add("HelpMessages");
            ini.Write("Settings", "MissionMessages", true); written.Add("MissionMessages");

            ini.Write("Keys", "EndCall", Keys.End); written.Add("EndCall");
            ini.Write("Keys", "Dialog", Keys.Y); written.Add("Dialog");
            ini.Write("Keys", "CallCoronerKey", Keys.Multiply); written.Add("CallCoronerKey");
            ini.Write("Keys", "CallTowTruckKey", Keys.Divide); written.Add("CallTowTruckKey");
            ini.Write("Keys", "CallAmbulanceKey", Keys.Add); written.Add("CallAmbulanceKey");
            ini.Write("Keys", "CallBackUpUnitKey", Keys.OemMinus); written.Add("CallBackUpUnitKey");

            ini.Write("Settings", "OfficerPlayerName", ""); written.Add("OfficerPlayerName");
            ini.Write("Settings", "ProstitutionWorkerBlipName", "Worker - Talk"); written.Add("ProstitutionWorkerBlipName");
            ini.Write("Settings", "ProstitutionCustomerBlipName", "Customer - Talk"); written.Add("ProstitutionCustomerBlipName");
            ini.Write("Settings", "ProstitutionOfficerBlipName", "Undercover - Reveal"); written.Add("ProstitutionOfficerBlipName");
            ini.Write("Settings", "EnableFloatingMarkers", true); written.Add("EnableFloatingMarkers");
            ini.Write("Settings", "EnableHudTaskMessages", true); written.Add("EnableHudTaskMessages");
            ini.Write("Settings", "ProstitutionTaskWorkerText", "Task: Speak to the worker ({0})"); written.Add("ProstitutionTaskWorkerText");
            ini.Write("Settings", "ProstitutionTaskCustomerText", "Task: Speak to the customer ({0})"); written.Add("ProstitutionTaskCustomerText");
            ini.Write("Settings", "ProstitutionTaskOfficerText", "Task: Prompt the undercover officer ({0})"); written.Add("ProstitutionTaskOfficerText");
            ini.Write("Settings", "ProstitutionTaskHandleText", "Task: Handle the situation as you see fit"); written.Add("ProstitutionTaskHandleText");
            ini.Write("Settings", "Language", "en"); written.Add("Language");
            ini.Write("Settings", "ConsoleCommandHelp", false); written.Add("ConsoleCommandHelp");
            ini.Write("Settings", "EnableDebugLogging", false); written.Add("EnableDebugLogging");
            ini.Write("Settings", "PoliceAmbush", true); written.Add("PoliceAmbush");
            ini.Write("Settings", "PolicingRedefinedWarningShown", true); written.Add("PolicingRedefinedWarningShown");
            ini.Write("Settings", "WarningDisclaimerShown", true); written.Add("WarningDisclaimerShown");
            ini.Write("Settings", "SuspiciousActivity", true); written.Add("SuspiciousActivity");

                // Reflectively write any other properties that weren't explicitly written above
            var type = typeof(Settings);
            var props = type.GetProperties(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (var p in props)
            {
                try
                {
                    if (written.Contains(p.Name)) continue;
                    if (p.PropertyType == typeof(bool))
                    {
                        var val = (bool)p.GetValue(null);
                        ini.Write("Callouts", p.Name, val);
                        written.Add(p.Name);
                    }
                    else if (p.PropertyType == typeof(Keys))
                    {
                        var val = (Keys)p.GetValue(null);
                        ini.Write("Keys", p.Name, val);
                        written.Add(p.Name);
                    }
                    else if (p.PropertyType == typeof(string))
                    {
                        var val = (string)p.GetValue(null);
                        ini.Write("Settings", p.Name, val ?? string.Empty);
                        written.Add(p.Name);
                    }
                }
                catch { }
            }

            if (Settings.EnableDebugLogging)
            {
                Game.Console.Print("[LOG]: Config file written successfully.");
                Game.LogTrivial("Config for JMCalloutsRemastered written successfully.");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            } 
        }

        public static readonly string PluginVersion = "5.2.5.0";
    }
}