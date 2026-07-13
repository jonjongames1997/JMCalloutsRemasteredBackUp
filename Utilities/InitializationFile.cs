using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace JMCalloutsRemastered
{
    /// <summary>
    /// Compatible InitializationFile helper used by Settings.cs
    /// Provides Read/Write helpers and a safe ReCreate() that ensures the file exists.
    /// </summary>
    internal class InitializationFile
    {
        private readonly string _path;

        [DllImport("kernel32", CharSet = CharSet.Auto)]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        [DllImport("kernel32", CharSet = CharSet.Auto)]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        public InitializationFile(string path)
        {
            _path = path ?? throw new ArgumentNullException(nameof(path));
        }

        /// <summary>
        /// Ensures directory exists and the INI file exists. Does NOT overwrite existing file.
        /// </summary>
        public void ReCreate()
        {
            var dir = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            if (!File.Exists(_path))
            {
                // Create empty file
                using (File.Create(_path)) { }
            }
        }

        public void Write(string section, string key, bool value)
        {
            WritePrivateProfileString(section, key, value ? "true" : "false", _path);
        }

        public void Write(string section, string key, string value)
        {
            WritePrivateProfileString(section, key, value ?? string.Empty, _path);
        }

        public void Write<TEnum>(string section, string key, TEnum value) where TEnum : struct, Enum
        {
            WritePrivateProfileString(section, key, value.ToString(), _path);
        }

        public bool ReadBoolean(string section, string key, bool defaultValue)
        {
            var s = ReadString(section, key, defaultValue ? "true" : "false");
            if (bool.TryParse(s, out bool b)) return b;
            // Accept 1/0 as well
            if (s == "1") return true;
            if (s == "0") return false;
            return defaultValue;
        }

        public string ReadString(string section, string key, string defaultValue)
        {
            var retVal = new StringBuilder(512);
            try
            {
                GetPrivateProfileString(section, key, defaultValue ?? string.Empty, retVal, retVal.Capacity, _path);
                return retVal.ToString();
            }
            catch
            {
                return defaultValue ?? string.Empty;
            }
        }

        public TEnum ReadEnum<TEnum>(string section, string key, TEnum defaultValue) where TEnum : struct, Enum
        {
            var s = ReadString(section, key, defaultValue.ToString());
            if (Enum.TryParse<TEnum>(s, true, out var result)) return result;
            return defaultValue;
        }
    }
}