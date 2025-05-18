using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JMCalloutsRemastered.Utilities
{
    public static class PatreonMembersAccess
    {
        public static List<string> PatreonMembers { get; private set; } = new List<string>();

        static PatreonMembersAccess()
        {
            LoadPatreonMembers();
        }

        private static void LoadPatreonMembers()
        {
            // Example: Read from INI file (simplified)
            var lines = File.ReadAllLines("JMCalloutsRemastered.ini");
            foreach (var line in lines)
            {
                if (line.StartsWith("Members =", StringComparison.OrdinalIgnoreCase))
                {
                    var members = line.Substring("Members =".Length)
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(m => m.Trim())
                        .ToList();
                    PatreonMembers = members;
                }
            }
        }

        public static bool IsPatreonMember(string username)
        {
            return PatreonMembers.Contains(username, StringComparer.OrdinalIgnoreCase);
        }
    }
}
