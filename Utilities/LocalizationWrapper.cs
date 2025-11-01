using System;
using System.IO;
using System.Collections.Generic;
using JMCalloutsRemastered.Stuff;

namespace JMCalloutsRemastered.Utilities
{
 internal static class LocalizationWrapper
 {
 // Short translate helper
 internal static string T(string key)
 {
 try
 {
 if (string.IsNullOrEmpty(key)) return string.Empty;
 return Localization.Translate(key) ?? key;
 }
 catch
 {
 return key ?? string.Empty;
 }
 }

 // Translate and format
 internal static string TF(string key, params object[] args)
 {
 var txt = T(key);
 try
 {
 if (args == null || args.Length ==0) return txt;
 return string.Format(txt, args);
 }
 catch
 {
 return txt;
 }
 }

 // Build a subtitle string with speaker label that matches existing style
 internal static string SpeakerSubtitle(string speakerKeyOrName, string textKeyOrText, params object[] args)
 {
 string speaker = string.IsNullOrEmpty(speakerKeyOrName) ? string.Empty : T(speakerKeyOrName);
 string text = TF(textKeyOrText, args);

 if (string.IsNullOrEmpty(speaker))
 return text;

 return $"~b~{speaker}~w~: {text}";
 }

 // Create a DialogLine using translated speaker/text
 internal static JMCommonLib.DialogLine Dialog(string speakerKeyOrName, string textKeyOrText, string animDict = null, string animName = null, AnimationFlags flags = AnimationFlags.None, params object[] args)
 {
 string speaker = string.IsNullOrEmpty(speakerKeyOrName) ? string.Empty : T(speakerKeyOrName);
 string text = TF(textKeyOrText, args);
 return new JMCommonLib.DialogLine(speaker, text, animDict, animName, flags);
 }

 // Load default localization file if present
 internal static void LoadDefaultLocalization()
 {
 try
 {
 var baseDir = AppDomain.CurrentDomain.BaseDirectory;
 var path = Path.Combine(baseDir, "plugins", "LSPDFR", "JMCalloutsRemastered", "localization.json");
 if (File.Exists(path))
 {
 Localization.Load(path);
 if (Settings.EnableDebugLogging)
 {
 Game.LogTrivial("Localization: loaded file: " + path);
 }
 }
 }
 catch (Exception ex)
 {
 LoggingManager.Log("LocalizationWrapper.LoadDefaultLocalization error: " + ex.Message, LoggingManager.LogLevel.Warning);
 }
 }
 }
}
