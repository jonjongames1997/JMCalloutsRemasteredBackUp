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
        internal static bool HelpMessages = true;
        internal static Keys EndCall = Keys.End;
        internal static Keys Dialog = Keys.Y;
        internal static InitializationFile Inifile;

        internal static void LoadSettings()
        {
            Game.Console.Print("[LOG]: Loading config file from JM Callouts Remastered.");
            Inifile = new InitializationFile(@"Plugins/LSPDFR/JMCalloutsRemastered.ini");
            Inifile.Create();
            Game.LogTrivial("Initializing Config for JMCalloutsRemastered....");
            Settings.CodeKaren = Inifile.ReadBoolean("Callouts", "CodeKaren", true);
            Settings.IllegalCampfireOnPublicBeach = Inifile.ReadBoolean("Callouts", "IllegalCampfireOnPublicBeach", true);
            Settings.IllegalProstitution = Inifile.ReadBoolean("Callouts", "IllegalProstitution", true);
            Settings.IntoxicatedIndividual = Inifile.ReadBoolean("Callouts", "IntoxicatedIndividual", true);
            Settings.PossibleProstitution = Inifile.ReadBoolean("Callouts", "PossibleProstitution", true);
            Settings.PublicDisturbance = Inifile.ReadBoolean("Callouts", "PublicDisturbance", true);
            Settings.RefuseToLeave = Inifile.ReadBoolean("Callouts", "RefuseToLeave", true);
            Settings.Soliciting = Inifile.ReadBoolean("Callouts", "Soliciting", true);
            Settings.TrespassingOnPrivateProperty = Inifile.ReadBoolean("Callouts", "TrespassingOnPrivateProperty", true);
            Settings.TrespassingOnRailRoadProperty = Inifile.ReadBoolean("Callouts", "TrespassingOnRailRoadProperty", true);
            Settings._911HangUp = Inifile.ReadBoolean("Callouts", "_911HangUp", true);
            Settings.TrespassingOnConstructionProperty = Inifile.ReadBoolean("Callouts", "TrespassingOnConstructionProperty", true);
            Settings.LostIndividual = Inifile.ReadBoolean("Callouts", "LostIndividual", true);
            Settings.UnauthorizedAccessMovieStudio = Inifile.ReadBoolean("Callouts", "UnauthorizedAccessMovieStudio", true);
            Settings.DeadBody = Inifile.ReadBoolean("Callouts", "DeadBody", true);
            Settings.SolicitingDelPerroPier = Inifile.ReadBoolean("Callouts", "SolicitingDelPerro", true);
            Settings.StolenEmergencyVehicle = Inifile.ReadBoolean("Callouts", "StolenEmergencyVehicle", true);
            Settings.TrespassingOnSchoolGrounds = Inifile.ReadBoolean("Callouts", "TrespassingOnSchoolGrounds", true);
            Settings.PersonOnTheHighway = Inifile.ReadBoolean("Callouts", "PersonOnTheHighway", true);
            Settings.StolenConstructionEquipment = Inifile.ReadBoolean("Callouts", "StolenConstructionEquipment", true);
            Settings.DomesticDisturbance = Inifile.ReadBoolean("Callouts", "DomesticDisturbance", true);
            Settings.StolenMilitaryEquipment = Inifile.ReadBoolean("Callouts", "StolenMilitaryEquipment", true);
            Settings.MovieHopping = Inifile.ReadBoolean("Callouts", "MovieHopping", false);
            Settings.Stalking = Inifile.ReadBoolean("Callouts", "Stalking", true);
            Settings.PurpleAlert = Inifile.ReadBoolean("Callouts", "PurpleAlert", true);
            Settings.PeepingTom = Inifile.ReadBoolean("Callouts", "PeepingTom", true);
            Settings.TheTacoDispute = Inifile.ReadBoolean("Callouts", "TheTacoDispute", true);
            Settings.SuspiciousPerson = Inifile.ReadBoolean("Callouts", "SuspiciousPerson", true);
            Settings.Rocketman = Inifile.ReadBoolean("Callouts", "Rocketman", true);;
            Settings.PrankCall = Inifile.ReadBoolean("Callouts", "PrankCall", true);
            Settings.InjuredPerson = Inifile.ReadBoolean("Callouts", "InjuredPerson", true);
            Settings.PersonCarryingAnExplosiveWeapon = Inifile.ReadBoolean("Callouts", "PersonCarryingAnExplosiveWeapon", true);
            Settings.BountyHunterRequiringAssistance = Inifile.ReadBoolean("Callouts", "BountyHunterRequiringAssistance", false);
            Settings.HomelessPerson = Inifile.ReadBoolean("Callouts", "HomelessPerson", true);
            Settings.DomesticDisturbanceGrapeseed = Inifile.ReadBoolean("Callouts", "DomesticDisturbanceGrapeseed", true);
            Settings.DomesticDistrubancePaletoBay = Inifile.ReadBoolean("Callouts", "DomesticDistrubancePaletoBay", true);
            Settings.DomesticDisturbanceHarmony = Inifile.ReadBoolean("Callouts", "DomesticDisturbanceHarmony", true);
            Settings.DomesticDistrubancePaletoBay = Inifile.ReadBoolean("Callouts", "DomesticDistrubancePaletoBay", true);
            Settings.PublicOrdinanceEasterEgg1 = Inifile.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg1", true);
            Settings.PublicOrdinanceEasterEgg2 = Inifile.ReadBoolean("Callouts", "PublicOrdinanceEasterEgg2", true);
            Settings.AbandonedCarOnRailroadTracks = Inifile.ReadBoolean("Callouts", "AbandonedCarOnRailroadTracks", true);
            Settings.BicycleBlockingRoadway = Inifile.ReadBoolean("Callouts", "BicycleBlockingRoadway", true);
            Settings.StolenMoneyTruck = Inifile.ReadBoolean("Callouts", "StolenMoneyTruck", true);
            Settings.HelpMessages = Inifile.ReadBoolean("Help Messages", "HelpMessages", true);
            Settings.EndCall = Inifile.ReadEnum<Keys>("Keys", "EndCall", Keys.End);
            Settings.Dialog = Inifile.ReadEnum<Keys>("Keys", "Dialog", Keys.Y);
        }
        public static readonly string PluginVersion = "5.0.13.1";
    }
}
