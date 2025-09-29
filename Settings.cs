using System.Windows.Forms;
using System.Xml;
using Rage;
using Newtonsoft.Json;
using System.IO;
using System.Text;

namespace JMCalloutsRemastered
{
    internal static class Settings
    {
        internal static bool IllegalCampfireOnPublicBeach { get; set; }
        internal static bool IllegalProstitution { get; set; }
        internal static bool IntoxicatedIndividual { get; set; }
        internal static bool _911HangUp { get; set; }
        internal static bool PossibleProstitution { get; set; }
        internal static bool PublicDisturbance { get; set; }
        internal static bool RefuseToPay { get; set; }
        internal static bool RefuseToLeave { get; set; }
        internal static bool Soliciting { get; set; }
        internal static bool TrespassingOnPrivateProperty { get; set; }
        internal static bool TrespassingOnRailRoadProperty { get; set; }
        internal static bool CodeKaren { get; set; }
        internal static bool TrespassingOnConstructionProperty { get; set; } = false;
        internal static bool LostIndividual { get; set; }
        internal static bool UnauthorizedAccessMovieStudio { get; set; }
        internal static bool DeadBody { get; set; }
        internal static bool SolicitingDelPerro { get; set; } = false;
        internal static bool StolenEmergencyVehicle { get; set; }
        internal static bool TrespassingOnSchoolGrounds { get; set; }
        internal static bool PersonOnTheHighway { get; set; }
        internal static bool StolenConstructionEquipment { get; set; }
        internal static bool DomesticDisturbance { get; set; }
        internal static bool StolenMilitaryEquipment { get; set; }
        internal static bool MovieHopping = false;
        internal static bool AbandonedVehicleOnRailRoadTracks { get; set; }
        internal static bool Stalking { get; set; }
        internal static bool PurpleAlert { get; set; }
        internal static bool PeepingTom { get; set; }
        internal static bool TheTacoDispute { get; set; }
        internal static bool SuspiciousPerson { get; set; } = false;
        internal static bool FirstAmendmentAuditors { get; set; } 
        internal static bool Rocketman { get; set; }
        internal static bool PrankCall { get; set; }
        internal static bool InjuredPerson { get; set; }
        internal static bool PersonCarryingAnExplosiveWeapon { get; set; }
        internal static bool BountyHunterRequiringAssistance { get; set; } = false;
        internal static bool HomelessPerson { get; set; }
        internal static bool DomesticDisturbanceGrapeseed { get; set; }
        internal static bool DomesticDistrubancePaletoBay { get; set; }
        internal static bool DomesticDisturbanceHarmony { get; set; }
        internal static bool DomesticDisturbanceSandyShores { get; set; }
        internal static bool PublicOrdinanceEasterEgg1 { get; set; }
        internal static bool PublicOrdinanceEasterEgg2 { get; set; }
        internal static bool AbandonedCarOnRailroadTracks { get; set; }
        internal static bool BicycleBlockingRoadway { get; set; }
        internal static bool StolenMoneyTruck { get; set; }
        internal static bool PersonWithAKnife { get; set; }
        internal static bool MaritalDispute { get; set; }
        internal static bool SupervisorRequested { get; set; }
        internal static bool OfficerInvolvedShooting { get; set; }
        internal static bool TrespassingOnCasinoTrack { get; set; }
        internal static bool OfficerNotResponding { get; set; }
        internal static bool SquattersTrespassingOnAbandonedMotelProperty { get; set; }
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
        internal static bool ConsoleCommandHelp { get; set; } 
        internal static bool EnableDebugLogging { get; set; }
        internal static bool BluelineDispatch { get; set; }
        internal static bool PoliceAmbush { get; set; }

        private static readonly string configPath = "plugis\\LSPDFR\\JMCalloutsRemastered\\JMCalloutsRemastered.ini";
        private static readonly string configVersion = "5.2.2.1";

        public static void EnsureConfigCreated()
        {
            if (!File.Exists(configPath))
            {
                var sb = new StringBuilder();
                sb.AppendLine("[General]");
                sb.AppendLine($"ConfigVersion={configVersion}");
                // Add other default settings here
                File.WriteAllText(configPath, sb.ToString());
            }
        }

        internal static void LoadSettings()
        {
            Game.Console.Print("[LOG]: Loading config file from JM Callouts Remastered.");
            var ini = new InitializationFile("Plugins\\LSPDFR\\JMCalloutsRemastered\\JMCalloutsRemastered.ini");
            ini.Create();
            Game.LogTrivial("Initializing Config for JMCalloutsRemastered....");

            Settings.CodeKaren = ini.ReadBoolean("Callouts", "CodeKaren", true);
            Settings.IllegalCampfireOnPublicBeach = ini.ReadBoolean("Callouts", "IllegalCampfireOnPublicBeach", true);
            Settings.IllegalProstitution = ini.ReadBoolean("Callouts", "IllegalProstitution", true);
            Settings.IntoxicatedIndividual = ini.ReadBoolean("Callouts", "IntoxicatedIndividual", true);
            Settings.PossibleProstitution = ini.ReadBoolean("Callouts", "PossibleProstitution", true);
            Settings.PublicDisturbance = ini.ReadBoolean("Callouts", "PublicDisturbance", true);
            Settings.RefuseToLeave = ini.ReadBoolean("Callouts", "RefuseToLeave", true);
            Settings.Soliciting = ini.ReadBoolean("Callouts", "Soliciting", true);
            Settings.TrespassingOnPrivateProperty = ini.ReadBoolean("Callouts", "TrespassingOnPrivateProperty", true);
            Settings.TrespassingOnRailRoadProperty = ini.ReadBoolean("Callouts", "TrespassingOnRailRoadProperty", true);
            Settings._911HangUp = ini.ReadBoolean("Callouts", "_911HangUp", true);
            Settings.TrespassingOnConstructionProperty = ini.ReadBoolean("Callouts", "TrespassingOnConstructionProperty", false);
            Settings.LostIndividual = ini.ReadBoolean("Callouts", "LostIndividual", true);
            Settings.UnauthorizedAccessMovieStudio = ini.ReadBoolean("Callouts", "UnauthorizedAccessMovieStudio", true);
            Settings.DeadBody = ini.ReadBoolean("Callouts", "DeadBody", true);
            Settings.SolicitingDelPerro = ini.ReadBoolean("Callouts", "SolicitingDelPerro", false);
            Settings.StolenEmergencyVehicle = ini.ReadBoolean("Callouts", "StolenEmergencyVehicle", true);
            Settings.TrespassingOnSchoolGrounds = ini.ReadBoolean("Callouts", "TrespassingOnSchoolGrounds", true);
            Settings.PersonOnTheHighway = ini.ReadBoolean("Callouts", "PersonOnTheHighway", true);
            Settings.StolenConstructionEquipment = ini.ReadBoolean("Callouts", "StolenConstructionEquipment", true);
            Settings.DomesticDisturbance = ini.ReadBoolean("Callouts", "DomesticDisturbance", true);
            Settings.StolenMilitaryEquipment = ini.ReadBoolean("Callouts", "StolenMilitaryEquipment", true);
            Settings.MovieHopping = ini.ReadBoolean("Callouts", "MovieHopping", false);
            Settings.Stalking = ini.ReadBoolean("Callouts", "Stalking", false);
            Settings.PurpleAlert = ini.ReadBoolean("Callouts", "PurpleAlert", true);
            Settings.PeepingTom = ini.ReadBoolean("Callouts", "PeepingTom", true);
            Settings.TheTacoDispute = ini.ReadBoolean("Callouts", "TheTacoDispute", true);
            Settings.SuspiciousPerson = ini.ReadBoolean("Callouts", "SuspiciousPerson", false);
            Settings.Rocketman = ini.ReadBoolean("Callouts", "Rocketman", true); ;
            Settings.PrankCall = ini.ReadBoolean("Callouts", "PrankCall", true);
            Settings.InjuredPerson = ini.ReadBoolean("Callouts", "InjuredPerson", true);
            Settings.PersonCarryingAnExplosiveWeapon = ini.ReadBoolean("Callouts", "PersonCarryingAnExplosiveWeapon", true);
            Settings.BountyHunterRequiringAssistance = ini.ReadBoolean("Callouts", "BountyHunterRequiringAssistance", false);
            Settings.HomelessPerson = ini.ReadBoolean("Callouts", "HomelessPerson", true);
            Settings.DomesticDisturbanceGrapeseed = ini.ReadBoolean("Callouts", "DomesticDisturbanceGrapeseed", true);
            Settings.DomesticDistrubancePaletoBay = ini.ReadBoolean("Callouts", "DomesticDistrubancePaletoBay", true);
            Settings.DomesticDisturbanceHarmony = ini.ReadBoolean("Callouts", "DomesticDisturbanceHarmony", true);
            Settings.DomesticDistrubancePaletoBay = ini.ReadBoolean("Callouts", "DomesticDistrubancePaletoBay", false);
            Settings.PublicOrdinanceEasterEgg1 = ini.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg1", true);
            Settings.PublicOrdinanceEasterEgg2 = ini.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg2", true);
            Settings.AbandonedCarOnRailroadTracks = ini.ReadBoolean("Callouts", "AbandonedCarOnRailroadTracks", true);
            Settings.BicycleBlockingRoadway = ini.ReadBoolean("Callouts", "BicycleBlockingRoadway", true);
            Settings.StolenMoneyTruck = ini.ReadBoolean("Callouts", "StolenMoneyTruck", true);
            Settings.MaritalDispute = ini.ReadBoolean("Callouts", "MaritalDispute", true);
            Settings.SupervisorRequested = ini.ReadBoolean("Callouts", "SupervisorRequested", true);
            Settings.TrespassingOnCasinoTrack = ini.ReadBoolean("Callouts", "TrespassingOnCasinoTrack", true);
            Settings.SquattersTrespassingOnAbandonedMotelProperty = ini.ReadBoolean("Callouts", "SquattersTrespassingOnAbandonedMotelProperty", true);
            Settings.HelpMessages = ini.ReadBoolean("Settings", "HelpMessages", true);
            Settings.MissionMessages = ini.ReadBoolean("Settings", "MissionMessages", true);
            Settings.EndCall = ini.ReadEnum<Keys>("Keys", "EndCall", Keys.End);
            Settings.Dialog = ini.ReadEnum<Keys>("Keys", "Dialog", Keys.Y); 
            Settings.CallCoronerKey = ini.ReadEnum<Keys>("Keys", "CallCoronerKey", Keys.Multiply);
            Settings.CallTowTruckKey = ini.ReadEnum<Keys>("Keys", "CallTowTruckKey", Keys.Divide);
            Settings.CallAmbulanceKey = ini.ReadEnum<Keys>("Keys", "CallAmbulanceKey", Keys.Add);
            Settings.CallBackUpUnitKey = ini.ReadEnum<Keys>("Keys", "CallBackUpUnitKey", Keys.OemMinus);
            Settings.OfficerPlayerName = ini.ReadString("Settings", "OfficerPlayerName", "");
            Settings.ConsoleCommandHelp = ini.ReadBoolean("Settings", "ConsoleCommandHelp", true);
            Settings.EnableDebugLogging = ini.ReadBoolean("Settings", "EnableDebugLogging", false);
            Settings.BluelineDispatch = ini.ReadBoolean("Settings", "BluelineDispatch", false);
            Settings.PoliceAmbush = ini.ReadBoolean("Settings", "PoliceAmbush", true);
        }

        internal static void WriteConfig()
        {
            var ini = new InitializationFile("plugins\\LSPDFR\\JMCalloutsRemastered\\JMCalloutsRemastered.ini");
            ini.Create();
            ini.Write("Callouts", "CodeKaren", true);
            ini.Write("Callouts", "IllegalCampfireOnPublicBeach", true);
            ini.Write("Callouts", "IllegalProstitution", true);
            ini.Write("Callouts", "IntoxicatedIndividual", true);
            ini.Write("Callouts", "PossibleProstitution", true);
            ini.Write("Callouts", "PublicDisturbance", true);
            ini.Write("Callouts", "RefuseToLeave", true);
            ini.Write("Callouts", "Soliciting", true);
            ini.Write("Callouts", "TrespassingOnPrivateProperty", true);
            ini.Write("Callouts", "TrespassingOnRailRoadProperty", true);
            ini.Write("Callouts", "_911HangUp", true);
            ini.Write("Callouts", "TrespassingOnConstructionProperty", false);
            ini.Write("Callouts", "LostIndividual", true);
            ini.Write("Callouts", "UnauthorizedAccessMovieStudio", true);
            ini.Write("Callouts", "DeadBody", true);
            ini.Write("Callouts", "SolicitingDelPerro", true);
            ini.Write("Callouts", "StolenEmergencyVehicle", true);
            ini.Write("Callouts", "TrespassingOnSchoolGrounds", true);
            ini.Write("Callouts", "PersonOnTheHighway", true);
            ini.Write("Callouts", "StolenConstructionEquipment", true);
            ini.Write("Callouts", "DomesticDisturbance", true);
            ini.Write("Callouts", "StolenMilitaryEquipment", true);
            ini.Write("Callouts", "MovieHopping", false);
            ini.Write("Callouts", "Stalking", false);
            ini.Write("Callouts", "PurpleAlert", true);
            ini.Write("Callouts", "PeepingTom", true);
            ini.Write("Callouts", "TheTacoDispute", true);
            ini.Write("Callouts", "SuspiciousPerson", false);
            ini.Write("Callouts", "Rocketman", true);
            ini.Write("Callouts", "PrankCall", true);
            ini.Write("Callouts", "InjuredPerson", true);
            ini.Write("Callouts", "PersonCarryingAnExplosiveWeapon", true);
            ini.Write("Callouts", "HomelessPerson", true);
            ini.Write("Callouts", "DomesticDisturbanceGrapeseed", true);
            ini.Write("Callouts", "DomesticDistrubancePaletoBay", true);
            ini.Write("Callouts", "DomesticDisturbanceHarmony", true);
            ini.Write("Callouts", "DomesticDistrubancePaletoBay", true);
            ini.Write("Callouts", "PublicOrdinanceEasterEgg1", true);
            ini.Write("Callouts", "PublicOrdinanceEasterEgg2", true);
            ini.Write("Callouts", "AbandonedCarOnRailroadTracks", true);
            ini.Write("Callouts", "BicycleBlockingRoadway", true);
            ini.Write("Callouts", "StolenMoneyTruck", true);
            ini.Write("Callouts", "MaritalDispute", true);
            ini.Write("Callouts", "SupervisorRequested", true);
            ini.Write("Callouts", "TrespassingOnCasinoTrack", true);
            ini.Write("Callouts", "SquattersTrespassingOnAbandonedMotelProperty", true);
            ini.Write("Settings", "HelpMessages", true);
            ini.Write("Settings", "MissionMessages", true);
            ini.Write("Keys", "EndCall", Keys.End);
            ini.Write("Keys", "Dialog", Keys.Y);
            ini.Write("Keys", "CallCoronerKey", Keys.Multiply);
            ini.Write("Keys", "CallTowTruckKey", Keys.Divide);
            ini.Write("Keys", "CallAmbulanceKey", Keys.Add);
            ini.Write("Keys", "CallBackUpUnitKey", Keys.OemMinus);
            ini.Write("Settings", "OfficerPlayerName", "");
            ini.Write("Settings", "ConsoleCommandHelp", false);
            ini.Write("Settings", "EnableDebugLogging", false);
            ini.Write("Settings", "BluelineDispatch", false);
            ini.Write("Settings", "PoliceAmbush", true);
            if (Settings.EnableDebugLogging)
            {
                Game.Console.Print("[LOG]: Config file written successfully.");
                Game.LogTrivial("Config for JMCalloutsRemastered written successfully.");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            ini.ReCreate();
        }

        public static readonly string PluginVersion = "5.2.2.1";
    }
}