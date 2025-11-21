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
    }
}
