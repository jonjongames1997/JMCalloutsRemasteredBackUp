using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Rage;
using Newtonsoft.Json.Linq;
using Task = System.Threading.Tasks.Task;

namespace JMCalloutsRemastered.Utilities
{
    /// <summary>
    /// Utility to retrieve Patreon tier IDs for configuration.
    /// Use this once to get your tier IDs, then update PatreonCheckerManagerHelpers.
    /// </summary>
    internal static class PatreonTierIdRetriever
    {
        private static readonly HttpClient client = new HttpClient();

        /// <summary>
        /// Retrieves all campaign tiers for the authenticated creator.
        /// This is a one-time setup tool to get your tier IDs.
        /// </summary>
        /// <param name="creatorAccessToken">Your creator access token from Patreon.</param>
        public static async Task RetrieveAndLogTierIdsAsync(string creatorAccessToken)
        {
            if (string.IsNullOrWhiteSpace(creatorAccessToken))
            {
                Game.LogTrivial("[JMCallouts Patreon Setup ERROR]: Creator access token is required.");
                Game.Console.Print("[ERROR]: Please provide a valid creator access token.");
                return;
            }

            try
            {
                client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", creatorAccessToken);

                // Get campaign and tiers
                string campaignUrl = "https://www.patreon.com/api/oauth2/v2/campaigns?include=tiers&fields[tier]=title,amount_cents,published";
                
                Game.Console.Print();
                Game.Console.Print("=============================================== Patreon Tier ID Retriever ================================================");
                Game.Console.Print();
                Game.Console.Print("[LOG]: Fetching Patreon campaign and tier information...");
                
                var response = await client.GetStringAsync(campaignUrl);
                var jsonResponse = JObject.Parse(response);

                Game.Console.Print("[LOG]: Successfully retrieved campaign data!");
                Game.Console.Print();
                Game.Console.Print("=== YOUR PATREON TIERS ===");
                Game.Console.Print();

                // Parse tiers from included section
                var included = jsonResponse["included"] as JArray;
                if (included != null)
                {
                    foreach (var item in included)
                    {
                        var type = item["type"]?.ToString();
                        if (type == "tier")
                        {
                            string tierId = item["id"]?.ToString();
                            string title = item["attributes"]?["title"]?.ToString();
                            int amountCents = item["attributes"]?["amount_cents"]?.Value<int>() ?? 0;
                            bool published = item["attributes"]?["published"]?.Value<bool>() ?? false;

                            decimal amountDollars = amountCents / 100.0m;

                            Game.Console.Print($"Tier ID: {tierId}");
                            Game.Console.Print($"  Title: {title}");
                            Game.Console.Print($"  Amount: ${amountDollars:F2}/month");
                            Game.Console.Print($"  Published: {published}");
                            Game.Console.Print();

                            LoggingManager.Log($"Patreon Tier - ID: {tierId}, Title: {title}, Amount: ${amountDollars:F2}");
                        }
                    }
                }

                Game.Console.Print("=== COPY THESE TIER IDS ===");
                Game.Console.Print("Update the tierMapping dictionary in PatreonCheckerManagerHelpers.cs with these IDs.");
                Game.Console.Print();
                Game.Console.Print("Example:");
                Game.Console.Print("private static readonly Dictionary<string, PatreonTier> tierMapping = new Dictionary<string, PatreonTier>");
                Game.Console.Print("{");
                
                if (included != null)
                {
                    foreach (var item in included)
                    {
                        if (item["type"]?.ToString() == "tier")
                        {
                            string tierId = item["id"]?.ToString();
                            string title = item["attributes"]?["title"]?.ToString();
                            int amountCents = item["attributes"]?["amount_cents"]?.Value<int>() ?? 0;
                            decimal amountDollars = amountCents / 100.0m;

                            // Suggest tier based on price
                            string suggestedTier = "PatreonTier.Supporter";
                            if (amountDollars >= 20) suggestedTier = "PatreonTier.Elite";
                            else if (amountDollars >= 10) suggestedTier = "PatreonTier.Premium";
                            else if (amountDollars >= 100) suggestedTier = "PatreonTier.Lifetime";

                            Game.Console.Print($"    {{ \"{tierId}\", {suggestedTier} }},  // {title} - ${amountDollars:F2}/month");
                        }
                    }
                }
                
                Game.Console.Print("};");
                Game.Console.Print();
                Game.Console.Print("===============================================================================================================");
                Game.Console.Print();

                LoggingManager.Log("Patreon tier IDs retrieved and logged successfully.");
            }
            catch (HttpRequestException ex)
            {
                Game.LogTrivial($"[JMCallouts Patreon Setup ERROR]: HTTP request failed - {ex.Message}");
                Game.Console.Print($"[ERROR]: Failed to retrieve tier data - {ex.Message}");
                LoggingManager.Log($"Patreon tier retrieval failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[JMCallouts Patreon Setup ERROR]: {ex.Message}");
                Game.Console.Print($"[ERROR]: {ex.Message}");
                LoggingManager.Log($"Patreon tier retrieval error: {ex.Message}");
            }
        }
    }
}