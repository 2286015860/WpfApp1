using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using WpfApp1.Models;

namespace WpfApp1.Data
{
    /// <summary>
    /// 事件数据库操作类
    /// </summary>
    public class EventDatabase
    {
        private const string DatabaseFileName = "events.db";
        private static string DatabasePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName);

        /// <summary>
        /// 初始化事件数据库
        /// </summary>
        public static void InitializeDatabase()
        {
            if (!File.Exists(DatabasePath))
            {
                SQLiteConnection.CreateFile(DatabasePath);
            }

            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string createTableSql = @"
                    CREATE TABLE IF NOT EXISTS Events (
                        Id TEXT PRIMARY KEY,
                        EventNumber TEXT NOT NULL,
                        EventName TEXT NOT NULL,
                        UserName TEXT NOT NULL,
                        OccurTime DATETIME NOT NULL
                    )";
                
                using (var command = new SQLiteCommand(createTableSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 添加事件
        /// </summary>
        public static void AddEvent(EventInfo eventInfo)
        {
            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = @"
                    INSERT INTO Events (Id, EventNumber, EventName, UserName, OccurTime)
                    VALUES (@Id, @EventNumber, @EventName, @UserName, @OccurTime)";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", eventInfo.Id.ToString());
                    command.Parameters.AddWithValue("@EventNumber", eventInfo.EventNumber);
                    command.Parameters.AddWithValue("@EventName", eventInfo.EventName);
                    command.Parameters.AddWithValue("@UserName", eventInfo.UserName);
                    command.Parameters.AddWithValue("@OccurTime", eventInfo.OccurTime);
                    
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 获取所有事件
        /// </summary>
        public static List<EventInfo> GetAllEvents()
        {
            List<EventInfo> events = new List<EventInfo>();

            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "SELECT * FROM Events ORDER BY OccurTime DESC";
                
                using (var command = new SQLiteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        events.Add(new EventInfo
                        {
                            Id = Guid.Parse(reader["Id"].ToString()),
                            EventNumber = reader["EventNumber"].ToString(),
                            EventName = reader["EventName"].ToString(),
                            UserName = reader["UserName"].ToString(),
                            OccurTime = Convert.ToDateTime(reader["OccurTime"])
                        });
                    }
                }
            }

            return events;
        }

        /// <summary>
        /// 删除事件
        /// </summary>
        public static bool DeleteEvent(Guid id)
        {
            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "DELETE FROM Events WHERE Id = @Id";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id.ToString());
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        /// <summary>
        /// 清除所有事件
        /// </summary>
        public static void ClearAllEvents()
        {
            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "DELETE FROM Events";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 获取事件数量
        /// </summary>
        public static int GetEventCount()
        {
            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "SELECT COUNT(*) FROM Events";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    object result = command.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
        }

        /// <summary>
        /// 按时间范围获取事件
        /// </summary>
        public static List<EventInfo> GetEventsByTimeRange(DateTime startTime, DateTime endTime)
        {
            List<EventInfo> events = new List<EventInfo>();

            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "SELECT * FROM Events WHERE OccurTime >= @StartTime AND OccurTime <= @EndTime ORDER BY OccurTime DESC";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@StartTime", startTime);
                    command.Parameters.AddWithValue("@EndTime", endTime);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            events.Add(new EventInfo
                            {
                                Id = Guid.Parse(reader["Id"].ToString()),
                                EventNumber = reader["EventNumber"].ToString(),
                                EventName = reader["EventName"].ToString(),
                                UserName = reader["UserName"].ToString(),
                                OccurTime = Convert.ToDateTime(reader["OccurTime"])
                            });
                        }
                    }
                }
            }

            return events;
        }

        /// <summary>
        /// 按用户获取事件
        /// </summary>
        public static List<EventInfo> GetEventsByUser(string userName)
        {
            List<EventInfo> events = new List<EventInfo>();

            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "SELECT * FROM Events WHERE UserName = @UserName ORDER BY OccurTime DESC";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserName", userName);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            events.Add(new EventInfo
                            {
                                Id = Guid.Parse(reader["Id"].ToString()),
                                EventNumber = reader["EventNumber"].ToString(),
                                EventName = reader["EventName"].ToString(),
                                UserName = reader["UserName"].ToString(),
                                OccurTime = Convert.ToDateTime(reader["OccurTime"])
                            });
                        }
                    }
                }
            }

            return events;
        }
    }
}
