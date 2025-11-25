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
    }

}
