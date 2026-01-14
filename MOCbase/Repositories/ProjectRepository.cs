using MOCbase.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase.Repositories
{
    public static class ProjectRepository
    {
        public static List<Project> GetAll()
        {
            List<Project> list = new();

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                @"SELECT Project_id, Name, Description, Status, Image
                  FROM Project
                  ORDER BY Project_id DESC", conn);

            using var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                list.Add(new Project
                {
                    Id = rd.GetInt32(0),
                    Name = rd.GetString(1),
                    Description = rd.GetString(2),
                    Status = rd.GetString(3),
                    PicturePath = rd.IsDBNull(4) ? null : rd.GetString(4)
                });
            }

            return list;
        }
        public static Project? GetProjectById(int id)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                @"SELECT Project_id, Name, Description, Status, Image
                  FROM Project
                  WHERE Project_id = @id
                  LIMIT 1", conn);

            cmd.Parameters.AddWithValue("@id", id);

            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;

            return new Project
            {
                Id = rd.GetInt32(0),
                Name = rd.GetString(1),
                Description = rd.GetString(2),
                Status = rd.GetString(3),
                PicturePath = rd.IsDBNull(4) ? null : rd.GetString(4)
            };
        }

        public static List<ProjectBrick> GetBricksForProject(int projectId)
        {
            List<ProjectBrick> list = new();

            using var conn = Database.GetConnection();
            conn.Open();

            string sql = @"
            SELECT 
                pb.PrBr_id,
                pb.Brick_id,
                pb.RequiredQty,
                pb.AssignedQty,
                b.SerialNumber,
                b.Color,
                b.Weight
            FROM ProjectBricks pb
            JOIN Bricks b ON b.Brick_id = pb.Brick_id
            WHERE pb.Project_id = @pid";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@pid", projectId);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new ProjectBrick
                {
                    ProjectBrick_id = rd.GetInt32(0),
                    Brick_id = rd.GetInt32(1),
                    Quantity = rd.GetInt32(2),     // RequiredQty
                    AssignedQty = rd.GetInt32(3),
                    SerialNumber = rd.GetString(4),
                    Color = rd.GetString(5),
                    Weight = rd.GetDouble(6)
                });
            }

            return list;
        }

        public static void IncreaseBrickQty(int projectId, string serial, int qty)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            // pobierz ID klocka po serialu
            int brickId = -1;

            using (var cmd = new SQLiteCommand(
                "SELECT Brick_id FROM Bricks WHERE SerialNumber = @sn", conn))
            {
                cmd.Parameters.AddWithValue("@sn", serial);
                var result = cmd.ExecuteScalar();
                if (result == null) return;

                brickId = Convert.ToInt32(result);
            }

            // Aktualizacja ilości
            using (var cmd2 = new SQLiteCommand(
                @"UPDATE ProjectBricks 
          SET RequiredQty = RequiredQty + @q 
          WHERE Project_id = @pid AND Brick_id = @bid", conn))
            {
                cmd2.Parameters.AddWithValue("@q", qty);
                cmd2.Parameters.AddWithValue("@pid", projectId);
                cmd2.Parameters.AddWithValue("@bid", brickId);
                cmd2.ExecuteNonQuery();
            }
        }

        public static void UpdateProject(Project p)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                @"UPDATE Project 
          SET Name = @n, 
              Description = @d, 
              Status = @s, 
              Image = @img
          WHERE Project_id = @id", conn);

            cmd.Parameters.AddWithValue("@n", p.Name);
            cmd.Parameters.AddWithValue("@d", p.Description);
            cmd.Parameters.AddWithValue("@s", p.Status);
            cmd.Parameters.AddWithValue("@img", p.PicturePath ?? "");
            cmd.Parameters.AddWithValue("@id", p.Id);

            cmd.ExecuteNonQuery();
        }

        public static void AddBrickToProject(int projectId, string serial, int qty)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            int brickId = -1;

            using (var cmd = new SQLiteCommand(
                "SELECT Brick_id FROM Bricks WHERE SerialNumber = @sn", conn))
            {
                cmd.Parameters.AddWithValue("@sn", serial);
                brickId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (var cmd2 = new SQLiteCommand(
                @"INSERT INTO ProjectBricks (Project_id, Brick_id, RequiredQty, AssignedQty)
          VALUES (@pid, @bid, @q, 0)", conn))
            {
                cmd2.Parameters.AddWithValue("@pid", projectId);
                cmd2.Parameters.AddWithValue("@bid", brickId);
                cmd2.Parameters.AddWithValue("@q", qty);
                cmd2.ExecuteNonQuery();
            }
        }
        public static bool AssignBrickFromInventory(
            int projectId,
            int brickId,
            int qty,
            out string error)
        {
            error = "";

            using var conn = Database.GetConnection();
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                int required = 0;
                int assigned = 0;

                // 1. Pobierz RequiredQty i AssignedQty
                using (var cmd = new SQLiteCommand(
                    @"SELECT RequiredQty, AssignedQty 
              FROM ProjectBricks
              WHERE Project_id = @pid AND Brick_id = @bid", conn))
                {
                    cmd.Parameters.AddWithValue("@pid", projectId);
                    cmd.Parameters.AddWithValue("@bid", brickId);

                    using var rd = cmd.ExecuteReader();
                    if (!rd.Read())
                    {
                        error = "Nie znaleziono klocka w projekcie";
                        return false;
                    }

                    required = rd.GetInt32(0);
                    assigned = rd.GetInt32(1);
                }

                int remaining = required - assigned;
                if (qty > remaining)
                {
                    error = $"Możesz przypisać maks. {remaining}";
                    return false;
                }

                int inventoryQty = 0;

                // 2. Sprawdź magazyn
                using (var cmd = new SQLiteCommand(
                    @"SELECT Quantity FROM Inventory WHERE Brick_id = @bid", conn))
                {
                    cmd.Parameters.AddWithValue("@bid", brickId);
                    inventoryQty = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (inventoryQty < qty)
                {
                    error = "Brak wystarczającej ilości w magazynie";
                    return false;
                }

                // 3. Odejmij z magazynu
                using (var cmd = new SQLiteCommand(
                    @"UPDATE Inventory 
              SET Quantity = Quantity - @q 
              WHERE Brick_id = @bid", conn))
                {
                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@bid", brickId);
                    cmd.ExecuteNonQuery();
                }

                // 4. Dodaj do projektu
                using (var cmd = new SQLiteCommand(
                    @"UPDATE ProjectBricks 
              SET AssignedQty = AssignedQty + @q
              WHERE Project_id = @pid AND Brick_id = @bid", conn))
                {
                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@pid", projectId);
                    cmd.Parameters.AddWithValue("@bid", brickId);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                error = "Błąd przypisywania klocków";
                return false;
            }
        }
        public static void UnassignBrickQty(
            int projectId,
            int brickId,
            int qty)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var tx = conn.BeginTransaction();

            // 1️⃣ sprawdzamy ile jest przypisane
            int assigned = 0;
            using (var check = new SQLiteCommand(
                @"SELECT AssignedQty 
          FROM ProjectBricks 
          WHERE Project_id = @pid AND Brick_id = @bid",
                conn))
            {
                check.Parameters.AddWithValue("@pid", projectId);
                check.Parameters.AddWithValue("@bid", brickId);
                assigned = Convert.ToInt32(check.ExecuteScalar());
            }

            if (qty <= 0 || qty > assigned)
                throw new Exception("Nieprawidłowa ilość do cofnięcia.");

            // 2️⃣ odejmujemy z projektu
            using (var updProject = new SQLiteCommand(
                @"UPDATE ProjectBricks
          SET AssignedQty = AssignedQty - @q
          WHERE Project_id = @pid AND Brick_id = @bid",
                conn))
            {
                updProject.Parameters.AddWithValue("@q", qty);
                updProject.Parameters.AddWithValue("@pid", projectId);
                updProject.Parameters.AddWithValue("@bid", brickId);
                updProject.ExecuteNonQuery();
            }

            // 3️⃣ oddajemy do magazynu
            using (var updInv = new SQLiteCommand(
                @"UPDATE Inventory
          SET Quantity = Quantity + @q
          WHERE Brick_id = @bid",
                conn))
            {
                updInv.Parameters.AddWithValue("@q", qty);
                updInv.Parameters.AddWithValue("@bid", brickId);
                updInv.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public static void RemoveBrickFromProject(int projectId, int brickId)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var tx = conn.BeginTransaction();

            // 1. Pobierz AssignedQty
            int assigned = 0;
            using (var cmd = new SQLiteCommand(
                @"SELECT AssignedQty 
          FROM ProjectBricks 
          WHERE Project_id = @pid AND Brick_id = @bid", conn, tx))
            {
                cmd.Parameters.AddWithValue("@pid", projectId);
                cmd.Parameters.AddWithValue("@bid", brickId);

                var result = cmd.ExecuteScalar();
                if (result == null)
                    throw new Exception("Nie znaleziono klocka w projekcie.");

                assigned = Convert.ToInt32(result);
            }

            // 2. Oddaj przypisane do magazynu
            if (assigned > 0)
            {
                using var cmd2 = new SQLiteCommand(
                    @"UPDATE Inventory 
              SET Quantity = Quantity + @q 
              WHERE Brick_id = @bid", conn, tx);

                cmd2.Parameters.AddWithValue("@q", assigned);
                cmd2.Parameters.AddWithValue("@bid", brickId);
                cmd2.ExecuteNonQuery();
            }

            // 3. Usuń klocek z projektu
            using var cmd3 = new SQLiteCommand(
                @"DELETE FROM ProjectBricks 
          WHERE Project_id = @pid AND Brick_id = @bid", conn, tx);

            cmd3.Parameters.AddWithValue("@pid", projectId);
            cmd3.Parameters.AddWithValue("@bid", brickId);
            cmd3.ExecuteNonQuery();

            tx.Commit();
        }

        public static List<int> GetBrickIdsForProject2(int projectId)
        {
            List<int> ids = new();

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(@"
        SELECT Brick_id
        FROM ProjectBricks
        WHERE Project_id = @pid
    ", conn);

            cmd.Parameters.AddWithValue("@pid", projectId);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                ids.Add(rd.GetInt32(0));

            return ids;
        }

        public static Dictionary<string, int> GetProjectStatusStats()
        {
            Dictionary<string, int> result = new();

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                @"SELECT Status, COUNT(*) 
          FROM Project 
          GROUP BY Status", conn);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                result[rd.GetString(0)] = rd.GetInt32(1);
            }

            return result;
        }

        public static Dictionary<string, int> GetBrickCountPerProject()
        {
            Dictionary<string, int> result = new();

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                @"SELECT p.Name, SUM(pb.RequiredQty)
          FROM Project p
          JOIN ProjectBricks pb ON pb.Project_id = p.Project_id
          GROUP BY p.Project_id", conn);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                result[rd.GetString(0)] = rd.IsDBNull(1) ? 0 : rd.GetInt32(1);
            }

            return result;
        }

        public static List<BrickUsageStat> GetMostUsedBricks()
        {
            var result = new List<BrickUsageStat>();

            using var conn = Database.GetConnection();
            conn.Open();

            string sql = @"
        SELECT 
            b.SerialNumber,
            SUM(pb.AssignedQty) AS TotalQty
        FROM ProjectBricks pb
        JOIN Bricks b ON b.Brick_id = pb.Brick_id
        GROUP BY b.SerialNumber
        ORDER BY TotalQty DESC
        LIMIT 10;
    ";

            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                result.Add(new BrickUsageStat
                {
                    SerialNumber = reader["SerialNumber"].ToString()!,
                    TotalQty = Convert.ToInt32(reader["TotalQty"])
                });
            }

            return result;
        }

        public static double GetAverageBricksPerProject()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(@"
        SELECT AVG(TotalQty)
        FROM (
            SELECT SUM(RequiredQty) AS TotalQty
            FROM ProjectBricks
            GROUP BY Project_id
        )
    ", conn);

            object? result = cmd.ExecuteScalar();
            return result == null ? 0 : Math.Round(Convert.ToDouble(result), 2);
        }

        public static List<(string Name, int Qty)> GetTopProjectsByBricks(int limit = 5)
        {
            var list = new List<(string, int)>();

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(@"
        SELECT p.Name, SUM(pb.RequiredQty) AS Qty
        FROM Project p
        JOIN ProjectBricks pb ON pb.Project_id = p.Project_id
        GROUP BY p.Project_id
        ORDER BY Qty DESC
        LIMIT @limit
    ", conn);

            cmd.Parameters.AddWithValue("@limit", limit);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                list.Add((rd.GetString(0), rd.GetInt32(1)));

            return list;
        }

        public static List<(string Name, double Weight)> GetTopProjectsByWeight(int limit = 5)
        {
            var list = new List<(string, double)>();

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(@"
        SELECT p.Name, SUM(pb.RequiredQty * b.Weight) AS TotalWeight
        FROM Project p
        JOIN ProjectBricks pb ON pb.Project_id = p.Project_id
        JOIN Bricks b ON b.Brick_id = pb.Brick_id
        GROUP BY p.Project_id
        ORDER BY TotalWeight DESC
        LIMIT @limit
    ", conn);

            cmd.Parameters.AddWithValue("@limit", limit);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                list.Add((rd.GetString(0), Math.Round(rd.GetDouble(1), 1)));

            return list;
        }

        public static Dictionary<string, int> GetWarehouseShortages(int? projectId)
        {
            Dictionary<string, int> result = new();

            using var conn = Database.GetConnection();
            conn.Open();

            string sql = @"
        SELECT 
            b.SerialNumber,
            SUM(pb.RequiredQty - pb.AssignedQty - IFNULL(i.Quantity, 0)) AS Missing
        FROM ProjectBricks pb
        JOIN Bricks b ON b.Brick_id = pb.Brick_id
        LEFT JOIN Inventory i ON i.Brick_id = b.Brick_id
        WHERE (pb.RequiredQty - pb.AssignedQty - IFNULL(i.Quantity, 0)) > 0
    ";

            if (projectId.HasValue)
                sql += " AND pb.Project_id = @pid";

            sql += " GROUP BY b.SerialNumber ORDER BY Missing DESC LIMIT 10";

            using var cmd = new SQLiteCommand(sql, conn);

            if (projectId.HasValue)
                cmd.Parameters.AddWithValue("@pid", projectId.Value);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                result[rd.GetString(0)] = rd.GetInt32(1);
            }

            return result;
        }

        public static double GetAssignedCompletionPercent(int? projectId)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string sql = @"
        SELECT 
            SUM(pb.AssignedQty) * 100.0 / NULLIF(SUM(pb.RequiredQty), 0)
        FROM ProjectBricks pb
        WHERE 1 = 1
    ";

            if (projectId.HasValue)
                sql += " AND pb.Project_id = @pid";

            using var cmd = new SQLiteCommand(sql, conn);

            if (projectId.HasValue)
                cmd.Parameters.AddWithValue("@pid", projectId.Value);

            object? result = cmd.ExecuteScalar();

            if (result == DBNull.Value || result == null)
                return 0;

            return Math.Round(Convert.ToDouble(result), 1);
        }
        public static Dictionary<string, int> GetBrickCategoriesUsage(int? projectId)
        {
            Dictionary<string, int> result = new();

            using var conn = Database.GetConnection();
            conn.Open();

            string sql = @"
        SELECT 
            IFNULL(c.CategoryName, 'Brak kategorii') AS Category,
            SUM(pb.RequiredQty) AS Qty
        FROM ProjectBricks pb
        JOIN Bricks b ON b.Brick_id = pb.Brick_id
        LEFT JOIN BrickCategory bc ON bc.Brick_id = b.Brick_id
        LEFT JOIN Category c ON c.Category_id = bc.Category_id
        WHERE 1 = 1
    ";

            if (projectId.HasValue)
                sql += " AND pb.Project_id = @pid";

            sql += " GROUP BY Category ORDER BY Qty DESC";

            using var cmd = new SQLiteCommand(sql, conn);

            if (projectId.HasValue)
                cmd.Parameters.AddWithValue("@pid", projectId.Value);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                result[rd.GetString(0)] = rd.GetInt32(1);
            }

            return result;
        }

        public static void CreateProject(string name, string description)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(@"
        INSERT INTO Project (Name, Description, Status, Image)
        VALUES (@name, @desc, 'InProgress', '')
    ", conn);

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@desc", description);

            cmd.ExecuteNonQuery();
        }

        public static void UpdateProjectStatus(int projectId, string status)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand(
                "UPDATE Project SET Status = @status WHERE Project_id = @id", conn);

            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", projectId);

            cmd.ExecuteNonQuery();
        }

        public static void DeleteProject(int projectId)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tr = conn.BeginTransaction();

            try
            {
                // 1. Oddajemy wszystkie przypisane klocki do magazynu
                using (var cmd = new SQLiteCommand(@"
            UPDATE Inventory
            SET Quantity = Quantity + (
                SELECT IFNULL(SUM(pb.AssignedQty), 0)
                FROM ProjectBricks pb
                WHERE pb.Project_id = @pid
                AND pb.Brick_id = Inventory.Brick_id
            )
            WHERE Brick_id IN (
                SELECT Brick_id FROM ProjectBricks WHERE Project_id = @pid
            );
        ", conn, tr))
                {
                    cmd.Parameters.AddWithValue("@pid", projectId);
                    cmd.ExecuteNonQuery();
                }

                // 2. Usuwamy powiązania klocków z projektem
                using (var cmd = new SQLiteCommand(
                    "DELETE FROM ProjectBricks WHERE Project_id = @pid;",
                    conn, tr))
                {
                    cmd.Parameters.AddWithValue("@pid", projectId);
                    cmd.ExecuteNonQuery();
                }

                // 3. Usuwamy projekt
                using (var cmd = new SQLiteCommand(
                    "DELETE FROM Project WHERE Project_id = @pid;",
                    conn, tr))
                {
                    cmd.Parameters.AddWithValue("@pid", projectId);
                    cmd.ExecuteNonQuery();
                }

                tr.Commit();
            }
            catch
            {
                tr.Rollback();
                throw;
            }
        }

    }
}
