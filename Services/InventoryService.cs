using Microsoft.Data.Sqlite;
using no_record_found.Database;
using no_record_found.Models;

namespace no_record_found.Services
{
    public class InventoryService
    {
        public List<InventoryItem> GetInventory()
        {
            List<InventoryItem> items = new List<InventoryItem>();

            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string sql = @"
                    SELECT ItemID, ItemKey, ItemName, Description
                    FROM Inventory
                    ORDER BY ItemID;";

                using (var command = new SqliteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new InventoryItem
                        {
                            ItemID = reader.GetInt32(0),
                            ItemKey = reader.GetString(1),
                            ItemName = reader.GetString(2),
                            Description = reader.IsDBNull(3)
                                ? ""
                                : reader.GetString(3)
                        });
                    }
                }
            }

            return items;
        }

        public void AddItem(InventoryItem item)
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string sql = @"
                    INSERT OR IGNORE INTO Inventory
                    (ItemKey, ItemName, Description)
                    VALUES (@key, @name, @description);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@key", item.ItemKey);
                    command.Parameters.AddWithValue("@name", item.ItemName);
                    command.Parameters.AddWithValue(
                        "@description", item.Description ?? "");

                    command.ExecuteNonQuery();
                }
            }
        }

        public void ClearInventory()
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string sql = "DELETE FROM Inventory;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public void RemoveItem(string itemKey)
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string sql = @"
                    DELETE FROM Inventory
                    WHERE ItemKey = @key;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@key", itemKey);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void InsertSampleData()
        {
            using (var connection =
                new SqliteConnection(DatabaseManager.ConnectionString))
            {
                connection.Open();

                string sql = @"
                    INSERT OR IGNORE INTO Inventory
                    (ItemKey, ItemName, Description)
                    VALUES
                    ('OLD_BRASS_KEY', 'Old Brass Key',
                     'A rusted key found inside the bedroom drawer.'),
                    ('FLASHLIGHT', 'Flashlight',
                     'An old flashlight. Still functional.'),
                    ('CELLAR_KEY', 'Cellar Key',
                     'A key with an unfamiliar marking.');";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}