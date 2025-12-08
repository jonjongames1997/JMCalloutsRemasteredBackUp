using System;
using System.Collections.Generic;
using JMCalloutsRemastered;

namespace JMCalloutsRemastered.Utilities
{
    internal static class Localization
    {
        // language code -> (key -> translation)
        private static readonly Dictionary<string, Dictionary<string, string>> Translations = new()
        {
            ["en"] = new Dictionary<string,string>
            {
                ["WorkerBlip"] = "Worker - Talk",
                ["CustomerBlip"] = "Customer - Talk",
                ["OfficerBlip"] = "Undercover - Reveal",
                ["TaskWorker"] = "Task: Speak to the worker ({0})",
                ["TaskCustomer"] = "Task: Speak to the customer ({0})",
                ["TaskOfficer"] = "Task: Prompt the undercover officer ({0})",
                ["TaskHandle"] = "Task: Handle the situation as you see fit",
                ["HelpPressToSpeak"] = "Press ~y~{0}~w~ to interact",
                ["NotifyNowSpeakCustomer"] = "Now speak to the customer.",
                ["NotifyWaitForOfficer"] = "Wait for the undercover officer to reveal themself and then handle the situation.",
                ["NotifyConversationOver"] = "~b~You~w~: Conversation over. Handle the situation as you see fit.",
            },
            ["es"] = new Dictionary<string,string>
            {
                ["WorkerBlip"] = "Trabajadora - Hablar",
                ["CustomerBlip"] = "Cliente - Hablar",
                ["OfficerBlip"] = "Encubierto - Revelar",
                ["TaskWorker"] = "Tarea: Hable con la trabajadora ({0})",
                ["TaskCustomer"] = "Tarea: Hable con el cliente ({0})",
                ["TaskOfficer"] = "Tarea: Indique al agente encubierto ({0})",
                ["TaskHandle"] = "Tarea: Maneje la situación como considere apropiado",
                ["HelpPressToSpeak"] = "Presione ~y~{0}~w~ para interactuar",
                ["NotifyNowSpeakCustomer"] = "Ahora hable con el cliente.",
                ["NotifyWaitForOfficer"] = "Espere a que el agente encubierto se revele y luego maneje la situación.",
                ["NotifyConversationOver"] = "~b~Usted~w~: Conversación terminada. Maneje la situación a su criterio.",
            },
            ["fr"] = new Dictionary<string,string>
            {
                ["WorkerBlip"] = "Travailleuse - Parler",
                ["CustomerBlip"] = "Client - Parler",
                ["OfficerBlip"] = "Infiltré - Révéler",
                ["TaskWorker"] = "Tâche : Parlez à la travailleuse ({0})",
                ["TaskCustomer"] = "Tâche : Parlez au client ({0})",
                ["TaskOfficer"] = "Tâche : Incitez l'officier infiltré ({0})",
                ["TaskHandle"] = "Tâche : Gérez la situation comme vous le souhaitez",
                ["HelpPressToSpeak"] = "Appuyez sur ~y~{0}~w~ pour interagir",
                ["NotifyNowSpeakCustomer"] = "Parlez maintenant au client.",
                ["NotifyWaitForOfficer"] = "Attendez que l'agent infiltré se révèle, puis gérez la situation.",
                ["NotifyConversationOver"] = "~b~Vous~w~ : Conversation terminée. Gérez la situation à votre guise.",
            },
            ["de"] = new Dictionary<string,string>
            {
                ["WorkerBlip"] = "Arbeiterin - Gespräch",
                ["CustomerBlip"] = "Kunde - Gespräch",
                ["OfficerBlip"] = "Undercover - Enthüllen",
                ["TaskWorker"] = "Aufgabe: Sprich mit der Arbeiterin ({0})",
                ["TaskCustomer"] = "Aufgabe: Sprich mit dem Kunden ({0})",
                ["TaskOfficer"] = "Aufgabe: Fordere den Undercover-Offizier auf ({0})",
                ["TaskHandle"] = "Aufgabe: Behandle die Situation nach eigenem Ermessen",
                ["HelpPressToSpeak"] = "Drücke ~y~{0}~w~ zum Interagieren",
                ["NotifyNowSpeakCustomer"] = "Sprich jetzt mit dem Kunden.",
                ["NotifyWaitForOfficer"] = "Warte, bis sich der Undercover-Offizier offenbart hat, und handle dann.",
                ["NotifyConversationOver"] = "~b~Du~w~: Gespräch beendet. Behandle die Situation nach eigenem Ermessen.",
            }
        };

        internal static string Get(string key, params object[] args)
        {
            try
            {
                var lang = (SettingsLoadedLanguage ?? Settings.Language ?? "en").ToLowerInvariant();
                if (!Translations.ContainsKey(lang)) lang = "en";
                var map = Translations[lang];
                if (map.ContainsKey(key))
                {
                    return args != null && args.Length > 0 ? string.Format(map[key], args) : map[key];
                }
                // fallback: try english
                if (Translations["en"].ContainsKey(key))
                {
                    return args != null && args.Length > 0 ? string.Format(Translations["en"][key], args) : Translations["en"][key];
                }
            }
            catch { }

            // Last resort: return the key formatted with args
            try { return args != null && args.Length > 0 ? string.Format(key, args) : key; } catch { return key; }
        }

        // Allow tests or runtime to override language loaded state
        internal static string SettingsLoadedLanguage { get; set; }
    }
}
