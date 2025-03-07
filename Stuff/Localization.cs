using System;
using System.IO;
using Newtonsoft.Json;

namespace JMCalloutsRemastered.Stuff
{
    public class Localization
    {
        public static Dictionary<string, Dictionary<string, string>> Translations { get; set; }

        public static Localization LoadTranslations(string filePath)
        {
            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<Localization>(json);
        }

        public string GetTranslation(string key, string languageCode)
        {
            if (Translations.ContainsKey(key) && Translations[key].ContainsKey(languageCode))
            {
                return Translations[key][languageCode];
            }
            return key; // Default to key if translation not found
        }
    }
}
