using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using WpfApp1.Models;

namespace WpfApp1.Data
{
    public class ColumnMeta
    {
        public string FieldName { get; set; }
        public string Category { get; set; }
        public string DisplayName { get; set; }
        public string DataType { get; set; }   // "Bool" or "Float"
    }

    public static class PlcColumnConfig
    {
        private const string ConfigFileName = "plc_visible_columns.txt";

        private static readonly string ConfigPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName);

        public static List<ColumnMeta> AllColumns { get; private set; } = new();
        public static Dictionary<string, ColumnMeta> ColumnMap { get; private set; } = new();
        public static HashSet<string> DefaultVisibleFields { get; private set; } = new();

        // Built-in fallback defaults (used if config file doesn't exist)
        private static readonly HashSet<string> BuiltInDefaults = new()
        {
            "PLT1_BathTemperatureSensor", "PLT2_BathTemperatureSensor",
            "PLT3_BathTemperatureSensor", "PLT4_BathTemperatureSensor",
            "PLT1_BathFlow", "PLT2_BathFlow", "PLT3_BathFlow", "PLT4_BathFlow",
            "PLT1_ChuckOverhang", "PLT2_ChuckOverhang",
            "PLT1_SacInletFlow", "PLT2_SacInletFlow",
            "PLT1_TemperatureControl", "PLT2_TemperatureControl",
            "PLT1_BallValveOpening", "PLT2_BallValveOpening",
            "PLT1_Main_ValueSensor", "PLT1_Bath_ValueSensor",
            "Tilt_ActPosition", "Lift_ActPosition", "Span_ActPosition",
        };

        static PlcColumnConfig()
        {
            // Column metadata always comes from reflection (source of truth)
            AllColumns = BuildColumnMetaList();
            ColumnMap = AllColumns.ToDictionary(c => c.FieldName);

            // Load user-customized default visible fields, or use built-in defaults
            DefaultVisibleFields = LoadVisibleFields();
        }

        public static void SaveVisibleFields()
        {
            File.WriteAllText(ConfigPath, string.Join(Environment.NewLine, DefaultVisibleFields));
        }

        public static IEnumerable<ColumnMeta> GetDefaultVisibleColumns()
        {
            return AllColumns.Where(c =>
                c.FieldName == "Timestamp" || DefaultVisibleFields.Contains(c.FieldName));
        }

        public static IEnumerable<ColumnMeta> GetColumnsForCategories(HashSet<string> categories)
        {
            return AllColumns.Where(c =>
                c.FieldName == "Timestamp" || categories.Contains(c.Category));
        }

        public static string GetDisplayName(string fieldName)
        {
            if (ColumnMap.TryGetValue(fieldName, out var meta))
                return string.IsNullOrEmpty(meta.DisplayName) ? fieldName : meta.DisplayName;
            return fieldName;
        }

        private static HashSet<string> LoadVisibleFields()
        {
            if (File.Exists(ConfigPath))
            {
                try
                {
                    var lines = File.ReadAllLines(ConfigPath);
                    var fields = new HashSet<string>(
                        lines.Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith("#")));
                    if (fields.Count > 0)
                        return fields;
                }
                catch { }
            }

            // Write default config file on first run
            try
            {
                File.WriteAllText(ConfigPath, string.Join(Environment.NewLine,
                    new[] { "# 默认可见PLC字段列表，每行一个字段名" }.Concat(BuiltInDefaults)));
            }
            catch { }

            return new HashSet<string>(BuiltInDefaults);
        }

        private static List<ColumnMeta> BuildColumnMetaList()
        {
            var list = new List<ColumnMeta>();

            // Timestamp is always first
            list.Add(new ColumnMeta
            {
                FieldName = "Timestamp",
                Category = "System",
                DisplayName = "时间戳",
                DataType = "DateTime"
            });

            AddStructFields(list, typeof(AdsStruct.SystemState_WPF), "SS");
            AddStructFields(list, typeof(AdsStruct.Manual_WPF), "MN");
            AddStructFields(list, typeof(AdsStruct.DevicePerameter_WPF), "DP");

            return list;
        }

        private static void AddStructFields(List<ColumnMeta> list, Type type, string prefix)
        {
            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (prop.Name.StartsWith("Item[") || !prop.CanRead || !prop.CanWrite)
                    continue;

                var category = Categorize(prop.Name, prefix);
                var dataType = prop.PropertyType == typeof(bool) ? "Bool" : "Float";
                var displayName = DeriveDisplayName(prop.Name, prefix);

                list.Add(new ColumnMeta
                {
                    FieldName = prop.Name,
                    Category = category,
                    DisplayName = displayName,
                    DataType = dataType
                });
            }
        }

        private static string Categorize(string fieldName, string source)
        {
            if (source == "SS")
            {
                if (fieldName.EndsWith("Sensor")) return "DI";
                if (fieldName.Contains("Overhang") || fieldName.Contains("EpeakLevel") ||
                    fieldName.Contains("Flow") || fieldName.Contains("TemperatureSensor"))
                    return "AI";
                if (fieldName.Contains("Opening") || fieldName.Contains("TemperatureControl") ||
                    fieldName.Contains("BathLevelControl"))
                    return "AO";
                return "DO";
            }
            if (source == "MN")
            {
                if (fieldName.Contains("Motor") || fieldName.Contains("Tilt") ||
                    fieldName.Contains("Lift") || fieldName.Contains("Span"))
                    return "Motor";
                if (fieldName.Contains("Opening") || fieldName.Contains("Control") ||
                    fieldName.Contains("_AO_"))
                    return "ManualAnalog";
                return "ManualValve";
            }
            if (source == "DP") return "DeviceParameter";
            return "Other";
        }

        private static string DeriveDisplayName(string fieldName, string source)
        {
            var name = fieldName;
            if (name.StartsWith("PLT1_")) name = "1# " + name.Substring(5);
            else if (name.StartsWith("PLT2_")) name = "2# " + name.Substring(5);
            else if (name.StartsWith("PLT3_")) name = "3# " + name.Substring(5);
            else if (name.StartsWith("PLT4_")) name = "4# " + name.Substring(5);

            name = name.Replace("_ValueSensor", " 阀位传感器");
            name = name.Replace("_OpenSensor", " 打开传感器");
            name = name.Replace("_CloseSensor", " 关闭传感器");
            name = name.Replace("_ManualSwitch", " 手动开关");
            name = name.Replace("_ManualControl", " 手动控制");
            name = name.Replace("_Value", " 输出");
            name = name.Replace("TemperatureSensor", " 温度");
            name = name.Replace("TemperatureControl", " 温度控制");
            name = name.Replace("BathLevelControl", " 液位控制");
            name = name.Replace("BallValveOpening", " 球阀开度");
            name = name.Replace("ChuckOverhang", " 卡盘悬伸");
            name = name.Replace("EpeakLevel", " Epeak液位");
            name = name.Replace("SacInletFlow", " 入口流量");
            name = name.Replace("BathFlow", " 浴液流量");
            name = name.Replace("_Opening", " 开度");
            name = name.Replace("TiltMotor", "倾斜电机 ");
            name = name.Replace("LiftMotor", "升降电机 ");
            name = name.Replace("SpanMotor", "平移电机 ");
            name = name.Replace("_Enable", " 使能");
            name = name.Replace("_Jogfor", " 正向点动");
            name = name.Replace("_Jogback", " 反向点动");
            name = name.Replace("_AbsBtn", " 绝对按钮");
            name = name.Replace("_RecBtn", " 回零按钮");
            name = name.Replace("_AbsPosition", " 绝对位置");
            name = name.Replace("_RecPosition", " 回零位置");
            name = name.Replace("_JogVelocity", " 点动速度");
            name = name.Replace("_Velocity", " 速度");
            name = name.Replace("_ActPosition", " 实际位置");
            name = name.Replace("_ActVelocity", " 实际速度");
            name = name.Replace("_EnableSign", " 使能信号");

            return name;
        }
    }
}
