using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScottishGlen_Asset_Tracker
{
    internal class VulnerabilitiesInfo
    {
        // Unique vulnerability tracker
        public string CVEID { get; set; }

        // Description of the vulnerability
        public string Description { get; set; }

        // Severity classification
        public string Severity { get; set; }

        // CVSS base score
        public double CVSSScore { get; set; }

        // Version of the CVSS scoring system
        public string CVSSVersion { get; set; }

        // Date the vulnerability was published
        public string PublishDate { get; set; }
    }
}
