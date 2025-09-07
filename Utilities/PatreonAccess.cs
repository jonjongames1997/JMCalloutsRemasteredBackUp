using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace JMCalloutsRemastered.Utilities
{
    public class PatreonMember
    {
        public string Username { get; set; }
        public string Tier { get; set; }
        public string Email { get; set; }
        public string JoinDate { get; set; }
        // Add more properties as needed
    }

    public static class PatreonMembersAccess
    {
        public static Dictionary<string, PatreonMember> PatreonMembers { get; private set; } = new Dictionary<string, PatreonMember>(StringComparer.OrdinalIgnoreCase);

        static PatreonMembersAccess()
        {
            LoadPatreonMembers();
        }

        private static void LoadPatreonMembers()
        {
            PatreonMembers.Clear();
            var lines = File.ReadAllLines("JMCalloutsRemastered.ini");
            PatreonMember currentMember = null;
            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();
                if (line.StartsWith("[PatreonMember:", StringComparison.OrdinalIgnoreCase) && line.EndsWith("]"))
                {
                    var username = line.Substring(15, line.Length - 16).Trim();
                    currentMember = new PatreonMember { Username = username };
                    PatreonMembers[username] = currentMember;
                    continue;
                }
                if (currentMember != null)
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith(";") || line.StartsWith("["))
                    {
                        if (line.StartsWith("["))
                            currentMember = null; // End of this member's section
                        continue;
                    }
                    var parts = line.Split(new[] { '=' }, 2);
                    if (parts.Length == 2)
                    {
                        var key = parts[0].Trim();
                        var value = parts[1].Trim();
                        switch (key.ToLowerInvariant())
                        {
                            case "tier":
                                currentMember.Tier = value;
                                break;
                            case "email":
                                currentMember.Email = value;
                                break;
                            case "joindate":
                                currentMember.JoinDate = value;
                                break;
                            // Add more cases for additional properties
                        }
                    }
                }
            }
        }

        public static bool IsPatreonMember(string username)
        {
            return PatreonMembers.ContainsKey(username);
        }

        public static PatreonMember GetPatreonMember(string username)
        {
            PatreonMembers.TryGetValue(username, out var member);
            return member;
        }

        public static bool HasActivePatreonTier(string username, string requiredTier = null)
        {
            if (!PatreonMembers.TryGetValue(username, out var member))
                return false;
            if (string.IsNullOrEmpty(requiredTier))
                return !string.IsNullOrEmpty(member.Tier);
            return string.Equals(member.Tier, requiredTier, StringComparison.OrdinalIgnoreCase);
        }

        public static void UpdatePatreonMember(PatreonMember updatedMember)
        {
            if (updatedMember == null || string.IsNullOrWhiteSpace(updatedMember.Username))
                throw new ArgumentException("Invalid member.");

            // Update in-memory dictionary
            PatreonMembers[updatedMember.Username] = updatedMember;

            // Read all lines from the INI file
            var iniPath = "JMCalloutsRemastered.ini";
            var lines = File.ReadAllLines(iniPath).ToList();

            // Find the section for the member
            string sectionHeader = $"[PatreonMember:{updatedMember.Username}]";
            int sectionStart = lines.FindIndex(l => l.Trim().Equals(sectionHeader, StringComparison.OrdinalIgnoreCase));
            int sectionEnd = sectionStart;

            // Find where the section ends (next section or end of file)
            if (sectionStart != -1)
            {
                sectionEnd++;
                while (sectionEnd < lines.Count && !lines[sectionEnd].Trim().StartsWith("["))
                    sectionEnd++;
                // Remove old section lines
                lines.RemoveRange(sectionStart, sectionEnd - sectionStart);
            }
            else
            {
                // Section does not exist, add at end
                sectionStart = lines.Count;
            }

            // Prepare new section lines
            var newSection = new List<string>
            {
                sectionHeader,
                $"Tier = {updatedMember.Tier ?? ""}",
                $"Email = {updatedMember.Email ?? ""}",
                $"JoinDate = {updatedMember.JoinDate ?? ""}"
                // Add more properties as needed
            };

            // Insert new section
            lines.InsertRange(sectionStart, newSection);

            // Write back to file
            File.WriteAllLines(iniPath, lines);
        }
    }
}
