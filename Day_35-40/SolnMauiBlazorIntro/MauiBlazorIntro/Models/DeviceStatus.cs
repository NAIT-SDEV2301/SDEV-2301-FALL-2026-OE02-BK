using System;
using System.Collections.Generic;
using System.Text;

namespace MauiBlazorIntro.Models
{
    namespace MauiBlazorIntro.Models;

    public class DeviceStatus
    {
        public string Manufacturer { get; set; }
            = string.Empty;

        public string Model { get; set; }
            = string.Empty;

        public string Platform { get; set; }
            = string.Empty;

        public string OsVersion { get; set; }
            = string.Empty;

        public string DeviceType { get; set; }
            = string.Empty;

        public string Idiom { get; set; }
            = string.Empty;

        public int? BatteryPercent { get; set; }

        public string BatteryState { get; set; }
            = "Unknown";

        public string PowerSource { get; set; }
            = "Unknown";

        public string NetworkAccess { get; set; }
            = "Unknown";

        public string ConnectionProfiles { get; set; }
            = "Unknown";
    }
}
