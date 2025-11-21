using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase
{
    public static class Database
    {
        private static readonly string dbFile = "mocbase.db";
        private static readonly string connectionString = $"Data Source={dbFile};Version=3;";

        public static void Initialize()
        {
            if (!File.Exists(dbFile))
            {
                throw new FileNotFoundException(
                    $"Nie znaleziono pliku bazy danych: {dbFile}\n"
                );
            }

            LoadSettings();
        }

        private static void LoadSettings()
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = "SELECT DarkLight FROM Settings LIMIT 1";

            using var cmd = new SQLiteCommand(sql, conn);
            object result = cmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
            {
                bool darkMode = (result.ToString() == "1" || result.ToString().ToLower() == "true");
                ThemeManager.SetDarkMode(darkMode);
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}
