using System;
using System.Collections.Generic;

namespace WpfApp1.Models
{
    public class PlcDataSnapshot
    {
        public string Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string SystemStateJson { get; set; }
        public string ManualJson { get; set; }
        public string DevicePerameterJson { get; set; }

        public string SystemStatePreview =>
            SystemStateJson?.Length > 100 ? SystemStateJson.Substring(0, 100) + "..." : SystemStateJson;

        public string ManualPreview =>
            ManualJson?.Length > 100 ? ManualJson.Substring(0, 100) + "..." : ManualJson;

        public string DevicePerameterPreview =>
            DevicePerameterJson?.Length > 100 ? DevicePerameterJson.Substring(0, 100) + "..." : DevicePerameterJson;
    }

    public class PlcDataSnapshotV2
    {
        public long Id { get; set; }
        public DateTime Timestamp { get; set; }
        public Dictionary<string, object> Fields { get; set; } = new();
    }
}
