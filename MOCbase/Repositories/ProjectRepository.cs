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
                pb.RequiredQty,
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
                    Quantity = rd.GetInt32(0),      // RequiredQty
                    SerialNumber = rd.GetString(1),
                    Color = rd.GetString(2),
                    Weight = rd.GetDouble(3)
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

    }
}
