using System.Windows.Forms;
using System.Xml;
using Rage;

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
        internal static bool TrespassingOnConstructionProperty = true;
        internal static bool LostIndividual = true;
        internal static bool UnauthorizedAccessMovieStudio = true;
        internal static bool DeadBody = true;
        internal static bool SolicitingDelPerroPier = true;
        internal static bool WrecklessDriving = true;
        internal static bool StolenEmergencyVehicle = true;
        internal static bool TrespassingOnSchoolGrounds = true;
        internal static bool PersonOnTheHighway = true;
        internal static bool StolenConstructionEquipment = true;
        internal static bool DomesticDisturbance = true;
        internal static bool StolenMilitaryEquipment = true;
        internal static bool MovieHopping = true;
        internal static bool AbandonedVehicleOnRailRoadTracks = true;
        internal static bool Stalking = true;
        internal static bool PurpleAlert = true;
        internal static bool PeepingTom = true;
        internal static bool TheTacoDispute = true;
        internal static bool SuspiciousPerson = true;
        internal static bool FirstAmendmentAuditors = true;
        internal static bool Rocketman = true;
        internal static bool PrankCall = true;
        internal static bool InjuredPerson = true;
        internal static bool PersonCarryingAnExplosiveWeapon = true;
        internal static bool BountyHunterRequiringAssistance = false;
        internal static bool HomelessPerson = true;
        internal static bool DomesticDisturbanceGrapeseed = true;
        internal static bool DomesticDistrubancePaletoBay = false;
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
        internal static bool HelpMessages = true;
        internal static Keys EndCall = Keys.End;
        internal static Keys Dialog = Keys.Y;
        internal static string AIOfficerName = "Officer McJackelson"; // Change this to your desired AI offiicer name //
        internal static string Rank = "Sergeant"; // Change this to your current or desired rank. Default: Sergeant //
        internal static string Language = "English"; // Change this to your desired language. Default: English //
        internal static string OfficerPlayerName = "Officer ChickenSoup"; // Change this to your desired offiicer name //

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
            Settings.TrespassingOnConstructionProperty = ini.ReadBoolean("Callouts", "TrespassingOnConstructionProperty", true);
            Settings.LostIndividual = ini.ReadBoolean("Callouts", "LostIndividual", true);
            Settings.UnauthorizedAccessMovieStudio = ini.ReadBoolean("Callouts", "UnauthorizedAccessMovieStudio", true);
            Settings.DeadBody = ini.ReadBoolean("Callouts", "DeadBody", true);
            Settings.SolicitingDelPerroPier = ini.ReadBoolean("Callouts", "SolicitingDelPerro", true);
            Settings.StolenEmergencyVehicle = ini.ReadBoolean("Callouts", "StolenEmergencyVehicle", true);
            Settings.TrespassingOnSchoolGrounds = ini.ReadBoolean("Callouts", "TrespassingOnSchoolGrounds", true);
            Settings.PersonOnTheHighway = ini.ReadBoolean("Callouts", "PersonOnTheHighway", true);
            Settings.StolenConstructionEquipment = ini.ReadBoolean("Callouts", "StolenConstructionEquipment", true);
            Settings.DomesticDisturbance = ini.ReadBoolean("Callouts", "DomesticDisturbance", true);
            Settings.StolenMilitaryEquipment = ini.ReadBoolean("Callouts", "StolenMilitaryEquipment", true);
            Settings.MovieHopping = ini.ReadBoolean("Callouts", "MovieHopping", true);
            Settings.Stalking = ini.ReadBoolean("Callouts", "Stalking", true);
            Settings.PurpleAlert = ini.ReadBoolean("Callouts", "PurpleAlert", true);
            Settings.PeepingTom = ini.ReadBoolean("Callouts", "PeepingTom", true);
            Settings.TheTacoDispute = ini.ReadBoolean("Callouts", "TheTacoDispute", true);
            Settings.SuspiciousPerson = ini.ReadBoolean("Callouts", "SuspiciousPerson", true);
            Settings.Rocketman = ini.ReadBoolean("Callouts", "Rocketman", true);;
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
            Settings.PersonWithAKnife = ini.ReadBoolean("Callouts", "PersonWithAKnife", true);
            Settings.MaritalDispute = ini.ReadBoolean("Callouts", "MaritalDispute", true);
            Settings.SupervisorRequested = ini.ReadBoolean("Callouts", "SupervisorRequested", true);
            Settings.HelpMessages = ini.ReadBoolean("Misc Settings", "HelpMessages", true);
            Settings.EndCall = ini.ReadEnum<Keys>("Keys", "EndCall", Keys.End);
            Settings.Dialog = ini.ReadEnum<Keys>("Keys", "Dialog", Keys.Y);
            Settings.AIOfficerName = ini.ReadString("Misc Settings", "OfficerName", "Officer McJackelson");
            Settings.Rank = ini.ReadString("Misc Settings", "Rank", "Sergeant");
            Settings.Language = ini.ReadString("Misc Settings", "Language", "English");
            Settings.OfficerPlayerName = ini.ReadString("Misc Settings", "OfficerPlayerName", "Officer ChickenSoup");

        }

        internal static void SaveSettings()
        {
            var ini = new InitializationFile("Plugins/LSPDFR/JMCalloutsRemastered/JMCalloutsRemastered.ini");
            ini.Create();
            ini.Write("Callouts", "_911Hangup", true);
            ini.Write("Callouts", "AbandonedCarOnRailroadTracks", true);
            ini.Write("Callouts", "BicycleBlockingRoadway", true);
            ini.Write("Callouts", "BountyHunterRequiringAssistance", false);
            ini.Write("Callouts", "CodeKaren", true);
            ini.Write("Callouts", "DeadBody", true);
            ini.Write("Callouts", "DomesticDisturbance", true);
            ini.Write("Callouts", "DomesticDisturbanceGrapeSeed", true);
            ini.Write("Callouts", "DomesticDisturbanceHarmony", true);
            ini.Write("Callouts", "DomesticDisturbancePaletoBay", false);
            ini.Write("Callouts", "DomesticDisturbanceSandyShores", true);
            ini.Write("Callouts", "FirstAmendmentAuditor", true);
            ini.Write("Callouts", "HomelessPerson", true);
            ini.Write("Callouts", "IllegalCampfireOnPublicBeach", true);
            ini.Write("Callouts", "IllegalProstitution", true);
            ini.Write("Callouts", "InjuredPerson", true);
            ini.Write("Callouts", "IntoxicatedIndividual", true);
            ini.Write("Callouts", "LostIndividual", true);
            ini.Write("Callouts", "MovieHopping", true);
            ini.Write("Callouts", "PeepingTom", true);
            ini.Write("Callouts", "PersonCarryingAnExplosiveWeapon", true);
            ini.Write("Callouts", "PersonOnTheHighway", true);
            ini.Write("Callouts", "PossibleProstitution", true);
            ini.Write("Callouts", "PrankCall", true);
            ini.Write("Callouts", "PublicDisturbance", true);
            ini.Write("Callouts", "PublicOrdinanceEasterEgg1", true);
            ini.Write("Callouts", "PublicOrdinanceEasterEgg2", true);
            ini.Write("Callouts", "PurpleAlert", true);
            ini.Write("Callouts", "RefuseToLeave", true);
            ini.Write("Callouts", "RefuseToPay", true);
            ini.Write("Callouts", "Rocketman", true);
            ini.Write("Callouts", "Soliciting", true);
            ini.Write("Callouts", "SolicitingDelPerro", true);
            ini.Write("Callouts", "Stalking", true);
            ini.Write("Callouts", "StolenConstructionEquipment", true);
            ini.Write("Callouts", "StolenEmergencyVehicle", true);
            ini.Write("Callouts", "StolenMilitaryEquipment", true);
            ini.Write("Callouts", "StolenMoneyTruck", true);
            ini.Write("Callouts", "SuspiciousPerson", true);
            ini.Write("Callouts", "TheTacoDispute", true);
            ini.Write("Callouts", "TrespassingOnConstructionProperty", true);
            ini.Write("Callouts", "TrespassingOnPrivateProperty", true);
            ini.Write("Callouts", "TrespassingOnRailRoadProperty", true);
            ini.Write("Callouts", "TrespassingOnSchoolGrounds", true);
            ini.Write("Callouts", "UnauthorizedAccessMovieStudio", true);
            ini.Write("Callouts", "PersonWithAKnife", true);
            ini.Write("Callouts", "MaritalDispute", true);
            ini.Write("Callouts", "SupervisorRequested", true);
            ini.Write("Keys", "Dialog", Keys.Y);
            ini.Write("Keys", "EndCall", Keys.End);
            ini.Write("Misc Settings", "HelpMessages", true);
            ini.Write("Misc Settings", "AIOfficerName", "Officer McJackelson");
            ini.Write("Misc Settings", "Rank", "Sergeant");
            ini.Write("Misc Settings", "Language", "English");
            ini.Write("Misc Settings", "OfficerPlayerName", "Officer ChickenSoup");
        }

        public static readonly string PluginVersion = "5.0.19.3";
    }
}
