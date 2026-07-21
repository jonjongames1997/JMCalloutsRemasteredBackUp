using System;
using System.IO;
using System.Net;
using System.Text;
using NAudio.Wave;
using Rage;

namespace JMCalloutsRemastered.Utilities
{
    /// <summary>
    /// Provides on-the-fly text-to-speech using the Google Gemini TTS API.
    /// Audio is synthesized and played directly through NAudio without saving to disk.
    /// </summary>
    public static class GeminiTTSManager
    {
        private const string ApiEndpoint =
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-preview-tts:generateContent";

        private static WaveOutEvent _outputDevice;
        private static readonly object _lock = new object();

        /// <summary>
        /// Speaks the supplied text using Gemini TTS on a background GameFiber.
        /// Falls back silently if TTS is disabled or the API key is missing.
        /// </summary>
        /// <param name="text">The text to synthesize and speak.</param>
        /// <param name="voiceName">
        /// Override the voice from Settings. Available prebuilt voices include:
        /// Aoede, Charon, Fenrir, Kore, Puck, Leda, Orus, Zephyr, and more.
        /// Leave null to use the value from JMCalloutsRemastered.ini.
        /// </param>
        /// <param name="volume">Playback volume 0.0–1.0.</param>
        public static void Speak(string text, string voiceName = null, float volume = 1.0f)
        {
            if (!Settings.EnableGeminiTTS) return;

            if (string.IsNullOrWhiteSpace(Settings.GeminiApiKey))
            {
                Game.LogTrivial("[GeminiTTS] GeminiApiKey is not set in JMCalloutsRemastered.ini.");
                return;
            }

            string voice = voiceName ?? Settings.GeminiTTSVoice;

            GameFiber.StartNew(() =>
            {
                try
                {
                    byte[] pcmBytes = RequestTTS(text, voice);
                    if (pcmBytes == null || pcmBytes.Length == 0)
                    {
                        Game.LogTrivial("[GeminiTTS] Received empty audio response from Gemini.");
                        return;
                    }

                    PlayPcmBytes(pcmBytes, volume);
                }
                catch (Exception ex)
                {
                    Game.LogTrivial($"[GeminiTTS] Error: {ex.Message}");
                    if (Settings.EnableDebugLogging)
                        LoggingManager.Log($"[GeminiTTS] Exception: {ex}");
                }
            });
        }

        /// <summary>Stops any currently playing Gemini TTS audio.</summary>
        public static void Stop()
        {
            lock (_lock)
            {
                if (_outputDevice != null)
                {
                    _outputDevice.Stop();
                    _outputDevice.Dispose();
                    _outputDevice = null;
                }
            }
        }

        // ── Private helpers ──────────────────────────────────────────────────────

        private static byte[] RequestTTS(string text, string voiceName)
        {
            string json = $@"{{
  ""contents"": [{{
    ""parts"": [{{""text"": {EscapeJsonString(text)}}}]
  }}],
  ""generationConfig"": {{
    ""responseModalities"": [""AUDIO""],
    ""speechConfig"": {{
      ""voiceConfig"": {{
        ""prebuiltVoiceConfig"": {{
          ""voiceName"": ""{voiceName}"",
        }}
      }}
    }}
  }}
}}";

            string url = $"{ApiEndpoint}?key={Settings.GeminiApiKey}";
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Timeout = 15000;

            byte[] bodyBytes = Encoding.UTF8.GetBytes(json);
            request.ContentLength = bodyBytes.Length;

            using (var stream = request.GetRequestStream())
                stream.Write(bodyBytes, 0, bodyBytes.Length);

            using (var response = (HttpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                string responseJson = reader.ReadToEnd();
                if (Settings.EnableDebugLogging)
                    LoggingManager.Log($"[GeminiTTS] Response length: {responseJson.Length} chars");
                return ParseBase64Audio(responseJson);
            }
        }

        /// <summary>
        /// Extracts the base-64 inline audio data from the Gemini JSON response.
        /// Uses simple string parsing to avoid adding a JSON library dependency.
        /// </summary>
        private static byte[] ParseBase64Audio(string json)
        {
            const string marker = "\"data\":\"";
            int start = json.IndexOf(marker, StringComparison.Ordinal);
            if (start < 0)
            {
                Game.LogTrivial("[GeminiTTS] Could not find audio data in API response.");
                if (Settings.EnableDebugLogging)
                    LoggingManager.Log($"[GeminiTTS] Full response: {json}");
                return null;
            }

            start += marker.Length;
            int end = json.IndexOf('"', start);
            if (end < 0) return null;

            return Convert.FromBase64String(json.Substring(start, end - start));
        }

        /// <summary>
        /// Plays raw 24 kHz / 16-bit / mono PCM bytes — Gemini's default TTS output format.
        /// </summary>
        private static void PlayPcmBytes(byte[] pcmBytes, float volume)
        {
            lock (_lock)
            {
                Stop();

                // Gemini TTS returns LINEAR16 PCM: 24000 Hz, 16-bit, mono
                var format = new WaveFormat(24000, 16, 1);

                using (var ms = new MemoryStream(pcmBytes))
                using (var rawReader = new RawSourceWaveStream(ms, format))
                {
                    var volumeStream = new Wave16ToFloatProvider(rawReader);
                    _outputDevice = new WaveOutEvent();
                    _outputDevice.Init(volumeStream);
                    _outputDevice.Volume = Math.Max(0f, Math.Min(1f, volume));
                    _outputDevice.Play();

                    if (Settings.EnableDebugLogging)
                        Game.LogTrivial($"[GeminiTTS] Playing {pcmBytes.Length / 2} samples.");

                    // Block the fiber until playback finishes
                    while (_outputDevice != null &&
                           _outputDevice.PlaybackState == PlaybackState.Playing)
                    {
                        GameFiber.Sleep(100);
                    }
                }
            }
        }

        private static string EscapeJsonString(string text)
        {
            return "\"" + text
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r") + "\"";
        }
    }
}
