using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

public static class Localization
{
    private static Dictionary<string, Dictionary<string, string>> _translations;
    public static string CurrentLanguage { get; set; } = "English"; // Default language

    public static void Load(string path)
    {
        var json = File.ReadAllText(path);
        _translations = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(json)
                         ?? new Dictionary<string, Dictionary<string, string>>();

        // Merge optional additional localization file if present
        try
        {
            var dir = Path.GetDirectoryName(path) ?? string.Empty;
            var extra = Path.Combine(dir, "localization_additional.json");
            if (File.Exists(extra))
            {
                var json2 = File.ReadAllText(extra);
                var add = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(json2);
                if (add != null)
                {
                    foreach (var lang in add)
                    {
                        if (!_translations.ContainsKey(lang.Key))
                            _translations[lang.Key] = new Dictionary<string, string>();

                        foreach (var kv in lang.Value)
                        {
                            // Additional file overrides or supplements keys from main file
                            _translations[lang.Key][kv.Key] = kv.Value;
                        }
                    }
                }
            }
        }
        catch
        {
            // swallow errors when attempting to load optional merge file
        }
    }

    public static string Translate(string text)
    {
        if (_translations != null &&
            _translations.TryGetValue(CurrentLanguage, out var langDict) &&
            langDict.TryGetValue(text, out var value))
        {
            return value;
        }
        return text; // fallback to key if not found
    }
}