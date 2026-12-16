using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlen_Asset_Tracker
{
    // Converts operating system info into CPE search patterns
    public static class CpeMapper
    {
        public static string GetCpeMatch(string OSName, string OSVersion, string manufacturer)
        {
            if (string.IsNullOrWhiteSpace(OSName) || string.IsNullOrWhiteSpace(OSVersion) || string.IsNullOrWhiteSpace(manufacturer))
            {
                return null;
            }

            OSName = OSName.Trim().ToLowerInvariant();
            OSVersion = OSVersion.Trim();
            manufacturer = manufacturer.Trim().ToLowerInvariant();

            // Checks Microsoft operating systems
            if (manufacturer.Contains("microsoft"))
            {
                Version version;

                // Converts OS version into Version object
                if (!Version.TryParse(OSVersion, out version))
                {
                    return null;
                }

                // Checks Windows version format
                if (version.Major != 10 || version.Minor != 0)
                {
                    return null;
                }

                // Windows 10 version 22H2
                if (OSName.Contains("windows 10") && version.Build == 19045) 
                {
                    return "cpe:2.3:o:microsoft:windows_10_22h2:*:*:*:*:*:*:*:*";
                }

                // Windows 11 version 23H2
                if (OSName.Contains("windows 11") && version.Build == 22631)
                {
                    return "cpe:2.3:o:microsoft:windows_11_23h2:*:*:*:*:*:*:*:*";
                }

                // Windows 11 version 24H2
                if (OSName.Contains("windows 11") && version.Build == 26100)
                {
                    return "cpe:2.3:o:microsoft:windows_11_24h2:*:*:*:*:*:*:*:*";
                }

                // Windows 11 version 26H2
                if (OSName.Contains("windows 11") && version.Build == 26300)
                {
                    return "cpe:2.3:o:microsoft:windows_11_26h2:*:*:*:*:*:*:*:*";
                }
            }

            // Checks for Ubuntu 24.04
            if (manufacturer.Contains("canonical") && OSName.Contains("ubuntu"))
            {
                if (OSVersion == "24.04" || OSVersion.StartsWith("24.04"))
                {
                    return "cpe:2.3:o:canonical:ubuntu_linux:24.04:*:*:*:*:*:*:*";
                }
            }

            // Return nothing if operating system is not supported
            return null;
        }
    }
}
