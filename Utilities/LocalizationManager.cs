using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Rage;

namespace JMCalloutsRemastered.Utilities
{
    internal static class LocalizationManager
    {
        private static Dictionary<string, string> _dialogues = new();
        private static string _currentLanguage = "en";

        public static string CurrentLanguage => _currentLanguage;

        /// <summary>
        /// Load localization for the provided language code (e.g. "en", "es").
        /// This can be called at runtime to switch languages.
        /// </summary>
        public static void Load(string language = null)
        {
            try
            {
                language ??= Settings.Language ?? "en";
                var baseFolder = Path.Combine("Plugins", "LSPDFR", "JMCalloutsRemastered", "Localization");
                var filePath = Path.Combine(baseFolder, $"dialogues.{language}.json");

                if (!File.Exists(filePath))
                {
                    Game.LogTrivial($"[JMCalloutsRemastered] Localization file not found: {filePath}. Falling back to 'en'.");
                    language = "en";
                    filePath = Path.Combine(baseFolder, $"dialogues.{language}.json");
                    if (!File.Exists(filePath))
                    {
                        Game.LogTrivial($"[JMCalloutsRemastered] Default localization file missing: {filePath}. Using empty dictionary.");
                        _dialogues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        _currentLanguage = language;
                        return;
                    }
                }

                var json = File.ReadAllText(filePath);
                var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(json)
                           ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                _dialogues = new Dictionary<string, string>(data, StringComparer.OrdinalIgnoreCase);
                _currentLanguage = language;

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JMCalloutsRemastered] Loaded localization '{language}' with {_dialogues.Count} entries.");
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCalloutsRemastered] Localization load error: {ex}");
                _dialogues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Return the localized entry for key or the key if missing. Supports formatting placeholders.
        /// </summary>
        public static string Get(string key, params object[] args)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            if (_dialogues.TryGetValue(key, out var val))
            {
                if (args != null && args.Length > 0)
                {
                    try { return string.Format(CultureInfo.InvariantCulture, val, args); }
                    catch { return val; }
                }
                return val;
            }

            // Key not found - return the key itself so developer can detect missing entries
            return key;
        }
    }
}