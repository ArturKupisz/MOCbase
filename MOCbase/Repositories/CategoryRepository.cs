using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase.Repositories
{
    internal class CategoryRepository
    {
        public static int GetOrCreateCustomCategory()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var check = new SQLiteCommand(
                "SELECT Category_id FROM Category WHERE CategoryName = 'Custom'", conn);

            object? result = check.ExecuteScalar();
            if (result != null)
                return Convert.ToInt32(result);

            using var insert = new SQLiteCommand(
                "INSERT INTO Category (CategoryName) VALUES ('Custom'); SELECT last_insert_rowid();", conn);

            return Convert.ToInt32(insert.ExecuteScalar());
        }

        public static void AssignBrickToCustom(int brickId)
        {
            int catId = GetOrCreateCustomCategory();

            using var conn = Database.GetConnection();
            conn.Open();

            using var assign = new SQLiteCommand(
                "INSERT INTO BrickCategory (Brick_id, Category_id) VALUES (@b, @c)", conn);

            assign.Parameters.AddWithValue("@b", brickId);
            assign.Parameters.AddWithValue("@c", catId);
            assign.ExecuteNonQuery();
        }
    }
}
