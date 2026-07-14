using System.Windows.Forms;
using System.Xml;
using Rage;
using Newtonsoft.Json;
using System.IO;
using System.Text;
using System.Reflection;
using System.Collections.Generic;
using System.Globalization;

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
        internal static bool Stalking { get; set; } = false;
        internal static bool PurpleAlert { get; set; } = true;
        internal static bool PeepingTom { get; set; } = true;
        internal static bool TheTacoDispute { get; set; } = false; // Disabled for a complete rewrite //
        internal static bool SuspiciousPerson { get; set; } = false;
        internal static bool FirstAmendmentAuditors { get; set; } = true;
        internal static bool PrankCall { get; set; } = true;
        internal static bool InjuredPerson { get; set; } = true;
        internal static bool PersonCarryingAnExplosiveWeapon { get; set; } = true;
        internal static bool BountyHunterRequiringAssistance { get; set; } = false;
        internal static bool HomelessPerson { get; set; } = true;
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
        internal static bool PoliceAmbush { get; set; } = true;
        internal static bool ProstitutionSting { get; set; } = true;
        internal static bool SuspiciousActivity { get; set; } = true;
        internal static bool HelpMessages { get; set; } = true;
        internal static bool MissionMessages { get; set; } = false;
        internal static bool ConsoleCommandHelp { get; set; } = false;
        internal static bool EnableDebugLogging { get; set; } = false;
        internal static bool PolicingRedefinedWarningShown { get; set; } = true;
        internal static bool WarningDisclaimerShown { get; set; } = true;
        internal static bool EndCalloutAutomatically { get; set; } = true; // Requested by user on LCPDFR. Don't know why they requested it. It's whatever.
        internal static bool EnableFloatingMarkers { get; set; } = true;
        internal static bool EnableHudTaskMessages { get; set; } = true;
        internal static Keys EndCall { get; set; } = Keys.End;
        internal static Keys Dialog { get; set; } = Keys.Y; 
        internal static Keys CallCoronerKey { get; set; } = Keys.Divide;
        internal static Keys CallTowTruckKey { get; set; } = Keys.Multiply;
        internal static Keys CallAmbulanceKey { get; set; } = Keys.Add; // Key to call an ambulance, default is Add key on the numpad //
        internal static Keys CallBackUpUnitKey { get; set; } = Keys.Subtract; // Key to call a backup unit, default is Subtract key on the numpad //
        internal static string AIOfficerName { get; set; } = "Officer McJackelson";
        internal static string Rank { get; set; } = "Sergeant";
        internal static string OfficerPlayerName { get; set; } = "Chickensoup";
        internal static string ProstitutionWorkerBlipName { get; set; } = "Worker - Talk";
        internal static string ProstitutionCustomerBlipName { get; set; } = "Customer - Talk";
        internal static string ProstitutionOfficerBlipName { get; set; } = "Undercover - Reveal";
        internal static string Language { get; set; } = "en";
        internal static string ProstitutionTaskWorkerText { get; set; } = "Task: Speak to the worker ({0})";
        internal static string ProstitutionTaskCustomerText { get; set; } = "Task: Speak to the customer ({0})";
        internal static string ProstitutionTaskOfficerText { get; set; } = "Task: Prompt the undercover officer ({0})";
        internal static string ProstitutionTaskHandleText { get; set; } = "Task: Handle the situation as you see fit";
        internal static bool PacificBankHeist { get; set; } = false; // Disabled until a fix is made //
        internal static bool isSubtitlesEnabled { get; set; } = true; // Enable/Disabled subtitles //

        // Exposed RefuseToPay settings (configurable via INI)
        internal static double RefuseToPay_AggressiveFleeProbability { get; set; } = 0.6;
        internal static double RefuseToPay_AggressiveFightProbability { get; set; } = 0.4;
        internal static double RefuseToPay_IntoxicatedCallEmsProbability { get; set; } = 0.5;

        internal static void LoadSettings()
        {
            Game.Console.Print("[LOG]: Loading config file from JM Callouts Remastered.");
            var ini = new InitializationFile("Plugins\\LSPDFR\\JMCalloutsRemastered\\JMCalloutsRemastered.ini");
            ini.ReCreate();
            Game.LogTrivial("Initializing Config for JMCalloutsRemastered....");

            var handled = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            // [Callouts] Section - Explicit reads (preserve defaults and backward compatibility)
            Settings.CodeKaren = ini.ReadBoolean("Callouts", "CodeKaren", true); handled.Add(nameof(CodeKaren));
            Settings.IllegalCampfireOnPublicBeach = ini.ReadBoolean("Callouts", "IllegalCampfireOnPublicBeach", true); handled.Add(nameof(IllegalCampfireOnPublicBeach));
            Settings.IllegalProstitution = ini.ReadBoolean("Callouts", "IllegalProstitution", true); handled.Add(nameof(IllegalProstitution));
            Settings.IntoxicatedIndividual = ini.ReadBoolean("Callouts", "IntoxicatedIndividual", true); handled.Add(nameof(IntoxicatedIndividual));
            Settings.PossibleProstitution = ini.ReadBoolean("Callouts", "PossibleProstitution", true); handled.Add(nameof(PossibleProstitution));
            Settings.PublicDisturbance = ini.ReadBoolean("Callouts", "PublicDisturbance", true); handled.Add(nameof(PublicDisturbance));
            Settings.RefuseToLeave = ini.ReadBoolean("Callouts", "RefuseToLeave", true); handled.Add(nameof(RefuseToLeave));
            Settings.RefuseToPay = ini.ReadBoolean("Callouts", "RefuseToPay", true); handled.Add(nameof(RefuseToPay));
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
            Settings.AbandonedCarOnRailroadTracks = ini.ReadBoolean("Callouts", "AbandonedCarOnRailRoadTracks", true); handled.Add(nameof(AbandonedCarOnRailroadTracks));
            Settings.Stalking = ini.ReadBoolean("Callouts", "Stalking", false); handled.Add(nameof(Stalking));
            Settings.PurpleAlert = ini.ReadBoolean("Callouts", "PurpleAlert", true); handled.Add(nameof(PurpleAlert));
            Settings.PeepingTom = ini.ReadBoolean("Callouts", "PeepingTom", true); handled.Add(nameof(PeepingTom));
            Settings.TheTacoDispute = ini.ReadBoolean("Callouts", "TheTacoDispute", false); handled.Add(nameof(TheTacoDispute));
            Settings.SuspiciousPerson = ini.ReadBoolean("Callouts", "SuspiciousPerson", false); handled.Add(nameof(SuspiciousPerson));
            Settings.FirstAmendmentAuditors = ini.ReadBoolean("Callouts", "FirstAmendmentAuditors", true); handled.Add(nameof(FirstAmendmentAuditors));
            Settings.PrankCall = ini.ReadBoolean("Callouts", "PrankCall", true); handled.Add(nameof(PrankCall));
            Settings.InjuredPerson = ini.ReadBoolean("Callouts", "InjuredPerson", true); handled.Add(nameof(InjuredPerson));
            Settings.PersonCarryingAnExplosiveWeapon = ini.ReadBoolean("Callouts", "PersonCarryingAnExplosiveWeapon", true); handled.Add(nameof(PersonCarryingAnExplosiveWeapon));
            Settings.BountyHunterRequiringAssistance = ini.ReadBoolean("Callouts", "BountyHunterRequiringAssistance", false); handled.Add(nameof(BountyHunterRequiringAssistance));
            Settings.HomelessPerson = ini.ReadBoolean("Callouts", "HomelessPerson", true); handled.Add(nameof(HomelessPerson));
            Settings.DomesticDisturbanceGrapeseed = ini.ReadBoolean("Callouts", "DomesticDisturbanceGrapeseed", true); handled.Add(nameof(DomesticDisturbanceGrapeseed));
            Settings.DomesticDistrubancePaletoBay = ini.ReadBoolean("Callouts", "DomesticDistrubancePaletoBay", true); handled.Add(nameof(DomesticDistrubancePaletoBay));
            Settings.DomesticDisturbanceHarmony = ini.ReadBoolean("Callouts", "DomesticDisturbanceHarmony", true); handled.Add(nameof(DomesticDisturbanceHarmony));
            Settings.DomesticDisturbanceSandyShores = ini.ReadBoolean("Callouts", "DomesticDisturbanceSandyShores", true); handled.Add(nameof(DomesticDisturbanceSandyShores));
            Settings.PublicOrdinanceEasterEgg1 = ini.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg1", true); handled.Add(nameof(PublicOrdinanceEasterEgg1));
            Settings.PublicOrdinanceEasterEgg2 = ini.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg2", true); handled.Add(nameof(PublicOrdinanceEasterEgg2));
            Settings.BicycleBlockingRoadway = ini.ReadBoolean("Callouts", "BicycleBlockingRoadway", true); handled.Add(nameof(BicycleBlockingRoadway));
            Settings.StolenMoneyTruck = ini.ReadBoolean("Callouts", "StolenMoneyTruck", true); handled.Add(nameof(StolenMoneyTruck));
            Settings.MaritalDispute = ini.ReadBoolean("Callouts", "MaritalDispute", true); handled.Add(nameof(MaritalDispute));
            Settings.SupervisorRequested = ini.ReadBoolean("Callouts", "SupervisorRequested", true); handled.Add(nameof(SupervisorRequested));
            Settings.OfficerInvolvedShooting = ini.ReadBoolean("Callouts", "OfficerInvolvedShooting", true); handled.Add(nameof(OfficerInvolvedShooting));
            Settings.TrespassingOnCasinoTrack = ini.ReadBoolean("Callouts", "TrespassingOnCasinoTrack", true); handled.Add(nameof(TrespassingOnCasinoTrack));
            Settings.SquattersTrespassingOnAbandonedMotelProperty = ini.ReadBoolean("Callouts", "SquattersTrespassingOnAbandonedMotelProperty", true); handled.Add(nameof(SquattersTrespassingOnAbandonedMotelProperty));
            Settings.PoliceAmbush = ini.ReadBoolean("Callouts", "PoliceAmbush", true); handled.Add(nameof(PoliceAmbush));
            Settings.ProstitutionSting = ini.ReadBoolean("Callouts", "ProstitutionSting", true); handled.Add(nameof(ProstitutionSting));
            Settings.SuspiciousActivity = ini.ReadBoolean("Callouts", "SuspiciousActivity", true); handled.Add(nameof(SuspiciousActivity));
            Settings.PacificBankHeist = ini.ReadBoolean("Callouts", "PacificBankHeist", false); handled.Add(nameof(PacificBankHeist));

            // [Settings] Section
            Settings.HelpMessages = ini.ReadBoolean("Settings", "HelpMessages", true); handled.Add(nameof(HelpMessages));
            Settings.MissionMessages = ini.ReadBoolean("Settings", "MissionMessages", false); handled.Add(nameof(MissionMessages));
            Settings.ConsoleCommandHelp = ini.ReadBoolean("Settings", "ConsoleCommandHelp", false); handled.Add(nameof(ConsoleCommandHelp));
            Settings.EnableDebugLogging = ini.ReadBoolean("Settings", "EnableDebugLogging", false); handled.Add(nameof(EnableDebugLogging));
            Settings.PolicingRedefinedWarningShown = ini.ReadBoolean("Settings", "PolicingRedefinedWarningShown", true); handled.Add(nameof(PolicingRedefinedWarningShown));
            Settings.WarningDisclaimerShown = ini.ReadBoolean("Settings", "WarningDisclaimerShown", true); handled.Add(nameof(WarningDisclaimerShown));
            Settings.EndCalloutAutomatically = ini.ReadBoolean("Settings", "EndCalloutAutomatically", true); handled.Add(nameof(EndCalloutAutomatically));
            Settings.EnableFloatingMarkers = ini.ReadBoolean("Settings", "EnableFloatingMarkers", true); handled.Add(nameof(EnableFloatingMarkers));
            Settings.EnableHudTaskMessages = ini.ReadBoolean("Settings", "EnableHudTaskMessages", true); handled.Add(nameof(EnableHudTaskMessages));
            Settings.OfficerPlayerName = ini.ReadString("Settings", "OfficerPlayerName", "Chickensoup"); handled.Add(nameof(OfficerPlayerName));
            Settings.ProstitutionWorkerBlipName = ini.ReadString("Settings", "ProstitutionWorkerBlipName", "Worker - Talk"); handled.Add(nameof(ProstitutionWorkerBlipName));
            Settings.ProstitutionCustomerBlipName = ini.ReadString("Settings", "ProstitutionCustomerBlipName", "Customer - Talk"); handled.Add(nameof(ProstitutionCustomerBlipName));
            Settings.ProstitutionOfficerBlipName = ini.ReadString("Settings", "ProstitutionOfficerBlipName", "Undercover - Reveal"); handled.Add(nameof(ProstitutionOfficerBlipName));
            Settings.ProstitutionTaskWorkerText = ini.ReadString("Settings", "ProstitutionTaskWorkerText", "Task: Speak to the worker ({0})"); handled.Add(nameof(ProstitutionTaskWorkerText));
            Settings.ProstitutionTaskCustomerText = ini.ReadString("Settings", "ProstitutionTaskCustomerText", "Task: Speak to the customer ({0})"); handled.Add(nameof(ProstitutionTaskCustomerText));
            Settings.ProstitutionTaskOfficerText = ini.ReadString("Settings", "ProstitutionTaskOfficerText", "Task: Prompt the undercover officer ({0})"); handled.Add(nameof(ProstitutionTaskOfficerText));
            Settings.ProstitutionTaskHandleText = ini.ReadString("Settings", "ProstitutionTaskHandleText", "Task: Handle the situation as you see fit"); handled.Add(nameof(ProstitutionTaskHandleText));
            Settings.Language = ini.ReadString("Settings", "Localization", "en"); handled.Add(nameof(Language));
            Settings.isSubtitlesEnabled = ini.ReadBoolean("Settings", "IsSubtitlesEnabled", true); handled.Add(nameof(isSubtitlesEnabled));

            // [RefuseToPay] Section - new tunable settings
            try
            {
                var fleeStr = ini.ReadString("RefuseToPay", "AggressiveFleeProbability", Settings.RefuseToPay_AggressiveFleeProbability.ToString(CultureInfo.InvariantCulture));
                if (double.TryParse(fleeStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var fleeVal))
                    Settings.RefuseToPay_AggressiveFleeProbability = fleeVal;
                handled.Add(nameof(RefuseToPay_AggressiveFleeProbability));

                var fightStr = ini.ReadString("RefuseToPay", "AggressiveFightProbability", Settings.RefuseToPay_AggressiveFightProbability.ToString(CultureInfo.InvariantCulture));
                if (double.TryParse(fightStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var fightVal))
                    Settings.RefuseToPay_AggressiveFightProbability = fightVal;
                handled.Add(nameof(RefuseToPay_AggressiveFightProbability));

                var emsStr = ini.ReadString("RefuseToPay", "IntoxicatedCallEmsProbability", Settings.RefuseToPay_IntoxicatedCallEmsProbability.ToString(CultureInfo.InvariantCulture));
                if (double.TryParse(emsStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var emsVal))
                    Settings.RefuseToPay_IntoxicatedCallEmsProbability = emsVal;
                handled.Add(nameof(RefuseToPay_IntoxicatedCallEmsProbability));
            }
            catch { }

            // [Keys] Section
            Settings.EndCall = ini.ReadEnum<Keys>("Keys", "EndCall", Keys.End); handled.Add(nameof(EndCall));
            Settings.Dialog = ini.ReadEnum<Keys>("Keys", "Dialog", Keys.Y); handled.Add(nameof(Dialog));
            Settings.CallCoronerKey = ini.ReadEnum<Keys>("Keys", "CallCoronerKey", Keys.Divide); handled.Add(nameof(CallCoronerKey));
            Settings.CallTowTruckKey = ini.ReadEnum<Keys>("Keys", "CallTowTruckKey", Keys.Multiply); handled.Add(nameof(CallTowTruckKey));
            Settings.CallAmbulanceKey = ini.ReadEnum<Keys>("Keys", "CallAmbulanceKey", Keys.Add); handled.Add(nameof(CallAmbulanceKey));
            Settings.CallBackUpUnitKey = ini.ReadEnum<Keys>("Keys", "CallBackUpUnitKey", Keys.Subtract); handled.Add(nameof(CallBackUpUnitKey));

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
                        string defaultVal = (string)p.GetValue(null) ?? string.Empty;
                        var read = ini.ReadString("Settings", p.Name, defaultVal);
                        p.SetValue(null, read);
                    }
                }
                catch { }
            }

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered LOG]: Settings loaded successfully.");
                LoggingManager.Log("Settings loaded successfully.");
            }
        }

        internal static void WriteConfig()
        {
            var ini = new InitializationFile("Plugins\\LSPDFR\\JMCalloutsRemastered\\JMCalloutsRemastered.ini");

            ini.ReCreate();

            var written = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            // [Callouts] Section - Explicit writes (preserve current layout)
            ini.Write("Callouts", "IntoxicatedIndividual", Settings.IntoxicatedIndividual); written.Add("IntoxicatedIndividual");
            ini.Write("Callouts", "_911HangUp", Settings._911HangUp); written.Add("_911HangUp");
            ini.Write("Callouts", "CodeKaren", Settings.CodeKaren); written.Add("CodeKaren");
            ini.Write("Callouts", "IllegalCampfireOnPublicBeach", Settings.IllegalCampfireOnPublicBeach); written.Add("IllegalCampfireOnPublicBeach");
            ini.Write("Callouts", "IllegalProstitution", Settings.IllegalProstitution); written.Add("IllegalProstitution");
            ini.Write("Callouts", "LostIndividual", Settings.LostIndividual); written.Add("LostIndividual");
            ini.Write("Callouts", "PossibleProstitution", Settings.PossibleProstitution); written.Add("PossibleProstitution");
            ini.Write("Callouts", "PublicDisturbance", Settings.PublicDisturbance); written.Add("PublicDisturbance");
            ini.Write("Callouts", "RefuseToLeave", Settings.RefuseToLeave); written.Add("RefuseToLeave");
            ini.Write("Callouts", "RefuseToPay", Settings.RefuseToPay); written.Add("RefuseToPay");
            ini.Write("Callouts", "Soliciting", Settings.Soliciting); written.Add("Soliciting");
            ini.Write("Callouts", "TrespassingOnConstructionProperty", Settings.TrespassingOnConstructionProperty); written.Add("TrespassingOnConstructionProperty");
            ini.Write("Callouts", "TrespassingOnPrivateProperty", Settings.TrespassingOnPrivateProperty); written.Add("TrespassingOnPrivateProperty");
            ini.Write("Callouts", "TrespassingOnRailRoadProperty", Settings.TrespassingOnRailRoadProperty); written.Add("TrespassingOnRailRoadProperty");
            ini.Write("Callouts", "UnauthorizedAccessMovieStudio", Settings.UnauthorizedAccessMovieStudio); written.Add("UnauthorizedAccessMovieStudio");
            ini.Write("Callouts", "DeadBody", Settings.DeadBody); written.Add("DeadBody");
            ini.Write("Callouts", "StolenEmergencyVehicle", Settings.StolenEmergencyVehicle); written.Add("StolenEmergencyVehicle");
            ini.Write("Callouts", "TrespassingOnSchoolGrounds", Settings.TrespassingOnSchoolGrounds); written.Add("TrespassingOnSchoolGrounds");
            ini.Write("Callouts", "PersonOnTheHighway", Settings.PersonOnTheHighway); written.Add("PersonOnTheHighway");
            ini.Write("Callouts", "StolenConstructionEquipment", Settings.StolenConstructionEquipment); written.Add("StolenConstructionEquipment");
            ini.Write("Callouts", "DomesticDisturbance", Settings.DomesticDisturbance); written.Add("DomesticDisturbance");
            ini.Write("Callouts", "MovieHopping", Settings.MovieHopping); written.Add("MovieHopping");
            ini.Write("Callouts", "StolenMilitaryEquipment", Settings.StolenMilitaryEquipment); written.Add("StolenMilitaryEquipment");
            ini.Write("Callouts", "AbandonedCarOnRailroadTracks", Settings.AbandonedCarOnRailroadTracks); written.Add("AbandonedCarOnRailroadTracks");
            ini.Write("Callouts", "Stalking", Settings.Stalking); written.Add("Stalking");
            ini.Write("Callouts", "PurpleAlert", Settings.PurpleAlert); written.Add("PurpleAlert");
            ini.Write("Callouts", "PeepingTom", Settings.PeepingTom); written.Add("PeepingTom");
            ini.Write("Callouts", "TheTacoDispute", Settings.TheTacoDispute); written.Add("TheTacoDispute");
            ini.Write("Callouts", "SuspiciousPerson", Settings.SuspiciousPerson); written.Add("SuspiciousPerson");
            ini.Write("Callouts", "FirstAmendmentAuditors", Settings.FirstAmendmentAuditors); written.Add("FirstAmendmentAuditors");
            ini.Write("Callouts", "PrankCall", Settings.PrankCall); written.Add("PrankCall");
            ini.Write("Callouts", "InjuredPerson", Settings.InjuredPerson); written.Add("InjuredPerson");
            ini.Write("Callouts", "PersonCarryingAnExplosiveWeapon", Settings.PersonCarryingAnExplosiveWeapon); written.Add("PersonCarryingAnExplosiveWeapon");
            ini.Write("Callouts", "HomelessPerson", Settings.HomelessPerson); written.Add("HomelessPerson");
            ini.Write("Callouts", "DomesticDisturbanceGrapeseed", Settings.DomesticDisturbanceGrapeseed); written.Add("DomesticDisturbanceGrapeseed");
            ini.Write("Callouts", "DomesticDistrubancePaletoBay", Settings.DomesticDistrubancePaletoBay); written.Add("DomesticDistrubancePaletoBay");
            ini.Write("Callouts", "DomesticDisturbanceHarmony", Settings.DomesticDisturbanceHarmony); written.Add("DomesticDisturbanceHarmony");
            ini.Write("Callouts", "DomesticDisturbanceSandyShores", Settings.DomesticDisturbanceSandyShores); written.Add("DomesticDisturbanceSandyShores");
            ini.Write("Callouts", "PublicOrdinanceEasterEgg1", Settings.PublicOrdinanceEasterEgg1); written.Add("PublicOrdinanceEasterEgg1");
            ini.Write("Callouts", "PublicOrdinanceEasterEgg2", Settings.PublicOrdinanceEasterEgg2); written.Add("PublicOrdinanceEasterEgg2");
            ini.Write("Callouts", "BicycleBlockingRoadway", Settings.BicycleBlockingRoadway); written.Add("BicycleBlockingRoadway");
            ini.Write("Callouts", "StolenMoneyTruck", Settings.StolenMoneyTruck); written.Add("StolenMoneyTruck");
            ini.Write("Callouts", "MaritalDispute", Settings.MaritalDispute); written.Add("MaritalDispute");
            ini.Write("Callouts", "SupervisorRequested", Settings.SupervisorRequested); written.Add("SupervisorRequested");
            ini.Write("Callouts", "OfficerInvolvedShooting", Settings.OfficerInvolvedShooting); written.Add("OfficerInvolvedShooting");
            ini.Write("Callouts", "SolicitingDelPerro", Settings.SolicitingDelPerro); written.Add("SolicitingDelPerro");
            ini.Write("Callouts", "TrespassingOnCasinoTrack", Settings.TrespassingOnCasinoTrack); written.Add("TrespassingOnCasinoTrack");
            ini.Write("Callouts", "SquattersTrespassingOnAbandonedMotelProperty", Settings.SquattersTrespassingOnAbandonedMotelProperty); written.Add("SquattersTrespassingOnAbandonedMotelProperty");
            ini.Write("Callouts", "PoliceAmbush", Settings.PoliceAmbush); written.Add("PoliceAmbush");
            ini.Write("Callouts", "ProstitutionSting", Settings.ProstitutionSting); written.Add("ProstitutionSting");
            ini.Write("Callouts", "PacificBankHeist", Settings.PacificBankHeist); written.Add("PacificBankHeist");
            ini.Write("Callouts", "SuspiciousActivity", Settings.SuspiciousActivity); written.Add("SuspiciousActivity");

            // [Settings] Section
            ini.Write("Settings", "HelpMessages", Settings.HelpMessages); written.Add("HelpMessages");
            ini.Write("Settings", "OfficerPlayerName", Settings.OfficerPlayerName); written.Add("OfficerPlayerName");
            ini.Write("Settings", "MissionMessages", Settings.MissionMessages); written.Add("MissionMessages");
            ini.Write("Settings", "ConsoleCommandHelp", Settings.ConsoleCommandHelp); written.Add("ConsoleCommandHelp");
            ini.Write("Settings", "EnableDebugLogging", Settings.EnableDebugLogging); written.Add("EnableDebugLogging");
            ini.Write("Settings", "PolicingRedefinedWarningShown", Settings.PolicingRedefinedWarningShown); written.Add("PolicingRedefinedWarningShown");
            ini.Write("Settings", "WarningDisclaimerShown", Settings.WarningDisclaimerShown); written.Add("WarningDisclaimerShown");
            ini.Write("Settings", "ProstitutionWorkerBlipName", Settings.ProstitutionWorkerBlipName); written.Add("ProstitutionWorkerBlipName");
            ini.Write("Settings", "ProstitutionCustomerBlipName", Settings.ProstitutionCustomerBlipName); written.Add("ProstitutionCustomerBlipName");
            ini.Write("Settings", "ProstituttionOfficerBlipName", Settings.ProstitutionOfficerBlipName); written.Add("ProstitutionOfficerBlipName");
            ini.Write("Settings", "EnableFloatingMarkers", Settings.EnableFloatingMarkers); written.Add("EnableFloatingMarkers");
            ini.Write("Settings", "Localization", Settings.Language); written.Add("Language");
            ini.Write("Settings", "EndCalloutAutomatically", Settings.EndCalloutAutomatically); written.Add("EndCalloutAutomatically");
            ini.Write("Settings", "IsSubtitlesEnabled", Settings.isSubtitlesEnabled); written.Add("IsSubtitlesEnabled");

            // [RefuseToPay] Section - write tunable settings
            ini.Write("RefuseToPay", "AggressiveFleeProbability", Settings.RefuseToPay_AggressiveFleeProbability.ToString(CultureInfo.InvariantCulture)); written.Add(nameof(RefuseToPay_AggressiveFleeProbability));
            ini.Write("RefuseToPay", "AggressiveFightProbability", Settings.RefuseToPay_AggressiveFightProbability.ToString(CultureInfo.InvariantCulture)); written.Add(nameof(RefuseToPay_AggressiveFightProbability));
            ini.Write("RefuseToPay", "IntoxicatedCallEmsProbability", Settings.RefuseToPay_IntoxicatedCallEmsProbability.ToString(CultureInfo.InvariantCulture)); written.Add(nameof(RefuseToPay_IntoxicatedCallEmsProbability));

            // [Keys] Section
            ini.Write("Keys", "Dialog", Settings.Dialog); written.Add("Dialog");
            ini.Write("Keys", "EndCall", Settings.EndCall); written.Add("EndCall");
            ini.Write("Keys", "CallCoronerKey", Settings.CallCoronerKey); written.Add("CallCoronerKey");
            ini.Write("Keys", "CallTowTruckKey", Settings.CallTowTruckKey); written.Add("CallTowTruckKey");
            ini.Write("Keys", "CallAmbulanceKey", Settings.CallAmbulanceKey); written.Add("CallAmbulanceKey");
            ini.Write("Keys", "CallBackUpUnitKey", Settings.CallBackUpUnitKey); written.Add("CallBackUpUnitKey");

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
        }

        public static readonly string PluginVersion = "5.2.7.1";
    }
}