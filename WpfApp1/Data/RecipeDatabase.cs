using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using WpfApp1.Models;

namespace WpfApp1.Data
{
    /// <summary>
    /// 数据库上下文类
    /// </summary>
    public class RecipeDatabase
    {
        private const string DatabaseFileName = "recipes.db";
        private static string DatabasePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName);

        /// <summary>
        /// 初始化数据库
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
                    CREATE TABLE IF NOT EXISTS Recipes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RecipeNumber TEXT NOT NULL DEFAULT '',
                        RecipeName TEXT NOT NULL DEFAULT '',
                        TrackNumber INTEGER NOT NULL,
                        TankName INTEGER NOT NULL,
                        Valve1 INTEGER NOT NULL DEFAULT 0,
                        Valve2 INTEGER NOT NULL DEFAULT 0,
                        Valve3 INTEGER NOT NULL DEFAULT 0,
                        Valve4 INTEGER NOT NULL DEFAULT 0,
                        Valve5 INTEGER NOT NULL DEFAULT 0,
                        Valve6 INTEGER NOT NULL DEFAULT 0,
                        DualValve1 INTEGER NOT NULL DEFAULT 0,
                        DualValve2 INTEGER NOT NULL DEFAULT 0,
                        TankLevel REAL NOT NULL DEFAULT 0.0,
                        TankTemperature REAL NOT NULL DEFAULT 0.0
                    )";
                
                using (var command = new SQLiteCommand(createTableSql, connection))
                {
                    command.ExecuteNonQuery();
                }

                // 检查并添加新列（用于数据库升级）
                CheckAndAddColumn(connection, "RecipeNumber", "TEXT NOT NULL DEFAULT ''");
                CheckAndAddColumn(connection, "RecipeName", "TEXT NOT NULL DEFAULT ''");
                CheckAndAddColumn(connection, "DualValve1", "INTEGER NOT NULL DEFAULT 0");
                CheckAndAddColumn(connection, "DualValve2", "INTEGER NOT NULL DEFAULT 0");
            }
        }

        /// <summary>
        /// 检查并添加列（用于数据库升级）
        /// </summary>
        private static void CheckAndAddColumn(SQLiteConnection connection, string columnName, string columnDefinition)
        {
            try
            {
                string checkColumnSql = $"PRAGMA table_info(Recipes)";
                using (var command = new SQLiteCommand(checkColumnSql, connection))
                using (var reader = command.ExecuteReader())
                {
                    bool columnExists = false;
                    while (reader.Read())
                    {
                        if (reader["name"].ToString() == columnName)
                        {
                            columnExists = true;
                            break;
                        }
                    }

                    if (!columnExists)
                    {
                        string addColumnSql = $"ALTER TABLE Recipes ADD COLUMN {columnName} {columnDefinition}";
                        using (var addCommand = new SQLiteCommand(addColumnSql, connection))
                        {
                            addCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch
            {
                // 忽略错误，可能是列已存在
            }
        }

        /// <summary>
        /// 获取所有配方
        /// </summary>
        public static List<Recipe> GetAllRecipes()
        {
            List<Recipe> recipes = new List<Recipe>();

            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "SELECT * FROM Recipes ORDER BY Id";
                
                using (var command = new SQLiteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        recipes.Add(new Recipe
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            RecipeNumber = reader["RecipeNumber"] != DBNull.Value ? reader["RecipeNumber"].ToString() : string.Empty,
                            RecipeName = reader["RecipeName"] != DBNull.Value ? reader["RecipeName"].ToString() : string.Empty,
                            TrackNumber = Convert.ToInt32(reader["TrackNumber"]),
                            TankName = Convert.ToInt32(reader["TankName"]),
                            Valve1 = Convert.ToBoolean(reader["Valve1"]),
                            Valve2 = Convert.ToBoolean(reader["Valve2"]),
                            Valve3 = Convert.ToBoolean(reader["Valve3"]),
                            Valve4 = Convert.ToBoolean(reader["Valve4"]),
                            Valve5 = Convert.ToBoolean(reader["Valve5"]),
                            Valve6 = Convert.ToBoolean(reader["Valve6"]),
                            DualValve1 = reader["DualValve1"] != DBNull.Value ? Convert.ToInt32(reader["DualValve1"]) : 0,
                            DualValve2 = reader["DualValve2"] != DBNull.Value ? Convert.ToInt32(reader["DualValve2"]) : 0,
                            TankLevel = Convert.ToSingle(reader["TankLevel"]),
                            TankTemperature = Convert.ToSingle(reader["TankTemperature"])
                        });
                    }
                }
            }

            return recipes;
        }

        /// <summary>
        /// 添加配方
        /// </summary>
        public static int AddRecipe(Recipe recipe)
        {
            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = @"
                    INSERT INTO Recipes (RecipeNumber, RecipeName, TrackNumber, TankName, Valve1, Valve2, Valve3, Valve4, Valve5, Valve6, DualValve1, DualValve2, TankLevel, TankTemperature)
                    VALUES (@RecipeNumber, @RecipeName, @TrackNumber, @TankName, @Valve1, @Valve2, @Valve3, @Valve4, @Valve5, @Valve6, @DualValve1, @DualValve2, @TankLevel, @TankTemperature);
                    SELECT last_insert_rowid();";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RecipeNumber", recipe.RecipeNumber ?? string.Empty);
                    command.Parameters.AddWithValue("@RecipeName", recipe.RecipeName ?? string.Empty);
                    command.Parameters.AddWithValue("@TrackNumber", recipe.TrackNumber);
                    command.Parameters.AddWithValue("@TankName", recipe.TankName);
                    command.Parameters.AddWithValue("@Valve1", recipe.Valve1 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve2", recipe.Valve2 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve3", recipe.Valve3 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve4", recipe.Valve4 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve5", recipe.Valve5 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve6", recipe.Valve6 ? 1 : 0);
                    command.Parameters.AddWithValue("@DualValve1", recipe.DualValve1);
                    command.Parameters.AddWithValue("@DualValve2", recipe.DualValve2);
                    command.Parameters.AddWithValue("@TankLevel", recipe.TankLevel);
                    command.Parameters.AddWithValue("@TankTemperature", recipe.TankTemperature);
                    
                    object result = command.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
        }

        /// <summary>
        /// 更新配方
        /// </summary>
        public static bool UpdateRecipe(Recipe recipe)
        {
            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = @"
                    UPDATE Recipes 
                    SET RecipeNumber = @RecipeNumber, 
                        RecipeName = @RecipeName, 
                        TrackNumber = @TrackNumber, 
                        TankName = @TankName, 
                        Valve1 = @Valve1, 
                        Valve2 = @Valve2, 
                        Valve3 = @Valve3, 
                        Valve4 = @Valve4, 
                        Valve5 = @Valve5, 
                        Valve6 = @Valve6, 
                        DualValve1 = @DualValve1,
                        DualValve2 = @DualValve2,
                        TankLevel = @TankLevel, 
                        TankTemperature = @TankTemperature
                    WHERE Id = @Id";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", recipe.Id);
                    command.Parameters.AddWithValue("@RecipeNumber", recipe.RecipeNumber ?? string.Empty);
                    command.Parameters.AddWithValue("@RecipeName", recipe.RecipeName ?? string.Empty);
                    command.Parameters.AddWithValue("@TrackNumber", recipe.TrackNumber);
                    command.Parameters.AddWithValue("@TankName", recipe.TankName);
                    command.Parameters.AddWithValue("@Valve1", recipe.Valve1 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve2", recipe.Valve2 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve3", recipe.Valve3 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve4", recipe.Valve4 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve5", recipe.Valve5 ? 1 : 0);
                    command.Parameters.AddWithValue("@Valve6", recipe.Valve6 ? 1 : 0);
                    command.Parameters.AddWithValue("@DualValve1", recipe.DualValve1);
                    command.Parameters.AddWithValue("@DualValve2", recipe.DualValve2);
                    command.Parameters.AddWithValue("@TankLevel", recipe.TankLevel);
                    command.Parameters.AddWithValue("@TankTemperature", recipe.TankTemperature);
                    
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        /// <summary>
        /// 删除配方
        /// </summary>
        public static bool DeleteRecipe(int id)
        {
            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "DELETE FROM Recipes WHERE Id = @Id";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        /// <summary>
        /// 根据ID获取配方
        /// </summary>
        public static Recipe GetRecipeById(int id)
        {
            using (var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;"))
            {
                connection.Open();
                string sql = "SELECT * FROM Recipes WHERE Id = @Id";
                
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Recipe
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                RecipeNumber = reader["RecipeNumber"] != DBNull.Value ? reader["RecipeNumber"].ToString() : string.Empty,
                                RecipeName = reader["RecipeName"] != DBNull.Value ? reader["RecipeName"].ToString() : string.Empty,
                                TrackNumber = Convert.ToInt32(reader["TrackNumber"]),
                                TankName = Convert.ToInt32(reader["TankName"]),
                                Valve1 = Convert.ToBoolean(reader["Valve1"]),
                                Valve2 = Convert.ToBoolean(reader["Valve2"]),
                                Valve3 = Convert.ToBoolean(reader["Valve3"]),
                                Valve4 = Convert.ToBoolean(reader["Valve4"]),
                                Valve5 = Convert.ToBoolean(reader["Valve5"]),
                                Valve6 = Convert.ToBoolean(reader["Valve6"]),
                                DualValve1 = reader["DualValve1"] != DBNull.Value ? Convert.ToInt32(reader["DualValve1"]) : 0,
                                DualValve2 = reader["DualValve2"] != DBNull.Value ? Convert.ToInt32(reader["DualValve2"]) : 0,
                                TankLevel = Convert.ToSingle(reader["TankLevel"]),
                                TankTemperature = Convert.ToSingle(reader["TankTemperature"])
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}
