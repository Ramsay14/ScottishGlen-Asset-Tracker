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
            Timeout = TimeSpan.FromSeconds(120)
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


        public async Task<List<VulnerabilitiesInfo>> GetVulnerabilitiesAsync(string cpeMatch)
        {
            // Checks user permissions
            if (!Session.Admin)
            {
                throw new UnauthorizedAccessException("Admin permissions are required.");
            }

            // Validate CPE pattern
            if (string.IsNullOrWhiteSpace(cpeMatch))
            {
                throw new ArgumentException("A valid CPE search pattern is required.");
            }

            List<VulnerabilitiesInfo> vulnerabilities = new List<VulnerabilitiesInfo>();

            int startIndex = 0;
            int totalResults = 0;
            const int resultsPerPage = 200;

            do
            {
                if (!Session.Admin)
                {
                    throw new UnauthorizedAccessException("Admin permissions are required.");
                }

                // Constructs the API request url
                string requestUrl = ApiUrl + "?virtualMatchString=" + Uri.EscapeDataString(cpeMatch) + "&resultsPerPage=" + resultsPerPage + "&startIndex=" + startIndex + "&noRejected";

                // Sends API request
                using (HttpResponseMessage response = await client.GetAsync(requestUrl))
                {
                    response.EnsureSuccessStatusCode();
                    // Reads JSON response
                    string json = await response.Content.ReadAsStringAsync();

                    JObject data = JObject.Parse(json);

                    // Gets number of matching records
                    totalResults = data["totalResults"].Value<int>();

                    // Gets current page of vulnerabilities 
                    JArray records = data["vulnerabilities"] as JArray;

                    if (records == null)
                    {
                        throw new InvalidOperationException("Invalid vulnerability response.");
                    }

                    if (records.Count == 0)
                    {
                        if (startIndex < totalResults)
                        {
                            throw new InvalidOperationException("Invalid vulnerability response.");
                        }

                        break;
                    }

                    // Process each vulnerability
                    foreach (JToken record in records)
                    {
                        VulnerabilitiesInfo vulnerability = ParseVulnerability(record["cve"]);

                        // Only stores high and critical results
                        if (vulnerability != null)
                        {
                            vulnerabilities.Add(vulnerability);
                        }
                    }
                    startIndex += records.Count;
                }

                // Adds delay between API requests
                if (startIndex < totalResults)
                {
                    await Task.Delay(6000);
                }

            } while (startIndex < totalResults);

            // Removes duplicates and sorts by severity
            return vulnerabilities
                .GroupBy(v => v.CVEID)
                .Select(group => group.First())
                .OrderByDescending(v => v.CVSSScore)
                .ThenBy(v => v.CVEID)
                .ToList();
        }

        // Converts NVD vulnerability into a VulnerabilityInfo object
        private VulnerabilitiesInfo ParseVulnerability(JToken cve)
        {
            if (cve == null)
            {
                return null;
            }

            // Get CVE identifier
            string cveID = (string)cve["id"];

            if (string.IsNullOrWhiteSpace(cveID))
            {
                return null;
            }

            // Gets available CVSS metrics
            JToken metrics = cve["metrics"];

            if (metrics == null)
            {
                return null;
            }

            // Prioritise newer CVSS scoring versions
            JToken metric = GetPreferredMetric(metrics["cvssMetricV40"]) ?? GetPreferredMetric(metrics["cvssMetricV31"]) ?? GetPreferredMetric(metrics["cvssMetricV30"]);

            // Skips vulnerabilities without supported CVSS scores
            if (metric == null)
            {
                return null;
            }

            JToken cvssData = metric["cvssData"];

            if (cvssData == null)
            {
                return null;
            }

            // Gets CVSS score
            double? score = (double)cvssData["baseScore"];

            if (!score.HasValue || score.Value < 7.0 || score.Value > 10.0)
            {
                return null;
            }

            // Determines severity
            string severity = score.Value >= 9.0 ? "CRITICAL" : "HIGH";

            // Gets vulnerability description
            JArray descriptions = cve["descriptions"] as JArray;

            JToken englishDescription = descriptions?.FirstOrDefault(d => (string)d["lang"] == "en");

            string description = (string)englishDescription?["value"] ?? "No English decription available.";

            // Creates vulnerability model
            return new VulnerabilitiesInfo
            {
                CVEID = cveID,
                Description = description,
                Severity = severity,
                CVSSScore = score.Value,
                CVSSVersion = (string)cvssData["version"],
                PublishDate = (string)cve["published"]
            };
        }

        // Selects preferred CVSS assessment
        private JToken GetPreferredMetric(JToken metrics)
        {
            JArray metricList = metrics as JArray;

            if (metricList == null || metricList.Count == 00)
            {
                return null;
            }

            // Prefers primary assessment
            JToken primaryMetric = metricList.FirstOrDefault(m => (string)m["type"] == "Primary" && m["cvssData"]?["baseScore"] != null);

            // Uses another assessment if it has too
            return primaryMetric ?? metricList.FirstOrDefault(m => m["cvssData"]?["baseScore"] != null);
        }
    }
}
