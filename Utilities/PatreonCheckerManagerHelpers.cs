using System.Net.Http;

namespace JMCalloutsRemastered.Utilities
{
    internal static class PatreonCheckerManagerHelpers
    {
        private static readonly HttpClient client = new HttpClient();

        static async System.Threading.Tasks.Task Main(string[] args)
        {
            string accessToken = "pblL5OZk8fFAEGh6kUC5N3W39RfImAth7B28LGRA_rM"; // from OAuth login

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            string url = "https://www.patreon.com/api/oauth2/v2/identity" +
                         "?include=memberships" +
                         "&fields%5Bmember%5D=patron_status,currently_entitled_tiers";

            var response = await client.GetStringAsync(url);
            Console.WriteLine(response);
        }
    }
}