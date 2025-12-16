using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase
{
    public class InventoryRepository
    {
        public static void AddQuantity(int brickId, int quantity)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            // sprawdź czy istnieje
            using var checkCmd = new SQLiteCommand("SELECT COUNT(*) FROM Inventory WHERE Brick_id = @id", conn);
            checkCmd.Parameters.AddWithValue("@id", brickId);

            long count = (long)checkCmd.ExecuteScalar();

            if (count == 0)
            {
                using var insertCmd = new SQLiteCommand(
                    "INSERT INTO Inventory (Brick_id, Quantity) VALUES (@id, @qty)",
                    conn);
                insertCmd.Parameters.AddWithValue("@id", brickId);
                insertCmd.Parameters.AddWithValue("@qty", quantity);
                insertCmd.ExecuteNonQuery();
            }
            else
            {
                using var updateCmd = new SQLiteCommand(
                    "UPDATE Inventory SET Quantity = Quantity + @qty WHERE Brick_id = @id",
                    conn);
                updateCmd.Parameters.AddWithValue("@qty", quantity);
                updateCmd.Parameters.AddWithValue("@id", brickId);
                updateCmd.ExecuteNonQuery();
            }
        }
        public static void CreateInventoryEntry(int brickId)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            // Sprawdź czy już istnieje w inventory
            using (var checkCmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM Inventory WHERE Brick_id = @id", conn))
            {
                checkCmd.Parameters.AddWithValue("@id", brickId);

                long count = (long)checkCmd.ExecuteScalar();
                if (count > 0)
                    return;
            }

            using (var insertCmd = new SQLiteCommand(
                "INSERT INTO Inventory (Brick_id, Quantity) VALUES (@id, 0)", conn))
            {
                insertCmd.Parameters.AddWithValue("@id", brickId);
                insertCmd.ExecuteNonQuery();
            }
        }
        public static int GetAvailableQuantity(string serial)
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

    }

}
