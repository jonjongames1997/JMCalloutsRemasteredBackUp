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
        internal static Keys Interact = Keys.E;
        internal static string AIOfficerName = "Officer McJackelson"; // Change this to your desired AI offiicer name //
        internal static string Rank = "Sergeant"; // Change this to your current or desired rank. Default: Sergeant //
        internal static string Language = "English"; // Change this to your desired language. Default: English //
        internal static string OfficerPlayerName = "Officer ChickenSoup"; // Change this to your desired offiicer name //

        internal static void LoadSettings()
        {
            Game.Console.Print("[LOG]: Loading config file from JM Callouts Remastered.");
            InitializationFile initializationFile = new InitializationFile("Plugins/LSPDFR/JMCalloutsRemastered/JMCalloutsRemastered.ini");
            initializationFile.Create();
            Game.LogTrivial("Initializing Config for JMCalloutsRemastered....");
            Settings.CodeKaren = initializationFile.ReadBoolean("Callouts", "CodeKaren", true);
            Settings.IllegalCampfireOnPublicBeach = initializationFile.ReadBoolean("Callouts", "IllegalCampfireOnPublicBeach", true);
            Settings.IllegalProstitution = initializationFile.ReadBoolean("Callouts", "IllegalProstitution", true);
            Settings.IntoxicatedIndividual = initializationFile.ReadBoolean("Callouts", "IntoxicatedIndividual", true);
            Settings.PossibleProstitution = initializationFile.ReadBoolean("Callouts", "PossibleProstitution", true);
            Settings.PublicDisturbance = initializationFile.ReadBoolean("Callouts", "PublicDisturbance", true);
            Settings.RefuseToLeave = initializationFile.ReadBoolean("Callouts", "RefuseToLeave", true);
            Settings.Soliciting = initializationFile.ReadBoolean("Callouts", "Soliciting", true);
            Settings.TrespassingOnPrivateProperty = initializationFile.ReadBoolean("Callouts", "TrespassingOnPrivateProperty", true);
            Settings.TrespassingOnRailRoadProperty = initializationFile.ReadBoolean("Callouts", "TrespassingOnRailRoadProperty", true);
            Settings._911HangUp = initializationFile.ReadBoolean("Callouts", "_911HangUp", true);
            Settings.TrespassingOnConstructionProperty = initializationFile.ReadBoolean("Callouts", "TrespassingOnConstructionProperty", true);
            Settings.LostIndividual = initializationFile.ReadBoolean("Callouts", "LostIndividual", true);
            Settings.UnauthorizedAccessMovieStudio = initializationFile.ReadBoolean("Callouts", "UnauthorizedAccessMovieStudio", true);
            Settings.DeadBody = initializationFile.ReadBoolean("Callouts", "DeadBody", true);
            Settings.SolicitingDelPerroPier = initializationFile.ReadBoolean("Callouts", "SolicitingDelPerro", true);
            Settings.StolenEmergencyVehicle = initializationFile.ReadBoolean("Callouts", "StolenEmergencyVehicle", true);
            Settings.TrespassingOnSchoolGrounds = initializationFile.ReadBoolean("Callouts", "TrespassingOnSchoolGrounds", true);
            Settings.PersonOnTheHighway = initializationFile.ReadBoolean("Callouts", "PersonOnTheHighway", true);
            Settings.StolenConstructionEquipment = initializationFile.ReadBoolean("Callouts", "StolenConstructionEquipment", true);
            Settings.DomesticDisturbance = initializationFile.ReadBoolean("Callouts", "DomesticDisturbance", true);
            Settings.StolenMilitaryEquipment = initializationFile.ReadBoolean("Callouts", "StolenMilitaryEquipment", true);
            Settings.MovieHopping = initializationFile.ReadBoolean("Callouts", "MovieHopping", true);
            Settings.Stalking = initializationFile.ReadBoolean("Callouts", "Stalking", true);
            Settings.PurpleAlert = initializationFile.ReadBoolean("Callouts", "PurpleAlert", true);
            Settings.PeepingTom = initializationFile.ReadBoolean("Callouts", "PeepingTom", true);
            Settings.TheTacoDispute = initializationFile.ReadBoolean("Callouts", "TheTacoDispute", true);
            Settings.SuspiciousPerson = initializationFile.ReadBoolean("Callouts", "SuspiciousPerson", true);
            Settings.Rocketman = initializationFile.ReadBoolean("Callouts", "Rocketman", true);;
            Settings.PrankCall = initializationFile.ReadBoolean("Callouts", "PrankCall", true);
            Settings.InjuredPerson = initializationFile.ReadBoolean("Callouts", "InjuredPerson", true);
            Settings.PersonCarryingAnExplosiveWeapon = initializationFile.ReadBoolean("Callouts", "PersonCarryingAnExplosiveWeapon", true);
            Settings.BountyHunterRequiringAssistance = initializationFile.ReadBoolean("Callouts", "BountyHunterRequiringAssistance", false);
            Settings.HomelessPerson = initializationFile.ReadBoolean("Callouts", "HomelessPerson", true);
            Settings.DomesticDisturbanceGrapeseed = initializationFile.ReadBoolean("Callouts", "DomesticDisturbanceGrapeseed", true);
            Settings.DomesticDistrubancePaletoBay = initializationFile.ReadBoolean("Callouts", "DomesticDistrubancePaletoBay", true);
            Settings.DomesticDisturbanceHarmony = initializationFile.ReadBoolean("Callouts", "DomesticDisturbanceHarmony", true);
            Settings.DomesticDistrubancePaletoBay = initializationFile.ReadBoolean("Callouts", "DomesticDistrubancePaletoBay", false);
            Settings.PublicOrdinanceEasterEgg1 = initializationFile.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg1", true);
            Settings.PublicOrdinanceEasterEgg2 = initializationFile.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg2", true);
            Settings.AbandonedCarOnRailroadTracks = initializationFile.ReadBoolean("Callouts", "AbandonedCarOnRailroadTracks", true);
            Settings.BicycleBlockingRoadway = initializationFile.ReadBoolean("Callouts", "BicycleBlockingRoadway", true);
            Settings.StolenMoneyTruck = initializationFile.ReadBoolean("Callouts", "StolenMoneyTruck", true);
            Settings.PersonWithAKnife = initializationFile.ReadBoolean("Callouts", "PersonWithAKnife", true);
            Settings.MaritalDispute = initializationFile.ReadBoolean("Callouts", "MaritalDispute", true);
            Settings.SupervisorRequested = initializationFile.ReadBoolean("Callouts", "SupervisorRequested", true);
            Settings.HelpMessages = initializationFile.ReadBoolean("Misc Settings", "HelpMessages", true);
            Settings.EndCall = initializationFile.ReadEnum<Keys>("Keys", "EndCall", Keys.End);
            Settings.Dialog = initializationFile.ReadEnum<Keys>("Keys", "Dialog", Keys.Y);
            Settings.Interact = initializationFile.ReadEnum<Keys>("Keys", "Interact", Keys.E);
            Settings.AIOfficerName = initializationFile.ReadString("Misc Settings", "OfficerName", "Officer McJackelson");
            Settings.Rank = initializationFile.ReadString("Misc Settings", "Rank", "Sergeant");
            Settings.Language = initializationFile.ReadString("Misc Settings", "Language", "English");
            Settings.OfficerPlayerName = initializationFile.ReadString("Misc Settings", "OfficerPlayerName", "Officer ChickenSoup");

        }

        public static readonly string PluginVersion = "5.0.19.3";
    }
}
