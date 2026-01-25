using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase.Repositories
{
    public static class StatisticsRepository
    {
        public static int GetTotalBricksInWarehouse()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string sql = "SELECT IFNULL(SUM(Quantity), 0) FROM Inventory";
            using var cmd = new SQLiteCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static int GetDifferentBrickTypes()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string sql = "SELECT COUNT(*) FROM Bricks";
            using var cmd = new SQLiteCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static int GetTotalProjects()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string sql = "SELECT COUNT(*) FROM Project";
            using var cmd = new SQLiteCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static int GetFinishedProjects()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string sql = "SELECT COUNT(*) FROM Project WHERE Status = 'Finished'";
            using var cmd = new SQLiteCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ===== PRZYPISANIA =====

        public static int GetTotalAssignedBricks()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string sql = "SELECT IFNULL(SUM(AssignedQty), 0) FROM ProjectBricks";
            using var cmd = new SQLiteCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
