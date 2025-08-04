using System.Windows.Forms;
using System.Xml;
using Rage;
using Newtonsoft.Json;

namespace JMCalloutsRemastered
{
    internal static class Settings
    {
        internal static bool IllegalCampfireOnPublicBeach = true;
        internal static bool IllegalProstitution = true;
        internal static bool IntoxicatedIndividual = true;
        internal static bool _911HangUp = true;
        internal static bool PossibleProstitution = true;
        internal static bool PublicDisturbance = true;
        internal static bool RefuseToPay = true;
        internal static bool RefuseToLeave = true;
        internal static bool Soliciting = true;
        internal static bool TrespassingOnPrivateProperty = true;
        internal static bool TrespassingOnRailRoadProperty = true;
        internal static bool CodeKaren = true;
        internal static bool TrespassingOnConstructionProperty = false;
        internal static bool LostIndividual = true;
        internal static bool UnauthorizedAccessMovieStudio = true;
        internal static bool DeadBody = true;
        internal static bool SolicitingDelPerro = false;
        internal static bool StolenEmergencyVehicle = true;
        internal static bool TrespassingOnSchoolGrounds = true;
        internal static bool PersonOnTheHighway = true;
        internal static bool StolenConstructionEquipment = true;
        internal static bool DomesticDisturbance = true;
        internal static bool StolenMilitaryEquipment = true;
        internal static bool MovieHopping = false;
        internal static bool AbandonedVehicleOnRailRoadTracks = true;
        internal static bool Stalking = false;
        internal static bool PurpleAlert = true;
        internal static bool PeepingTom = true;
        internal static bool TheTacoDispute = true;
        internal static bool SuspiciousPerson = false;
        internal static bool FirstAmendmentAuditors = true;
        internal static bool Rocketman = true;
        internal static bool PrankCall = true;
        internal static bool InjuredPerson = true;
        internal static bool PersonCarryingAnExplosiveWeapon = true;
        internal static bool BountyHunterRequiringAssistance = false;
        internal static bool HomelessPerson = true;
        internal static bool DomesticDisturbanceGrapeseed = true;
        internal static bool DomesticDistrubancePaletoBay = true;
        internal static bool DomesticDisturbanceHarmony = true;
        internal static bool DomesticDisturbanceSandyShores = true;
        internal static bool PublicOrdinanceEasterEgg1 = true;
        internal static bool PublicOrdinanceEasterEgg2 = true;
        internal static bool AbandonedCarOnRailroadTracks = true;
        internal static bool BicycleBlockingRoadway = true;
        internal static bool StolenMoneyTruck = true;
        internal static bool PersonWithAKnife = true;
        internal static bool MaritalDispute = true;
        internal static bool SupervisorRequested = true;
        internal static bool OfficerInvolvedShooting = true;
        internal static bool TrespassingOnCasinoTrack = true;
        internal static bool OfficerNotResponding = true;
        internal static bool HelpMessages = true;
        internal static bool MissionMessages = true;
        internal static bool BlueLineDispatch { get; set; }
        internal static Keys EndCall { get; set; } = Keys.End;
        internal static Keys Dialog { get; set; } = Keys.Y; 
        internal static Keys CallCoronerKey = Keys.Multiply;
        internal static Keys CallTowTruckKey = Keys.Divide;
        internal static Keys CallAmbulanceKey = Keys.Add; // Key to call an ambulance, default is Add key on the numpad //
        internal static Keys CallBackUpUnitKey = Keys.OemMinus; // Key to call a backup unit, default is OemMinus key on the numpad //
        internal static string AIOfficerName { get; set; }
        internal static string Rank { get; set; }
        internal static string OfficerPlayerName { get; set; }
        internal static bool ConsoleCommandHelp { get; set; }

        internal static void LoadSettings()
        {
            Game.Console.Print("[LOG]: Loading config file from JM Callouts Remastered.");
            var ini = new InitializationFile("Plugins/LSPDFR/JMCalloutsRemastered/JMCalloutsRemastered.ini");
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
            Settings.PersonWithAKnife = ini.ReadBoolean("Callouts", "PersonWithAKnife", false);
            Settings.MaritalDispute = ini.ReadBoolean("Callouts", "MaritalDispute", true);
            Settings.SupervisorRequested = ini.ReadBoolean("Callouts", "SupervisorRequested", true);
            Settings.TrespassingOnCasinoTrack = ini.ReadBoolean("Callouts", "TrespassingOnCasinoTrack", true);
            Settings.OfficerNotResponding = ini.ReadBoolean("Callouts", "OfficerNotResponding", true);
            Settings.HelpMessages = ini.ReadBoolean("Settings", "HelpMessages", true);
            Settings.MissionMessages = ini.ReadBoolean("Settings", "MissionMessages", true);
            Settings.BlueLineDispatch = ini.ReadBoolean("Settings", "BlueLineDispatch", true);
            Settings.EndCall = ini.ReadEnum<Keys>("Keys", "EndCall", Keys.End);
            Settings.Dialog = ini.ReadEnum<Keys>("Keys", "Dialog", Keys.Y);
            Settings.CallCoronerKey = ini.ReadEnum<Keys>("Keys", "CallCoronerKey", Keys.Multiply);
            Settings.CallTowTruckKey = ini.ReadEnum<Keys>("Keys", "CallTowTruckKey", Keys.Divide);
            Settings.CallAmbulanceKey = ini.ReadEnum<Keys>("Keys", "CallAmbulanceKey", Keys.Add);
            Settings.CallBackUpUnitKey = ini.ReadEnum<Keys>("Keys", "CallBackUpUnitKey", Keys.OemMinus);
            AIOfficerName = ini.ReadString("Callouts", "AIOfficerName", AIOfficerName);
            Rank = ini.ReadString("Callouts", "Rank", Rank);
            Settings.ConsoleCommandHelp = ini.ReadBoolean("Settings", "ConsoleCommandHelp", true);
        }

        internal static void WriteConfig()
        {
            var ini = new InitializationFile("Plugins/LSPDFR/JMCalloutsRemastered/JMCalloutsRemastered.ini");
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
            ini.Write("Callouts", "TrespassingOnConstructionProperty", true);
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
            ini.Write("Callouts", "BountyHunterRequiringAssistance", false);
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
            ini.Write("Callouts", "PersonWithAKnife", true);
            ini.Write("Callouts", "MaritalDispute", true);
            ini.Write("Callouts", "SupervisorRequested", true);
            ini.Write("Callouts", "TrespassingOnCasinoTrack", true);
            ini.Write("Callouts", "OfficerNotResponding", true);
            ini.Write("Settings", "HelpMessages", HelpMessages);
            ini.Write("Settings", "MissionMessages", MissionMessages);
            ini.Write("Keys", "EndCall", Keys.End);
            ini.Write("Keys", "Dialog", Keys.Y);
            ini.Write("Keys", "CallCoronerKey", CallCoronerKey);
            ini.Write("Keys", "CallTowTruckKey", CallTowTruckKey);
            ini.Write("Keys", "CallAmbulanceKey", CallAmbulanceKey);
            ini.Write("Keys", "CallBackUpUnitKey", CallBackUpUnitKey);
            ini.Write("Settings", "AIOfficerName", AIOfficerName);
            ini.Write("Settings", "Rank", Rank);
            ini.Write("Settings", "OfficerPlayerName", OfficerPlayerName);
            ini.Write("Settings", "BlueLineDispatchDisabled", BlueLineDispatch);
            ini.Write("Settings", "ConsoleCommandHelp", ConsoleCommandHelp);
            Game.Console.Print("[LOG]: Config file written successfully.");
            Game.LogTrivial("Config for JMCalloutsRemastered written successfully.");
        }

        public static readonly string PluginVersion = "5.0.24.2";
    }
}