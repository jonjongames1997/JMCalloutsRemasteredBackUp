using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Rage;

namespace JMCalloutsRemastered
{
    /// <summary>
    /// Lightweight key/value localization for JM Callouts Remastered.
    /// Language files live in: Plugins/LSPDFR/JMCalloutsRemastered/Localization/&lt;lang&gt;.ini
    ///
    /// Lookup order for every string:
    ///   1. the language chosen in the .ini  (e.g. es-ES)
    ///   2. en-US (fallback so a half-finished translation never shows blank text)
    ///   3. "[key]"  (so a missing key is obvious in-game instead of crashing)
    ///
    /// Target: .NET Framework 4.x / C# 7.3 (Visual Studio 2019 compatible).
    /// </summary>
    internal static class Loc
    {
        private const string DefaultLanguage = "en-US";
        private static readonly string Folder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins", "LSPDFR", "JMCalloutsRemastered", "Localization");

        private static Dictionary<string, string> _current = NewDict();
        private static Dictionary<string, string> _fallback = NewDict();
        private static readonly HashSet<string> _reportedMissing = new HashSet<string>();

        internal static string ActiveLanguage { get; private set; } = DefaultLanguage;

        private static Dictionary<string, string> NewDict()
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Call once, right after Settings.LoadSettings().</summary>
        internal static void Initialize(string requestedLanguage)
        {
            _reportedMissing.Clear();
            _fallback = LoadFile(DefaultLanguage) ?? NewDict();

            string lang = ResolveLanguage(requestedLanguage);
            ActiveLanguage = lang;

            if (lang.Equals(DefaultLanguage, StringComparison.OrdinalIgnoreCase))
            {
                _current = _fallback;
            }
            else
            {
                EnsureLanguageFile(lang);
                _current = LoadFile(lang) ?? _fallback;
                ReportIncompleteTranslation(lang);
            }

            Game.LogTrivial($"[JMCR Localization] Active language: {ActiveLanguage} ({_current.Count} strings, {_fallback.Count} in {DefaultLanguage}).");
        }

        // ------------------------------------------------------------------
        // Public API
        // ------------------------------------------------------------------

        /// <summary>Get a plain string.</summary>
        internal static string Get(string key)
        {
            string value;
            if (_current.TryGetValue(key, out value)) return value;
            if (_fallback.TryGetValue(key, out value)) return value;

            if (_reportedMissing.Add(key))
                Game.LogTrivial($"[JMCR Localization] MISSING KEY: {key}");
            return "[" + key + "]";
        }

        /// <summary>Get a string with {0}, {1}... placeholders filled in.</summary>
        internal static string Get(string key, params object[] args)
        {
            string template = Get(key);
            try
            {
                return string.Format(CultureInfo.InvariantCulture, template, args);
            }
            catch (FormatException)
            {
                Game.LogTrivial($"[JMCR Localization] Bad placeholder format in key: {key}");
                return template;
            }
        }

        /// <summary>
        /// Get a numbered list of lines, e.g. prefix "dialog.Intoxicated.suspect"
        /// returns dialog.Intoxicated.suspect.1, .2, .3 ... until a number is missing.
        /// Useful for the Y-key dialogue system.
        /// </summary>
        internal static List<string> GetList(string prefix)
        {
            var lines = new List<string>();
            for (int i = 1; i < 200; i++)
            {
                string key = prefix + "." + i;
                if (!_current.ContainsKey(key) && !_fallback.ContainsKey(key)) break;
                lines.Add(Get(key));
            }
            return lines;
        }

        // ------------------------------------------------------------------
        // Internals
        // ------------------------------------------------------------------

        private static string ResolveLanguage(string requested)
        {
            if (string.IsNullOrWhiteSpace(requested) ||
                requested.Trim().Equals("auto", StringComparison.OrdinalIgnoreCase))
            {
                requested = CultureInfo.InstalledUICulture.Name; // e.g. "es-MX"
            }

            requested = requested.Trim();
            if (!IsSafeName(requested)) return DefaultLanguage;

            // exact match (es-MX.ini)
            if (File.Exists(PathFor(requested))) return requested;

            // same base language (es-MX -> es-ES.ini or es.ini)
            string baseLang = requested.Split('-')[0];
            try
            {
                if (Directory.Exists(Folder))
                {
                    foreach (string file in Directory.GetFiles(Folder, baseLang + "*.ini"))
                    {
                        string name = Path.GetFileNameWithoutExtension(file);
                        if (IsSafeName(name)) return name;
                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCR Localization] Could not scan language folder: {ex.Message}");
            }

            return DefaultLanguage;
        }

        // Only letters, digits, '-' and '_' so a config value can't escape the folder.
        private static bool IsSafeName(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Length > 16) return false;
            foreach (char c in name)
                if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_')) return false;
            return true;
        }

        private static string PathFor(string lang)
        {
            return Path.Combine(Folder, lang + ".ini");
        }

        private static Dictionary<string, string> LoadFile(string lang)
        {
            string path = PathFor(lang);
            if (!File.Exists(path))
            {
                Game.LogTrivial($"[JMCR Localization] Language file not found: {path}");
                return null;
            }

            var dict = NewDict();
            try
            {
                int lineNo = 0;
                foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
                {
                    lineNo++;
                    string line = raw.Trim();
                    if (line.Length == 0 || line[0] == '#' || line[0] == ';' || line[0] == '[') continue;

                    int eq = line.IndexOf('=');
                    if (eq <= 0)
                    {
                        Game.LogTrivial($"[JMCR Localization] {lang}.ini line {lineNo}: no '=' found, skipped.");
                        continue;
                    }

                    string key = line.Substring(0, eq).Trim();
                    string value = line.Substring(eq + 1).Trim().Replace("\\n", "\n");
                    dict[key] = value;
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCR Localization] Failed to read {path}: {ex.Message}");
                return null;
            }
            return dict;
        }

        private static void EnsureLanguageFile(string lang)
        {
            if (_fallback.Count == 0)
            {
                Game.LogTrivial($"[JMCR Localization] Cannot populate {lang}.ini because {DefaultLanguage}.ini is missing or empty.");
                return;
            }

            string path = PathFor(lang);
            Dictionary<string, string> current = LoadFile(lang) ?? NewDict();
            var missingEntries = new List<string>();

            foreach (KeyValuePair<string, string> entry in _fallback)
            {
                if (current.ContainsKey(entry.Key)) continue;

                current[entry.Key] = entry.Value;
                missingEntries.Add(entry.Key + "=" + entry.Value.Replace("\n", "\\n"));
            }

            if (missingEntries.Count == 0) return;

            try
            {
                Directory.CreateDirectory(Folder);

                using (var writer = new StreamWriter(path, true, new UTF8Encoding(false)))
                {
                    foreach (string entry in missingEntries)
                        writer.WriteLine(entry);
                }

                Game.LogTrivial($"[JMCR Localization] Added {missingEntries.Count} fallback entries to {path}.");
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCR Localization] Failed to write {path}: {ex.Message}");
            }
        }

        // Logs keys that exist in en-US but not in the chosen language, so translators know what's left.
        private static void ReportIncompleteTranslation(string lang)
        {
            if (ReferenceEquals(_current, _fallback)) return;
            int missing = 0;
            foreach (string key in _fallback.Keys)
            {
                if (_current.ContainsKey(key)) continue;
                missing++;
                if (missing <= 25) Game.LogTrivial($"[JMCR Localization] {lang} is missing: {key}");
            }
            if (missing > 25) Game.LogTrivial($"[JMCR Localization] ...and {missing - 25} more missing keys in {lang}.");
        }
    }
}