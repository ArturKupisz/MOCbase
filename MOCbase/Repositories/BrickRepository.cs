using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOCbase.Models;

namespace MOCbase.Repositories
{
    public static class BrickRepository
    {
        public static bool SerialExists(string serial)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM Bricks WHERE SerialNumber = @sn", conn);

            cmd.Parameters.AddWithValue("@sn", serial);

            long count = (long)cmd.ExecuteScalar();
            return count > 0;
        }

        public static List<Brick> GetAllBricks()
        {
            var list = new List<Brick>();

            using var conn = Database.GetConnection();
            conn.Open();

            string sql = @"
                SELECT 
                    b.Brick_id,
                    b.SerialNumber,
                    b.Color,
                    b.Weight,
                    b.Picture,
                    IFNULL(i.Quantity, 0) as Quantity,
                    c.CategoryName
                FROM Bricks b
                LEFT JOIN Inventory i ON i.Brick_id = b.Brick_id
                LEFT JOIN BrickCategory bc ON bc.Brick_id = b.Brick_id
                LEFT JOIN Category c ON c.Category_id = bc.Category_id
                ORDER BY b.SerialNumber;
            ";

            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var brick = new Brick
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Brick_id")),
                    SerialNumber = reader["SerialNumber"]?.ToString() ?? "",
                    Color = reader["Color"]?.ToString() ?? "",
                    Weight = reader["Weight"] != DBNull.Value ? Convert.ToDouble(reader["Weight"]) : 0.0,
                    PicturePath = reader["Picture"]?.ToString(),
                    Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToInt32(reader["Quantity"]) : 0,
                    Category = reader["CategoryName"]?.ToString() ?? ""
                };

                list.Add(brick);
            }

            return list;
        }
        public static Brick GetBrickById(int id)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string sql = @"
                SELECT 
                    b.Brick_id,
                    b.SerialNumber,
                    b.Color,
                    b.Weight,
                    b.Picture,
                    IFNULL(i.Quantity, 0) as Quantity,
                    c.CategoryName
                FROM Bricks b
                LEFT JOIN Inventory i ON i.Brick_id = b.Brick_id
                LEFT JOIN BrickCategory bc ON bc.Brick_id = b.Brick_id
                LEFT JOIN Category c ON c.Category_id = bc.Category_id
                WHERE b.Brick_id = @id
                LIMIT 1;
            ";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var brick = new Brick
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Brick_id")),
                    SerialNumber = reader["SerialNumber"]?.ToString() ?? "",
                    Color = reader["Color"]?.ToString() ?? "",
                    Weight = reader["Weight"] != DBNull.Value ? Convert.ToDouble(reader["Weight"]) : 0.0,
                    PicturePath = reader["Picture"]?.ToString(),
                    Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToInt32(reader["Quantity"]) : 0,
                    Category = reader["CategoryName"]?.ToString() ?? ""
                };

                return brick;
            }

            // jeśli nie znaleziono to dajemy pusty
            return new Brick
            {
                Id = id,
                SerialNumber = "",
                Color = "",
                Weight = 1.0,
                PicturePath = null,
                Quantity = 0,
                Category = ""
            };
        }

        public static List<Brick> GetBricksFiltered(string? serial, int? categoryId, string? color)
        {
            List<Brick> bricks = new();

            using var conn = Database.GetConnection();
            conn.Open();

            string sql =
                @"SELECT b.Brick_id, b.SerialNumber, b.Color, b.Weight, b.Picture,
                 IFNULL(i.Quantity, 0) AS Quantity,
                 c.CategoryName
                FROM Bricks b
                LEFT JOIN Inventory i ON b.Brick_id = i.Brick_id
                LEFT JOIN BrickCategory bc ON b.Brick_id = bc.Brick_id
                LEFT JOIN Category c ON bc.Category_id = c.Category_id
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(serial))
            {
                sql += " AND b.SerialNumber LIKE @serial";
            }
            if (categoryId.HasValue)
            {
                sql += " AND c.Category_id = @catId";
            }
            if (!string.IsNullOrWhiteSpace(color))
            {
                sql += " AND b.Color = @color";
            }

            using var cmd = new SQLiteCommand(sql, conn);

            if (!string.IsNullOrWhiteSpace(serial))
                cmd.Parameters.AddWithValue("@serial", $"%{serial}%");

            if (categoryId.HasValue)
                cmd.Parameters.AddWithValue("@catId", categoryId.Value);

            if (!string.IsNullOrWhiteSpace(color))
                cmd.Parameters.AddWithValue("@color", color);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                bricks.Add(new Brick
                {
                    Id = reader.GetInt32(0),
                    SerialNumber = reader.GetString(1),
                    Color = reader.GetString(2),
                    Weight = reader.GetDouble(3),
                    PicturePath = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Quantity = reader.GetInt32(5),
                    Category = reader.IsDBNull(6) ? "No category" : reader.GetString(6)
                });
            }

            return bricks;
        }

        public static int CreateNewBrick(string serial, string color, double weight)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(@"
            INSERT INTO Bricks (SerialNumber, Color, Weight, Picture)
            VALUES (@sn, @color, @weight, '')
            RETURNING Brick_id;
            ", conn);

            cmd.Parameters.AddWithValue("@sn", serial);
            cmd.Parameters.AddWithValue("@color", color);
            cmd.Parameters.AddWithValue("@weight", weight);

            object? result = cmd.ExecuteScalar();

            if (result != null && int.TryParse(result.ToString(), out int id))
                return id;

            return -1;
        }

        public static Brick? GetBySerialNumber(string serial)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                "SELECT B.Brick_id, B.SerialNumber, B.Color, B.Weight, B.Picture " +
                "FROM Bricks B WHERE B.SerialNumber = @sn", conn);

            cmd.Parameters.AddWithValue("@sn", serial);

            using var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                return new Brick
                {
                    Id = rd.GetInt32(0),
                    SerialNumber = rd.GetString(1),
                    Color = rd.GetString(2),
                    Weight = rd.GetDouble(3),
                    PicturePath = rd.IsDBNull(4) ? null : rd.GetString(4)
                };
            }

            return null;
        }

        public static int AddBrick(string serial, string color, double weight, string picturePath)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                "INSERT INTO Bricks (SerialNumber, Color, Weight, Picture) " +
                "VALUES (@sn, @color, @weight, @pic); SELECT last_insert_rowid();",
                conn);

            cmd.Parameters.AddWithValue("@sn", serial);
            cmd.Parameters.AddWithValue("@color", color);
            cmd.Parameters.AddWithValue("@weight", weight);
            cmd.Parameters.AddWithValue("@pic", picturePath);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static void UpdateBrick(int id, string serial, string color, double weight, string picture)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                @"UPDATE Bricks 
          SET SerialNumber = @sn, Color = @color, Weight = @weight, Picture = @pic 
          WHERE Brick_id = @id", conn);

            cmd.Parameters.AddWithValue("@sn", serial);
            cmd.Parameters.AddWithValue("@color", color);
            cmd.Parameters.AddWithValue("@weight", weight);
            cmd.Parameters.AddWithValue("@pic", picture);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        public static int GetQuantityInInventoryBySerial(string serial)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(@"
                SELECT IFNULL(i.Quantity, 0)
                FROM Inventory i
                JOIN Bricks b ON b.Brick_id = i.Brick_id
                WHERE b.SerialNumber = @sn
            ", conn);

            cmd.Parameters.AddWithValue("@sn", serial);

            object? result = cmd.ExecuteScalar();
            return result == null ? 0 : Convert.ToInt32(result);
        }

        public static List<(string Serial, int Qty)> GetTopInventoryBricks(int limit = 10)
        {
            var list = new List<(string, int)>();

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(@"
        SELECT b.SerialNumber, i.Quantity
        FROM Inventory i
        JOIN Bricks b ON b.Brick_id = i.Brick_id
        ORDER BY i.Quantity DESC
        LIMIT @limit
    ", conn);

            cmd.Parameters.AddWithValue("@limit", limit);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                list.Add((rd.GetString(0), rd.GetInt32(1)));

            return list;
        }
        public static List<(string Serial, int Missing)> GetMissingInventoryBricks()
        {
            var list = new List<(string, int)>();

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(@"
        SELECT 
            b.SerialNumber,
            SUM(pb.	RequiredQty - pb.AssignedQty) AS Missing
        FROM ProjectBricks pb
        JOIN Bricks b ON b.Brick_id = pb.Brick_id
        WHERE pb.	RequiredQty > pb.AssignedQty
        GROUP BY b.SerialNumber
        HAVING Missing > 0
        ORDER BY Missing DESC
    ", conn);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                list.Add((rd.GetString(0), rd.GetInt32(1)));

            return list;
        }

    }
}
