using System.Windows.Forms;

namespace JMCalloutsRemastered.Utilities
{
    internal static class MenuGlobals
    {
        internal static class theApplication
        {
            public static bool debugLogging { get; set; }
            public static string configFilePath { get; set; }
            public static string ConfigFileName { get; set; }
            public static string pluginName { get; set; }
        }
    }
}
