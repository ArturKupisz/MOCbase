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

    }
}
