using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using WpfApp1.Models;

namespace WpfApp1.Data
{
    public class PlcDataDatabase
    {
        private const string DatabaseFileName = "plc_data.db";
        private static string DatabasePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName);

        private static readonly HashSet<string> ExcludedColumns = new() { "Id", "Timestamp" };

        // Cached PropertyInfo per struct type for fast reflection-based insert.
        private static readonly PropertyInfo[] SystemStateProps =
            typeof(AdsStruct.SystemState_WPF).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && !p.Name.StartsWith("Item[")).ToArray();

        private static readonly PropertyInfo[] ManualProps =
            typeof(AdsStruct.Manual_WPF).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && !p.Name.StartsWith("Item[")).ToArray();

        private static readonly PropertyInfo[] DevicePerameterProps =
            typeof(AdsStruct.DevicePerameter_WPF).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && !p.Name.StartsWith("Item[")).ToArray();

        private static Dictionary<string, PropertyInfo> _fieldPropMap;

        private static Dictionary<string, PropertyInfo> GetFieldPropMap()
        {
            if (_fieldPropMap != null) return _fieldPropMap;
            _fieldPropMap = new Dictionary<string, PropertyInfo>();
            foreach (var p in SystemStateProps) _fieldPropMap[p.Name] = p;
            foreach (var p in ManualProps) _fieldPropMap[p.Name] = p;
            foreach (var p in DevicePerameterProps) _fieldPropMap[p.Name] = p;
            return _fieldPropMap;
        }

        #region Connection
        private static SQLiteConnection CreateConnection()
        {
            var conn = new SQLiteConnection($"Data Source={DatabasePath};Version=3;");
            conn.Open();
            using (var cmd = new SQLiteCommand("PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;", conn))
            {
                cmd.ExecuteNonQuery();
            }
            return conn;
        }
        #endregion

        #region Initialization
        public static void InitializeDatabase()
        {
            if (!File.Exists(DatabasePath))
            {
                SQLiteConnection.CreateFile(DatabasePath);
            }

            using (var connection = CreateConnection())
            {
                // Legacy table (kept for backward compatibility)
                string createOldTableSql = @"
                    CREATE TABLE IF NOT EXISTS PlcDataSnapshots (
                        Id TEXT PRIMARY KEY,
                        Timestamp DATETIME NOT NULL,
                        SystemStateJson TEXT NOT NULL,
                        ManualJson TEXT NOT NULL,
                        DevicePerameterJson TEXT NOT NULL
                    )";
                using (var cmd = new SQLiteCommand(createOldTableSql, connection))
                {
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SQLiteCommand(
                    "CREATE INDEX IF NOT EXISTS idx_PlcDataSnapshots_Timestamp ON PlcDataSnapshots(Timestamp DESC)", connection))
                {
                    cmd.ExecuteNonQuery();
                }

                // New V2 table
                CreateTableV2(connection);
                CreateIndexesV2(connection);

                // Auto-migrate if old table has data but new table is empty
                MigrateIfNeeded(connection);
            }
        }

        private static void CreateTableV2(SQLiteConnection connection)
        {
            // Ensure PlcColumnConfig is initialized
            var columns = PlcColumnConfig.AllColumns;
            if (columns.Count == 0) return;

            var sb = new StringBuilder();
            sb.AppendLine("CREATE TABLE IF NOT EXISTS PlcDataV2 (");
            sb.AppendLine("    Id INTEGER PRIMARY KEY AUTOINCREMENT,");
            sb.AppendLine("    Timestamp DATETIME NOT NULL,");

            bool first = true;
            foreach (var col in columns.Where(c => !ExcludedColumns.Contains(c.FieldName)))
            {
                if (!first) sb.AppendLine(",");
                var sqlType = col.DataType == "Bool" ? "INTEGER DEFAULT 0" : "REAL DEFAULT 0.0";
                sb.Append($"    \"{col.FieldName}\" {sqlType}");
                first = false;
            }
            sb.AppendLine();
            sb.AppendLine(")");

            using (var cmd = new SQLiteCommand(sb.ToString(), connection))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static void CreateIndexesV2(SQLiteConnection connection)
        {
            using (var cmd = new SQLiteCommand(
                "CREATE INDEX IF NOT EXISTS idx_PlcDataV2_PageCursor ON PlcDataV2(Timestamp DESC, Id DESC)", connection))
            {
                cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region Write (V2)
        private static string _insertSqlV2;
        private static string InsertSqlV2
        {
            get
            {
                if (_insertSqlV2 != null) return _insertSqlV2;
                var cols = PlcColumnConfig.AllColumns
                    .Where(c => !ExcludedColumns.Contains(c.FieldName) && c.FieldName != "Id")
                    .Select(c => c.FieldName)
                    .ToList();

                var sb = new StringBuilder();
                sb.Append("INSERT INTO PlcDataV2 (Timestamp");
                foreach (var col in cols) { sb.Append(", \""); sb.Append(col); sb.Append("\""); }
                sb.Append(") VALUES (@Timestamp");
                foreach (var col in cols) { sb.Append(", @"); sb.Append(col); }
                sb.Append(")");
                _insertSqlV2 = sb.ToString();
                return _insertSqlV2;
            }
        }

        public static void AddSnapshot(AdsStruct.SystemState_WPF systemState,
            AdsStruct.Manual_WPF manual, AdsStruct.DevicePerameter_WPF devicePerameter)
        {
            var fieldMap = GetFieldPropMap();

            using (var connection = CreateConnection())
            using (var cmd = new SQLiteCommand(InsertSqlV2, connection))
            {
                cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                foreach (var col in PlcColumnConfig.AllColumns.Where(c => !ExcludedColumns.Contains(c.FieldName)))
                {
                    if (fieldMap.TryGetValue(col.FieldName, out var prop))
                    {
                        object obj = null;
                        if (prop.DeclaringType == typeof(AdsStruct.SystemState_WPF))
                            obj = systemState;
                        else if (prop.DeclaringType == typeof(AdsStruct.Manual_WPF))
                            obj = manual;
                        else if (prop.DeclaringType == typeof(AdsStruct.DevicePerameter_WPF))
                            obj = devicePerameter;

                        var value = obj != null ? prop.GetValue(obj) : null;
                        if (col.DataType == "Bool")
                            cmd.Parameters.AddWithValue("@" + col.FieldName, value is true ? 1 : 0);
                        else
                            cmd.Parameters.AddWithValue("@" + col.FieldName, value ?? 0.0);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@" + col.FieldName,
                            col.DataType == "Bool" ? 0 : 0.0);
                    }
                }
                cmd.ExecuteNonQuery();
            }
        }

        // Legacy overload — kept for backward compatibility.
        [Obsolete("Use AddSnapshot(SystemState_WPF, Manual_WPF, DevicePerameter_WPF) instead.")]
        public static void AddSnapshot(string systemStateJson, string manualJson, string devicePerameterJson)
        {
            AdsStruct.SystemState_WPF ss = null;
            AdsStruct.Manual_WPF mn = null;
            AdsStruct.DevicePerameter_WPF dp = null;

            try
            {
                ss = DeserializeFromJson<AdsStruct.SystemState_WPF>(systemStateJson);
                mn = DeserializeFromJson<AdsStruct.Manual_WPF>(manualJson);
                dp = DeserializeFromJson<AdsStruct.DevicePerameter_WPF>(devicePerameterJson);
            }
            catch { /* If deserialization fails, write nulls */ }

            AddSnapshot(ss ?? new AdsStruct.SystemState_WPF(),
                mn ?? new AdsStruct.Manual_WPF(),
                dp ?? new AdsStruct.DevicePerameter_WPF());
        }
        #endregion

        #region Read — Keyset Pagination (V2)
        public static long GetSnapshotCountV2()
        {
            using (var connection = CreateConnection())
            using (var cmd = new SQLiteCommand("SELECT MAX(Id) FROM PlcDataV2", connection))
            {
                var result = cmd.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToInt64(result);
            }
        }

        /// <summary>
        /// cursorTs: null for first page.  cursorId: 0 if no cursor.
        /// forward: true = next page, false = previous page.
        /// Returns rows + whether there are more pages in the given direction.
        /// </summary>
        public static PageResultV2 GetSnapshotsPageV2(int pageSize, DateTime? cursorTs, long cursorId, bool forward)
        {
            var rows = new List<PlcDataSnapshotV2>();
            var cols = PlcColumnConfig.AllColumns.Where(c => !ExcludedColumns.Contains(c.FieldName)).ToList();
            bool hasMore = false;

            using (var connection = CreateConnection())
            {
                string sql;
                if (cursorTs == null)
                {
                    // First page
                    sql = BuildSelectSql(cols, null, false, pageSize);
                }
                else if (forward)
                {
                    // Next page: rows older than cursor
                    sql = BuildSelectSql(cols, "Timestamp < @cursorTs OR (Timestamp = @cursorTs AND Id < @cursorId)", false, pageSize);
                }
                else
                {
                    // Previous page: rows newer than cursor, ascending, then reverse
                    sql = BuildSelectSql(cols, "Timestamp > @cursorTs OR (Timestamp = @cursorTs AND Id > @cursorId)", true, pageSize);
                }

                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    if (cursorTs != null)
                    {
                        cmd.Parameters.AddWithValue("@cursorTs", cursorTs.Value);
                        cmd.Parameters.AddWithValue("@cursorId", cursorId);
                    }
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var row = new PlcDataSnapshotV2
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                Timestamp = Convert.ToDateTime(reader["Timestamp"])
                            };
                            foreach (var col in cols)
                            {
                                var val = reader[col.FieldName];
                                if (val != DBNull.Value)
                                    row.Fields[col.FieldName] = val;
                            }
                            rows.Add(row);
                        }
                    }
                }

                // Reverse ascending results for previous page
                if (!forward && cursorTs != null)
                    rows.Reverse();

                // Check if there are more pages (fetch one extra row)
                if (rows.Count > pageSize)
                {
                    hasMore = true;
                    rows.RemoveAt(rows.Count - 1);
                }
                else if (rows.Count == pageSize)
                {
                    // Check by querying one more
                    var lastRow = rows[rows.Count - 1];
                    string checkSql;
                    if (forward || cursorTs == null)
                        checkSql = "SELECT COUNT(*) FROM (SELECT 1 FROM PlcDataV2 WHERE Timestamp < @lastTs OR (Timestamp = @lastTs AND Id < @lastId) LIMIT 1)";
                    else
                        checkSql = "SELECT COUNT(*) FROM (SELECT 1 FROM PlcDataV2 WHERE Timestamp > @lastTs OR (Timestamp = @lastTs AND Id > @lastId) LIMIT 1)";

                    using (var checkCmd = new SQLiteCommand(checkSql, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@lastTs", lastRow.Timestamp);
                        checkCmd.Parameters.AddWithValue("@lastId", lastRow.Id);
                        hasMore = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    }
                }
            }

            return new PageResultV2
            {
                Rows = rows,
                HasMore = hasMore,
                TotalApprox = GetSnapshotCountV2()
            };
        }

        // Last page: reverse order, limit, then reverse back
        public static PageResultV2 GetLastPageV2(int pageSize)
        {
            var rows = new List<PlcDataSnapshotV2>();
            var cols = PlcColumnConfig.AllColumns.Where(c => !ExcludedColumns.Contains(c.FieldName)).ToList();

            using (var connection = CreateConnection())
            {
                string sql = BuildSelectSql(cols, null, true, pageSize);

                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var row = new PlcDataSnapshotV2
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                Timestamp = Convert.ToDateTime(reader["Timestamp"])
                            };
                            foreach (var col in cols)
                            {
                                var val = reader[col.FieldName];
                                if (val != DBNull.Value)
                                    row.Fields[col.FieldName] = val;
                            }
                            rows.Add(row);
                        }
                    }
                }

                rows.Reverse();
            }

            return new PageResultV2
            {
                Rows = rows,
                HasMore = false,  // last page — no "more" forward
                TotalApprox = GetSnapshotCountV2()
            };
        }

        private static string BuildSelectSql(List<ColumnMeta> cols, string whereClause, bool ascending, int pageSize)
        {
            // Fetch one extra to detect hasMore
            int limit = pageSize + 1;
            var sb = new StringBuilder();
            sb.Append("SELECT Id, Timestamp");
            foreach (var col in cols)
            {
                sb.Append(", \"");
                sb.Append(col.FieldName);
                sb.Append("\"");
            }
            sb.Append(" FROM PlcDataV2");
            if (!string.IsNullOrEmpty(whereClause))
            {
                sb.Append(" WHERE ");
                sb.Append(whereClause);
            }
            sb.Append(" ORDER BY Timestamp ");
            sb.Append(ascending ? "ASC" : "DESC");
            sb.Append(", Id ");
            sb.Append(ascending ? "ASC" : "DESC");
            sb.Append(" LIMIT ");
            sb.Append(limit);
            return sb.ToString();
        }
        #endregion

        #region Migration
        private static void MigrateIfNeeded(SQLiteConnection connection)
        {
            // Check if old table has rows
            long oldCount = 0;
            using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM PlcDataSnapshots", connection))
            {
                oldCount = Convert.ToInt64(cmd.ExecuteScalar());
            }
            if (oldCount == 0) return;

            // Check if new table already has rows
            long newCount = 0;
            using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM PlcDataV2", connection))
            {
                newCount = Convert.ToInt64(cmd.ExecuteScalar());
            }
            if (newCount > 0) return;

            MigrateOldData(connection, oldCount);
        }

        private static void MigrateOldData(SQLiteConnection connection, long totalCount)
        {
            const int batchSize = 500;
            int offset = 0;

            while (true)
            {
                var oldRows = GetOldSnapshotsBatch(connection, offset, batchSize);
                if (oldRows.Count == 0) break;

                using (var transaction = connection.BeginTransaction())
                {
                    foreach (var old in oldRows)
                    {
                        InsertV2FromJson(connection, old.SystemStateJson, old.ManualJson,
                            old.DevicePerameterJson, old.Timestamp);
                    }
                    transaction.Commit();
                }

                offset += batchSize;
                if (oldRows.Count < batchSize) break;
            }
        }

        private static List<PlcDataSnapshot> GetOldSnapshotsBatch(SQLiteConnection connection, int offset, int batchSize)
        {
            var list = new List<PlcDataSnapshot>();
            string sql = "SELECT * FROM PlcDataSnapshots ORDER BY Timestamp DESC LIMIT @batchSize OFFSET @offset";
            using (var cmd = new SQLiteCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@batchSize", batchSize);
                cmd.Parameters.AddWithValue("@offset", offset);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PlcDataSnapshot
                        {
                            Id = reader["Id"].ToString(),
                            Timestamp = Convert.ToDateTime(reader["Timestamp"]),
                            SystemStateJson = reader["SystemStateJson"].ToString(),
                            ManualJson = reader["ManualJson"].ToString(),
                            DevicePerameterJson = reader["DevicePerameterJson"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        private static void InsertV2FromJson(SQLiteConnection connection, string systemStateJson,
            string manualJson, string devicePerameterJson, DateTime timestamp)
        {
            var fieldValues = new Dictionary<string, object>();

            // Parse each JSON blob into field-value pairs
            ParseJsonIntoFields(fieldValues, systemStateJson);
            ParseJsonIntoFields(fieldValues, manualJson);
            ParseJsonIntoFields(fieldValues, devicePerameterJson);

            var cols = PlcColumnConfig.AllColumns.Where(c => !ExcludedColumns.Contains(c.FieldName)).ToList();
            var sb = new StringBuilder();
            sb.Append("INSERT INTO PlcDataV2 (Timestamp");
            foreach (var col in cols) { sb.Append(", \""); sb.Append(col.FieldName); sb.Append("\""); }
            sb.Append(") VALUES (@Timestamp");
            foreach (var col in cols) { sb.Append(", @"); sb.Append(col.FieldName); }
            sb.Append(")");

            using (var cmd = new SQLiteCommand(sb.ToString(), connection))
            {
                cmd.Parameters.AddWithValue("@Timestamp", timestamp);
                foreach (var col in cols)
                {
                    object value;
                    if (fieldValues.TryGetValue(col.FieldName, out var v))
                        value = v;
                    else
                        value = col.DataType == "Bool" ? 0 : 0.0;

                    if (col.DataType == "Bool")
                        cmd.Parameters.AddWithValue("@" + col.FieldName,
                            value is true || (value is string s && s.Equals("true", StringComparison.OrdinalIgnoreCase)) ? 1 : 0);
                    else
                        cmd.Parameters.AddWithValue("@" + col.FieldName,
                            value is IConvertible conv ? conv.ToDouble(System.Globalization.CultureInfo.InvariantCulture) : 0.0);
                }
                cmd.ExecuteNonQuery();
            }
        }

        private static void ParseJsonIntoFields(Dictionary<string, object> fieldValues, string json)
        {
            if (string.IsNullOrEmpty(json) || json == "null") return;

            try
            {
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
                    fieldValues[key] = value;
                }
            }
            catch { /* skip malformed JSON */ }
        }
        #endregion

        #region Data Lifecycle
        public static int PurgeOldData(int retentionDays = 30)
        {
            var cutoff = DateTime.Now.AddDays(-retentionDays);
            int totalDeleted = 0;

            using (var connection = CreateConnection())
            {
                while (true)
                {
                    using (var cmd = new SQLiteCommand(
                        "DELETE FROM PlcDataV2 WHERE Id IN (SELECT Id FROM PlcDataV2 WHERE Timestamp < @cutoff LIMIT 10000)",
                        connection))
                    {
                        cmd.Parameters.AddWithValue("@cutoff", cutoff);
                        int deleted = cmd.ExecuteNonQuery();
                        if (deleted == 0) break;
                        totalDeleted += deleted;
                    }
                }

                // Reclaim disk space
                using (var cmd = new SQLiteCommand("PRAGMA wal_checkpoint(TRUNCATE)", connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            return totalDeleted;
        }
        #endregion

        #region Legacy Read Methods (Old Table — kept for backward compatibility)
        public static System.Collections.Generic.List<PlcDataSnapshot> GetAllSnapshots(int limit = 100)
        {
            var snapshots = new System.Collections.Generic.List<PlcDataSnapshot>();

            using (var connection = CreateConnection())
            {
                string sql = "SELECT * FROM PlcDataSnapshots ORDER BY Timestamp DESC LIMIT @Limit";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Limit", limit);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            snapshots.Add(MapOldRow(reader));
                        }
                    }
                }
            }

            return snapshots;
        }

        public static int GetSnapshotCount()
        {
            using (var connection = CreateConnection())
            using (var command = new SQLiteCommand("SELECT COUNT(*) FROM PlcDataSnapshots", connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static System.Collections.Generic.List<PlcDataSnapshot> GetSnapshotsPage(int pageIndex, int pageSize)
        {
            var snapshots = new System.Collections.Generic.List<PlcDataSnapshot>();
            int offset = pageIndex * pageSize;

            using (var connection = CreateConnection())
            {
                string sql = "SELECT * FROM PlcDataSnapshots ORDER BY Timestamp DESC LIMIT @PageSize OFFSET @Offset";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@PageSize", pageSize);
                    command.Parameters.AddWithValue("@Offset", offset);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            snapshots.Add(MapOldRow(reader));
                    }
                }
            }
            return snapshots;
        }

        public static System.Collections.Generic.List<PlcDataSnapshot> GetSnapshotsBatch(int offset, int batchSize)
        {
            var snapshots = new System.Collections.Generic.List<PlcDataSnapshot>();

            using (var connection = CreateConnection())
            {
                string sql = "SELECT * FROM PlcDataSnapshots ORDER BY Timestamp DESC LIMIT @BatchSize OFFSET @Offset";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@BatchSize", batchSize);
                    command.Parameters.AddWithValue("@Offset", offset);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            snapshots.Add(MapOldRow(reader));
                    }
                }
            }
            return snapshots;
        }

        private static PlcDataSnapshot MapOldRow(SQLiteDataReader reader)
        {
            return new PlcDataSnapshot
            {
                Id = reader["Id"].ToString(),
                Timestamp = Convert.ToDateTime(reader["Timestamp"]),
                SystemStateJson = reader["SystemStateJson"].ToString(),
                ManualJson = reader["ManualJson"].ToString(),
                DevicePerameterJson = reader["DevicePerameterJson"].ToString()
            };
        }
        #endregion

        #region JSON Serialization (Legacy)
        /// <summary>
        /// 将对象的公共属性序列化为简单JSON字符串
        /// </summary>
        public static string SerializeToJson(object obj)
        {
            if (obj == null) return "null";

            var sb = new StringBuilder();
            sb.Append("{");
            var props = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            bool first = true;
            foreach (var prop in props)
            {
                if (!first) sb.Append(",");
                var value = prop.GetValue(obj);
                var strValue = value?.ToString()?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? "null";
                sb.Append($"\"{prop.Name}\":\"{strValue}\"");
                first = false;
            }
            sb.Append("}");
            return sb.ToString();
        }

        public static T DeserializeFromJson<T>(string json) where T : new()
        {
            var result = new T();
            if (string.IsNullOrEmpty(json) || json == "null") return result;

            try
            {
                var trimmed = json.Trim();
                if (!trimmed.StartsWith("{") || !trimmed.EndsWith("}")) return result;
                trimmed = trimmed.Substring(1, trimmed.Length - 2);
                if (string.IsNullOrEmpty(trimmed)) return result;

                var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanWrite).ToDictionary(p => p.Name);

                var pairs = trimmed.Split(new[] { "\",\"" }, StringSplitOptions.None);
                foreach (var pair in pairs)
                {
                    var colonIdx = pair.IndexOf("\":\"");
                    if (colonIdx < 0) continue;
                    var key = pair.Substring(0, colonIdx).TrimStart('"');
                    var value = pair.Substring(colonIdx + 3).TrimEnd('"');

                    if (props.TryGetValue(key, out var pi))
                    {
                        if (pi.PropertyType == typeof(bool))
                            pi.SetValue(result, value?.Equals("true", StringComparison.OrdinalIgnoreCase) == true);
                        else if (pi.PropertyType == typeof(float) && float.TryParse(
                            value, System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture, out float fv))
                            pi.SetValue(result, fv);
                    }
                }
            }
            catch { }
            return result;
        }
        #endregion
    }

    public class PageResultV2
    {
        public List<PlcDataSnapshotV2> Rows { get; set; } = new();
        public bool HasMore { get; set; }
        public long TotalApprox { get; set; }
    }
}
