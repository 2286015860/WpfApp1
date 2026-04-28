using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using WpfApp1.Models;

namespace WpfApp1.Data
{
    /// <summary>
    /// 流程配置数据库操作。
    /// </summary>
    public static class ProcessConfigDatabase
    {
        private const string DatabaseFileName = "process_config.db";
        private static string DatabasePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName);

        public static void InitializeDatabase()
        {
            if (!File.Exists(DatabasePath))
            {
                SQLiteConnection.CreateFile(DatabasePath);
            }

            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();

                string createProcessStepsTableSql = @"
                    CREATE TABLE IF NOT EXISTS ProcessSteps (
                        Id TEXT PRIMARY KEY,
                        StepNo INTEGER NOT NULL UNIQUE,
                        ConfiguredEventId TEXT NOT NULL,
                        ConfiguredEventCode TEXT NOT NULL,
                        ConfiguredEventName TEXT NOT NULL
                    )";

                using (var command = new SQLiteCommand(createProcessStepsTableSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<ProcessStep> GetProcessSteps()
        {
            var steps = new List<ProcessStep>();

            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "SELECT Id, StepNo, ConfiguredEventId, ConfiguredEventCode, ConfiguredEventName FROM ProcessSteps ORDER BY StepNo";
                using (var command = new SQLiteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        steps.Add(new ProcessStep
                        {
                            Id = Guid.Parse(reader["Id"].ToString()),
                            StepNo = Convert.ToInt32(reader["StepNo"]),
                            ConfiguredEventId = Guid.Parse(reader["ConfiguredEventId"].ToString()),
                            ConfiguredEventCode = reader["ConfiguredEventCode"].ToString(),
                            ConfiguredEventName = reader["ConfiguredEventName"].ToString()
                        });
                    }
                }
            }

            return steps;
        }

        public static void SaveProcessSteps(IEnumerable<ProcessStep> steps)
        {
            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    using (var clearCommand = new SQLiteCommand("DELETE FROM ProcessSteps", connection, transaction))
                    {
                        clearCommand.ExecuteNonQuery();
                    }

                    string insertSql = @"
                        INSERT INTO ProcessSteps (Id, StepNo, ConfiguredEventId, ConfiguredEventCode, ConfiguredEventName)
                        VALUES (@Id, @StepNo, @ConfiguredEventId, @ConfiguredEventCode, @ConfiguredEventName)";

                    foreach (var step in steps)
                    {
                        using (var insertCommand = new SQLiteCommand(insertSql, connection, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@Id", step.Id.ToString());
                            insertCommand.Parameters.AddWithValue("@StepNo", step.StepNo);
                            insertCommand.Parameters.AddWithValue("@ConfiguredEventId", step.ConfiguredEventId.ToString());
                            insertCommand.Parameters.AddWithValue("@ConfiguredEventCode", step.ConfiguredEventCode);
                            insertCommand.Parameters.AddWithValue("@ConfiguredEventName", step.ConfiguredEventName);
                            insertCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }
    }
}
