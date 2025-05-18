using System.Windows.Forms;
using System.Xml;
using Rage;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace JMCalloutsRemastered
{
    internal static class Settings
    {
        internal static class Callouts
        {
            internal static bool IllegalCampfireOnPublicBeach = true;
            internal static bool IllegalProstitution = true;
            internal static bool IntoxicatedIndividual = true;
            internal static bool DomesticDisturbanceGrapeseed = true;
            internal static bool DomesticDisturbanceHarmony = true;
            internal static bool DomesticDistrubancePaletoBay = true;
            internal static bool DomesticDisturbanceSandyShores = true;
            internal static bool _911Hangup = true;
            internal static bool SuspiciousPerson = true;
            internal static bool AbandonedCarOnRailroadTracks = true;
            internal static bool BicycleBlockingRoadway = true;
            internal static bool CodeKaren = true;
            internal static bool DeadBody = true;
            internal static bool DomesticDisturbance = true;
            internal static bool FirstAmendmentAuditors = true;
            internal static bool HomelessPerson = true;
            internal static bool InjuredPerson = true;
            internal static bool LostIndividual = true;
            internal static bool MaritalDispute = true;
            internal static bool MovieHopping = true;
            internal static bool OfficerInvolvedShooting = true;
            internal static bool PeepingTom = true;
            internal static bool PersonCarryingAnExplosiveWeapon = true;
            internal static bool PersonOnTheHighway = true;
            internal static bool PersonWithAKnife = true;
            internal static bool PossibleProstitution = true;
            internal static bool PrankCall = true;
            internal static bool PublicDisturbance = true;
            internal static bool PublicOrdinanceEasterEgg1 = true;
            internal static bool PublicOrdinanceEasterEgg2 = true;
            internal static bool PurpleAlert = true;
            internal static bool RefuseToLeave = true;
            internal static bool Soliciting = true;
            internal static bool SolicitingDelPerro = true;
            internal static bool Stalking = true;
            internal static bool StolenConstructionEquipment = true;
            internal static bool StolenEmergencyVehicle = true;
            internal static bool StolenMilitaryEquipment = true;
            internal static bool StolenMoneyTruck = true;
            internal static bool SupervisorRequested = true;
            internal static bool TheTacoDispute = true;
            internal static bool TrespassingOnCasinoTrack = true;
            internal static bool TrespassingOnPrivateProperty = true;
            internal static bool TrespassingOnConstructionProperty = true;
            internal static bool TrespassingOnRailRoadProperty = true;
            internal static bool TrespassingOnSchoolGrounds = true;
            internal static bool UnauthorizedAccessMovieStudio = true;
            internal static bool RefuseToPay = true;
            internal static bool Rocketman = true;
            internal static bool SexualActsInPublicPatreonExclusive = true;

        }

        internal static class Messages
        {
            internal static bool HelpMessages = true;
            internal static bool MissionMessages = true;
        }

        internal static class KeysConfig
        {
            internal static Keys EndCall = Keys.End;
            internal static Keys Dialog = Keys.Y;
            internal static Keys CallCoronerKey = Keys.Divide;
            internal static Keys CallTowTruckKey = Keys.Multiply;
        }

        internal static class LanguageLocalization
        {
            internal static string LanguageName = "English";
            internal static string LanguageCode = "en";
            internal static string LanguageFolder = "English";
            internal static string LanguageFile = "English.xml";
        }

        internal static class createLanguageFile
        {
            internal static void CreateEnglishXml()
            {
                string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Languages", Settings.LanguageLocalization.LanguageFolder);
                Directory.CreateDirectory(folderPath);

                string filePath = Path.Combine(folderPath, Settings.LanguageLocalization.LanguageFile);

                using (XmlWriter writer = XmlWriter.Create(filePath, new XmlWriterSettings { Indent = true }))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("Language");
                    writer.WriteAttributeString("name", Settings.LanguageLocalization.LanguageName);
                    writer.WriteAttributeString("code", Settings.LanguageLocalization.LanguageCode);

                    // Example entries
                    writer.WriteStartElement("Messages");
                    writer.WriteElementString("Welcome", "Welcome to JMCallouts Remastered!");
                    writer.WriteElementString("Goodbye", "Thank you for playing!");
                    writer.WriteEndElement(); // Messages

                    writer.WriteEndElement(); // Language
                    writer.WriteEndDocument();
                }
            }
        }


        internal static class PatreonMembersAccess
        {
            internal static bool AccessToPatreonExclusiveCallouts = true;
            internal static bool AccessToPatreonExclusiveCallouts2 = true;
            internal static bool AccessToPatreonExclusiveCallouts3 = true;
            internal static bool AccessToPatreonExclusiveCallouts4 = true;
            internal static bool AccessToPatreonExclusiveCallouts5 = true;
            internal static bool AccessToPatreonExclusiveCallouts6 = true;
        }

        internal static void LoadSettings()
        {
            var ini = new InitializationFile("Plugins/LSPDFR/JMCalloutsRemastered/JMCalloutsRemastered.ini");
            ini.Create();

            LoadSectionSettings(typeof(Callouts), ini, "Callouts");
            LoadSectionSettings(typeof(Messages), ini, "Settings");
            LoadSectionSettings(typeof(KeysConfig), ini, "Keys");
            LoadSectionSettings(typeof(Officer), ini, "Settings");
            LoadSectionSettings(typeof(PatreonMembersAccess), ini, "PatreonMembers");
            LoadSectionSettings(typeof(LanguageLocalization), ini, "Localization");
        }

        private static void LoadSectionSettings(Type sectionType, InitializationFile ini, string sectionName)
        {
            foreach (var field in sectionType.GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
            {
                if (field.FieldType == typeof(bool))
                {
                    field.SetValue(null, ini.ReadBoolean(sectionName, field.Name, (bool)field.GetValue(null)));
                }
                else if (field.FieldType == typeof(Keys))
                {
                    field.SetValue(null, ini.ReadEnum<Keys>(sectionName, field.Name, (Keys)field.GetValue(null)));
                }
                else if (field.FieldType == typeof(string))
                {
                    field.SetValue(null, ini.ReadString(sectionName, field.Name, (string)field.GetValue(null)));
                }
            }
        }

        internal static void WriteConfig()
        {
            var ini = new InitializationFile("/Plugins/LSPDFR/JMCalloutsRemastered/JMCalloutsRemastered.ini");
            ini.Create();

            WriteSectionSettings(typeof(Callouts), ini, "Callouts");
            WriteSectionSettings(typeof(Messages), ini, "Settings");
            WriteSectionSettings(typeof(KeysConfig), ini, "Keys");
            WriteSectionSettings(typeof(Officer), ini, "Settings");
            WriteSectionSettings(typeof(LanguageLocalization), ini, "Localization");
            WriteSectionSettings(typeof(PatreonMembersAccess), ini, "PatreonMembers");
            Game.Console.Print("[LOG]: Config file written successfully.");
            Game.LogTrivial("Config for JMCalloutsRemastered written successfully.");
        }

        internal static class Officer
        {
            internal static string AIOfficerName = "Officer McJackelson";
            internal static string Rank = "Sergeant";
            internal static string Language = "English";
            internal static string OfficerPlayerName = "ChickenSoup";
        }

        private static void WriteSectionSettings(Type sectionType, InitializationFile ini, string sectionName)
        {
            foreach (var field in sectionType.GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
            {
                var value = field.GetValue(null);
                ini.Write(sectionName, field.Name, value);
            }
        }

        public static readonly string PluginVersion = "5.0.22.3";
    }
}