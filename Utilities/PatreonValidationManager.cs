using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace JMCalloutsRemastered.Utilities
{
    public class PatreonValidationManager
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<bool> IsUserPatron(string accessToken, string requiredTier)
        {
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.GetStringAsync(
                "https://www.patreon.com/api/oauth2/v2/identity?include=memberships&fields%5Bmember%5D=patron_status,currently_entitled_tiers"
            );

            var json = JObject.Parse(response);

            var status = json["included"]?[0]?["attributes"]?["patron_status"]?.ToString();
            var tiers = json["included"]?[0]?["attributes"]?["currently_entitled_tiers"]?.ToString();

            if (status == "active_patron" && tiers.Contains(requiredTier))
                return true;

            return false;
        }
    }
}
