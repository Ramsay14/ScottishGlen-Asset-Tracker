using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Runtime.CompilerServices;

namespace ScottishGlen_Asset_Tracker
{
    // Handles communication with the national vulnerability database API
    public class NvdService
    {
        private const string ApiUrl = "https://services.nvd.nist.gov/rest/json/cves/2.0";

        // Reuses HTTP client between requests
        private static readonly HttpClient client = new HttpClient()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        // Tests communication with NVD API
        public async Task<int> TestConnAsync()
        {
            // Checks user permissions
            if (!Session.Admin)
            {
                throw new UnauthorizedAccessException("Admin permissions are required.");
            }

            // Limits the response to one vulnerability
            string requestUrl = ApiUrl + "?resultsPerPage=1";

            // Sends an Asynchronous HTTP GET request
            using (HttpResponseMessage response = await client.GetAsync(requestUrl))
            {
                // Checks if request was successful
                response.EnsureSuccessStatusCode();

                // Reads JSON response
                string json = await response.Content.ReadAsStringAsync();

                // Converts the JSON into JObject
                JObject data = JObject.Parse(json);

                // Retrieves matching CVEs
                int totalResults = data["totalResults"].Value<int>();

                return totalResults;
            }
        }
    }
}
