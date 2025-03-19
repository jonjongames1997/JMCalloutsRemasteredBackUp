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
            InitializationFile initializationFile = new InitializationFile("Plugins/LSPDFR/JMCalloutsRemastered/JMCalloutsRemastered.ini");
            initializationFile.Create();
            Game.LogTrivial("Initializing Config for JMCalloutsRemastered....");

            var booleanSettings = new Dictionary<string, Action<bool>>
    {
        { "CodeKaren", value => Settings.CodeKaren = value },
        { "IllegalCampfireOnPublicBeach", value => Settings.IllegalCampfireOnPublicBeach = value },
        { "IllegalProstitution", value => Settings.IllegalProstitution = value },
        { "IntoxicatedIndividual", value => Settings.IntoxicatedIndividual = value },
        { "PossibleProstitution", value => Settings.PossibleProstitution = value },
        { "PublicDisturbance", value => Settings.PublicDisturbance = value },
        { "RefuseToLeave", value => Settings.RefuseToLeave = value },
        { "Soliciting", value => Settings.Soliciting = value },
        { "TrespassingOnPrivateProperty", value => Settings.TrespassingOnPrivateProperty = value },
        { "TrespassingOnRailRoadProperty", value => Settings.TrespassingOnRailRoadProperty = value },
        { "_911HangUp", value => Settings._911HangUp = value },
        { "TrespassingOnConstructionProperty", value => Settings.TrespassingOnConstructionProperty = value },
        { "LostIndividual", value => Settings.LostIndividual = value },
        { "UnauthorizedAccessMovieStudio", value => Settings.UnauthorizedAccessMovieStudio = value },
        { "DeadBody", value => Settings.DeadBody = value },
        { "SolicitingDelPerro", value => Settings.SolicitingDelPerroPier = value },
        { "StolenEmergencyVehicle", value => Settings.StolenEmergencyVehicle = value },
        { "TrespassingOnSchoolGrounds", value => Settings.TrespassingOnSchoolGrounds = value },
        { "PersonOnTheHighway", value => Settings.PersonOnTheHighway = value },
        { "StolenConstructionEquipment", value => Settings.StolenConstructionEquipment = value },
        { "DomesticDisturbance", value => Settings.DomesticDisturbance = value },
        { "StolenMilitaryEquipment", value => Settings.StolenMilitaryEquipment = value },
        { "MovieHopping", value => Settings.MovieHopping = value },
        { "Stalking", value => Settings.Stalking = value },
        { "PurpleAlert", value => Settings.PurpleAlert = value },
        { "PeepingTom", value => Settings.PeepingTom = value },
        { "TheTacoDispute", value => Settings.TheTacoDispute = value },
        { "SuspiciousPerson", value => Settings.SuspiciousPerson = value },
        { "Rocketman", value => Settings.Rocketman = value },
        { "PrankCall", value => Settings.PrankCall = value },
        { "InjuredPerson", value => Settings.InjuredPerson = value },
        { "PersonCarryingAnExplosiveWeapon", value => Settings.PersonCarryingAnExplosiveWeapon = value },
        { "BountyHunterRequiringAssistance", value => Settings.BountyHunterRequiringAssistance = value },
        { "HomelessPerson", value => Settings.HomelessPerson = value },
        { "DomesticDisturbanceGrapeseed", value => Settings.DomesticDisturbanceGrapeseed = value },
        { "DomesticDistrubancePaletoBay", value => Settings.DomesticDistrubancePaletoBay = value },
        { "DomesticDisturbanceHarmony", value => Settings.DomesticDisturbanceHarmony = value },
        { "PublicOrdinanceEasterEgg1", value => Settings.PublicOrdinanceEasterEgg1 = value },
        { "PublicOrdinanceEasterEgg2", value => Settings.PublicOrdinanceEasterEgg2 = value },
        { "AbandonedCarOnRailroadTracks", value => Settings.AbandonedCarOnRailroadTracks = value },
        { "BicycleBlockingRoadway", value => Settings.BicycleBlockingRoadway = value },
        { "StolenMoneyTruck", value => Settings.StolenMoneyTruck = value },
        { "PersonWithAKnife", value => Settings.PersonWithAKnife = value },
        { "MaritalDispute", value => Settings.MaritalDispute = value },
        { "SupervisorRequested", value => Settings.SupervisorRequested = value },
        { "OfficerInvolvedShooting", value => Settings.OfficerInvolvedShooting = value },
        { "HelpMessages", value => Settings.HelpMessages = value }
    };

            foreach (var setting in booleanSettings)
            {
                booleanSettings[setting.Key](initializationFile.ReadBoolean("Callouts", setting.Key, true));
            }

            EndCall = initializationFile.ReadEnum<Keys>("Keys", "EndCall", Keys.End);
            Dialog = initializationFile.ReadEnum<Keys>("Keys", "Dialog", Keys.Y);
            AIOfficerName = initializationFile.ReadString("Misc Settings", "OfficerName", "Officer McJackelson");
            Rank = initializationFile.ReadString("Misc Settings", "Rank", "Sergeant");
            Language = initializationFile.ReadString("Misc Settings", "Language", "English");
            OfficerPlayerName = initializationFile.ReadString("Misc Settings", "OfficerPlayerName", "Officer ChickenSoup");
        }

        public static readonly string PluginVersion = "5.0.19.3";
    }
}
