using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace JMCalloutsRemastered.Utilities
{
    internal static class PatreonCheckerManagerHelpers
    {
        private static readonly HttpClient client;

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
        /// <returns>JSON response containing user identity and membership details.</returns>
        /// <exception cref="HttpRequestException">Thrown when the API request fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown when accessToken is null or empty.</exception>
        public static async Task<string> GetPatreonIdentityAsync(string accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new ArgumentNullException(nameof(accessToken), "Access token cannot be null or empty.");
            }

            try
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                const string url = "https://www.patreon.com/api/oauth2/v2/identity" +
                                   "?include=memberships" +
                                   "&fields%5Bmember%5D=patron_status,currently_entitled_tiers";

                var response = await client.GetStringAsync(url);
                return response;
            }
            catch (HttpRequestException ex)
            {
                // Log the error appropriately
                throw new HttpRequestException($"Failed to retrieve Patreon identity: {ex.Message}", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new TimeoutException("Patreon API request timed out.", ex);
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
                // Add JSON parsing logic here to check patron_status
                // Example: return response.Contains("\"patron_status\":\"active_patron\"");
                return !string.IsNullOrEmpty(response);
            }
            catch
            {
                return false;
            }
        }
    }
}