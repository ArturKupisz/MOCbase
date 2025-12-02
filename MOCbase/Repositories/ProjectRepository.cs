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
    }
}
