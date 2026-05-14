using System;
using System.Collections.Generic;
using System.Windows;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class PlcDetailWindow : Window
    {
        public PlcDetailWindow(PlcDataSnapshot snapshot)
        {
            InitializeComponent();

            TimestampLabel.Text = snapshot.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff");

            var items = new List<PlcFieldItem>();

            ParseJson(items, snapshot.SystemStateJson, "SystemState");
            ParseJson(items, snapshot.ManualJson, "Manual");
            ParseJson(items, snapshot.DevicePerameterJson, "DeviceParameter");

            DetailDataGrid.ItemsSource = items;
        }

        public PlcDetailWindow(PlcDataSnapshotV2 snapshot)
        {
            InitializeComponent();

            TimestampLabel.Text = snapshot.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff");

            var items = new List<PlcFieldItem>();

            foreach (var kv in snapshot.Fields)
            {
                var category = PlcColumnConfig.ColumnMap.TryGetValue(kv.Key, out var meta)
                    ? meta.Category : "Other";
                var displayName = PlcColumnConfig.GetDisplayName(kv.Key);

                items.Add(new PlcFieldItem
                {
                    Group = category,
                    Name = displayName,
                    Value = kv.Value?.ToString() ?? ""
                });
            }

            DetailDataGrid.ItemsSource = items;
        }

        public static Dictionary<string, string> ParseJsonFields(string json)
        {
            var result = new Dictionary<string, string>();
            if (string.IsNullOrEmpty(json) || json == "null") return result;

            var trimmed = json.Trim();
            if (!trimmed.StartsWith("{") || !trimmed.EndsWith("}")) return result;
            trimmed = trimmed.Substring(1, trimmed.Length - 2);
            if (string.IsNullOrEmpty(trimmed)) return result;

            var pairs = trimmed.Split(new[] { "\",\"" }, StringSplitOptions.None);
            foreach (var pair in pairs)
            {
                var colonIdx = pair.IndexOf("\":\"");
                if (colonIdx < 0) continue;
                var key = pair.Substring(0, colonIdx).TrimStart('"');
                var value = pair.Substring(colonIdx + 3).TrimEnd('"');
                result[key] = value;
            }
            return result;
        }

        private static void ParseJson(List<PlcFieldItem> items, string json, string group)
        {
            if (string.IsNullOrEmpty(json) || json == "null") return;

            var trimmed = json.Trim();
            if (!trimmed.StartsWith("{") || !trimmed.EndsWith("}")) return;
            trimmed = trimmed.Substring(1, trimmed.Length - 2);
            if (string.IsNullOrEmpty(trimmed)) return;

            var pairs = trimmed.Split(new[] { "\",\"" }, StringSplitOptions.None);
            foreach (var pair in pairs)
            {
                var colonIdx = pair.IndexOf("\":\"");
                if (colonIdx < 0) continue;
                var key = pair.Substring(0, colonIdx).TrimStart('"');
                var value = pair.Substring(colonIdx + 3).TrimEnd('"');
                items.Add(new PlcFieldItem { Group = group, Name = key, Value = value });
            }
        }
    }

    public class PlcFieldItem
    {
        public string Group { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
