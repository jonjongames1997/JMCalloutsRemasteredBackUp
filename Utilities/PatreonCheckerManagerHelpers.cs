using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Rage;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Task = System.Threading.Tasks.Task;

namespace JMCalloutsRemastered.Utilities
{
    /// <summary>
    /// Patreon tier levels for feature unlocking.
    /// </summary>
    internal enum PatreonTier
    {
        None = 0,
        Supporter = 1,      // $3-5/month tier
        Premium = 2,        // $10/month tier
        Elite = 3,          // $20+/month tier
        Lifetime = 99       // Special lifetime supporter tier
    }

    /// <summary>
    /// Manages Patreon authentication and tier-based feature unlocking.
    /// </summary>
    internal static class PatreonCheckerManagerHelpers
    {
        private static readonly HttpClient client;
        private const string PatreonApiUrl = "https://www.patreon.com/api/oauth2/v2/identity?include=memberships&fields%5Bmember%5D=patron_status,currently_entitled_tiers";
        
        // Cached patron information
        private static PatreonTier cachedTier = PatreonTier.None;
        private static DateTime lastCheckTime = DateTime.MinValue;
        private static readonly TimeSpan cacheExpiration = TimeSpan.FromHours(6);

        // Define your Patreon tier IDs here (get these from Patreon API)
        private static readonly Dictionary<string, PatreonTier> tierMapping = new Dictionary<string, PatreonTier>
        {
            { "1234567", PatreonTier.Supporter },  // Your actual $5/month tier ID
            { "2345678", PatreonTier.Premium },    // Your actual $10/month tier ID
            { "3456789", PatreonTier.Elite },      // Your actual $20/month tier ID
            { "9999999", PatreonTier.Lifetime }    // Your actual lifetime tier ID
        };

        static PatreonCheckerManagerHelpers()
        {
            client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        /// <summary>
        /// Retrieves the Patreon identity and membership information for the authenticated user.
        /// </summary>
        /// <param name="accessToken">OAuth access token for Patreon API authentication.</param>
        /// <returns>JSON response containing user identity and membership details, or null on failure.</returns>
        public static async Task<string> GetPatreonIdentityAsync(string accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JMCallouts Patreon]: Access token is null or empty.");
                    LoggingManager.Log("Patreon access token validation failed - token is null or empty.");
                }
                return null;
            }

            try
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await client.GetStringAsync(PatreonApiUrl);

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("[JMCallouts Patreon]: Successfully retrieved Patreon identity.");
                    LoggingManager.Log("Patreon identity retrieved successfully.");
                }

                return response;
            }
            catch (HttpRequestException ex)
            {
                Game.LogTrivial($"[JMCallouts Patreon ERROR]: Failed to retrieve Patreon identity - {ex.Message}");
                LoggingManager.Log($"Patreon API request failed: {ex.Message}");
                
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JMCallouts Patreon ERROR]: Stack trace: {ex.StackTrace}");
                }
                
                return null;
            }
            catch (TaskCanceledException ex)
            {
                Game.LogTrivial("[JMCallouts Patreon ERROR]: Patreon API request timed out.");
                LoggingManager.Log($"Patreon API request timed out: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCallouts Patreon ERROR]: Unexpected error - {ex.Message}");
                LoggingManager.Log($"Unexpected Patreon error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Validates if the user has an active Patreon membership with entitled tiers.
        /// </summary>
        /// <param name="accessToken">OAuth access token for Patreon API authentication.</param>
        /// <returns>True if the user is an active patron, false otherwise.</returns>
        public static async Task<bool> IsActivePatronAsync(string accessToken)
        {
            try
            {
                var response = await GetPatreonIdentityAsync(accessToken);
                
                if (string.IsNullOrEmpty(response))
                {
                    return false;
                }

                // Parse JSON response using Newtonsoft.Json
                var jsonResponse = JObject.Parse(response);
                var patronStatus = jsonResponse.SelectToken("data.attributes.patron_status")?.ToString();

                bool isActive = patronStatus == "active_patron";

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JMCallouts Patreon]: Patron status check - Active: {isActive}, Status: {patronStatus ?? "null"}");
                    LoggingManager.Log($"Patreon status verified - Active: {isActive}");
                }

                return isActive;
            }
            catch (JsonException ex)
            {
                Game.LogTrivial($"[JMCallouts Patreon ERROR]: Failed to parse Patreon response - {ex.Message}");
                LoggingManager.Log($"Patreon JSON parsing error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCallouts Patreon ERROR]: Error checking patron status - {ex.Message}");
                LoggingManager.Log($"Patreon status check error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Gets the list of tier IDs the patron is currently entitled to.
        /// </summary>
        /// <param name="accessToken">OAuth access token for Patreon API authentication.</param>
        /// <returns>Array of tier IDs, or empty array if none found.</returns>
        public static async Task<string[]> GetEntitledTiersAsync(string accessToken)
        {
            try
            {
                var response = await GetPatreonIdentityAsync(accessToken);
                
                if (string.IsNullOrEmpty(response))
                {
                    return new string[0];
                }

                var jsonResponse = JObject.Parse(response);
                var tiers = jsonResponse.SelectToken("data.attributes.currently_entitled_tiers") as JArray;

                if (tiers == null || tiers.Count == 0)
                {
                    if (Settings.EnableDebugLogging)
                    {
                        Game.LogTrivial("[JMCallouts Patreon]: No entitled tiers found.");
                    }
                    return new string[0];
                }

                var tierIds = new string[tiers.Count];
                for (int i = 0; i < tiers.Count; i++)
                {
                    tierIds[i] = tiers[i].ToString();
                }

                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JMCallouts Patreon]: Found {tierIds.Length} entitled tier(s).");
                    LoggingManager.Log($"Patreon entitled tiers: {string.Join(", ", tierIds)}");
                }

                return tierIds;
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCallouts Patreon ERROR]: Error retrieving entitled tiers - {ex.Message}");
                LoggingManager.Log($"Patreon tier retrieval error: {ex.Message}");
                return new string[0];
            }
        }

        /// <summary>
        /// Gets the highest Patreon tier level for the authenticated user.
        /// Uses caching to reduce API calls.
        /// </summary>
        /// <param name="accessToken">OAuth access token for Patreon API authentication.</param>
        /// <param name="forceRefresh">Force refresh the cache even if not expired.</param>
        /// <returns>The highest PatreonTier level the user is entitled to.</returns>
        public static async Task<PatreonTier> GetPatreonTierAsync(string accessToken, bool forceRefresh = false)
        {
            // Check cache validity
            if (!forceRefresh && DateTime.Now - lastCheckTime < cacheExpiration)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial($"[JMCallouts Patreon]: Using cached tier: {cachedTier}");
                }
                return cachedTier;
            }

            try
            {
                // Check if user is active patron first
                bool isActive = await IsActivePatronAsync(accessToken);
                if (!isActive)
                {
                    cachedTier = PatreonTier.None;
                    lastCheckTime = DateTime.Now;
                    return PatreonTier.None;
                }

                // Get entitled tiers
                var tierIds = await GetEntitledTiersAsync(accessToken);
                
                // Find highest tier
                PatreonTier highestTier = PatreonTier.None;
                foreach (var tierId in tierIds)
                {
                    if (tierMapping.ContainsKey(tierId))
                    {
                        var tier = tierMapping[tierId];
                        if (tier > highestTier)
                        {
                            highestTier = tier;
                        }
                    }
                }

                cachedTier = highestTier;
                lastCheckTime = DateTime.Now;

                Game.LogTrivial($"[JMCallouts Patreon]: User tier level: {highestTier}");
                LoggingManager.Log($"Patreon tier determined: {highestTier}");

                return highestTier;
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCallouts Patreon ERROR]: Error determining tier level - {ex.Message}");
                LoggingManager.Log($"Patreon tier determination error: {ex.Message}");
                return PatreonTier.None;
            }
        }

        /// <summary>
        /// Checks if a specific feature is unlocked for the current Patreon tier.
        /// </summary>
        /// <param name="requiredTier">The minimum tier required to unlock the feature.</param>
        /// <param name="accessToken">OAuth access token for Patreon API authentication.</param>
        /// <returns>True if the feature is unlocked, false otherwise.</returns>
        public static async Task<bool> IsFeatureUnlockedAsync(PatreonTier requiredTier, string accessToken)
        {
            if (requiredTier == PatreonTier.None)
            {
                return true; // No Patreon required
            }

            var currentTier = await GetPatreonTierAsync(accessToken);
            return currentTier >= requiredTier;
        }

        /// <summary>
        /// Displays a notification to the user based on their Patreon status.
        /// </summary>
        /// <param name="accessToken">OAuth access token for Patreon API authentication.</param>
        public static async Task ShowPatreonStatusNotificationAsync(string accessToken)
        {
            try
            {
                var tier = await GetPatreonTierAsync(accessToken);

                switch (tier)
                {
                    case PatreonTier.Lifetime:
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", 
                            "~w~JM Callouts Remastered", 
                            "~o~Lifetime Supporter!", 
                            "Thank you for your incredible support! ~g~All features unlocked! ~w~:-)");
                        Game.Console.Print("[JMCallouts Patreon]: Lifetime supporter verified - All features unlocked!");
                        break;

                    case PatreonTier.Elite:
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", 
                            "~w~JM Callouts Remastered", 
                            "~p~Elite Tier Verified!", 
                            "Thank you for your elite support! ~g~Premium features unlocked! ~w~:-)");
                        Game.Console.Print("[JMCallouts Patreon]: Elite tier supporter verified!");
                        break;

                    case PatreonTier.Premium:
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", 
                            "~w~JM Callouts Remastered", 
                            "~b~Premium Tier Verified!", 
                            "Thank you for your premium support! ~g~Bonus features unlocked! ~w~:-)");
                        Game.Console.Print("[JMCallouts Patreon]: Premium tier supporter verified!");
                        break;

                    case PatreonTier.Supporter:
                        Game.DisplayNotification("web_jonjongames", "web_jonjongames", 
                            "~w~JM Callouts Remastered", 
                            "~g~Supporter Tier Verified!", 
                            "Thank you for your support! ~g~Exclusive features unlocked! ~w~:-)");
                        Game.Console.Print("[JMCallouts Patreon]: Supporter tier verified!");
                        break;

                    default:
                        Game.DisplayNotification("commonmenu", "mp_alerttriangle", 
                            "~w~JM Callouts Remastered", 
                            "~y~Support on Patreon", 
                            "~w~Consider becoming a patron for ~g~exclusive callouts~w~ and features!");
                        if (Settings.EnableDebugLogging)
                        {
                            Game.Console.Print("[JMCallouts Patreon]: No active Patreon membership found.");
                        }
                        break;
                }

                LoggingManager.Log($"Patreon status notification displayed for tier: {tier}");
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCallouts Patreon ERROR]: Failed to show Patreon status - {ex.Message}");
                LoggingManager.Log($"Patreon status notification error: {ex.Message}");
            }
        }

        /// <summary>
        /// Shows a feature locked notification with upgrade prompt.
        /// </summary>
        /// <param name="featureName">Name of the locked feature.</param>
        /// <param name="requiredTier">The tier required to unlock the feature.</param>
        public static void ShowFeatureLockedNotification(string featureName, PatreonTier requiredTier)
        {
            string tierName = requiredTier.ToString();
            
            Game.DisplayNotification("commonmenu", "mp_alerttriangle", 
                "~w~JM Callouts Remastered", 
                $"~r~Feature Locked: ~w~{featureName}", 
                $"This feature requires ~y~{tierName} Tier~w~ on Patreon. Visit ~b~patreon.com/yourpage~w~ to upgrade!");

            Game.LogTrivial($"[JMCallouts Patreon]: Feature '{featureName}' locked - Requires {tierName} tier");
            LoggingManager.Log($"User attempted to access locked feature: {featureName} (Requires {tierName})");
        }

        /// <summary>
        /// Clears the cached tier information, forcing a refresh on next check.
        /// </summary>
        public static void ClearCache()
        {
            cachedTier = PatreonTier.None;
            lastCheckTime = DateTime.MinValue;
            
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JMCallouts Patreon]: Cache cleared.");
                LoggingManager.Log("Patreon cache cleared.");
            }
        }

        /// <summary>
        /// Gets a user-friendly description of what features are unlocked at each tier.
        /// </summary>
        public static Dictionary<PatreonTier, string[]> GetTierFeatures()
        {
            return new Dictionary<PatreonTier, string[]>
            {
                {
                    PatreonTier.Supporter,
                    new string[]
                    {
                        "Early access to new callouts",
                        "Exclusive supporter badge in-game",
                        "Priority bug fix support",
                        "Access to beta features"
                    }
                },
                {
                    PatreonTier.Premium,
                    new string[]
                    {
                        "All Supporter features",
                        "5 exclusive premium callouts",
                        "Custom callout frequency settings",
                        "Advanced statistics tracking",
                        "Custom officer names and ranks"
                    }
                },
                {
                    PatreonTier.Elite,
                    new string[]
                    {
                        "All Premium features",
                        "10+ exclusive elite callouts",
                        "Custom scenario builder",
                        "Priority feature requests",
                        "Exclusive Discord role and channel",
                        "Behind-the-scenes development updates"
                    }
                },
                {
                    PatreonTier.Lifetime,
                    new string[]
                    {
                        "All Elite features - Forever!",
                        "Lifetime access to all future updates",
                        "Special lifetime supporter badge",
                        "Credits in plugin documentation",
                        "Direct line to developer for feedback"
                    }
                }
            };
        }
    }
}