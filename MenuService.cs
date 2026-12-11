using Microsoft.Data.SqlClient;
using System.Globalization;

namespace kopiStore.Service
{
    public class MenuItemRow
    {
        public int MenuItemID { get; set; }
        public string ItemName { get; set; } = "";
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
    }

    public static class MenuService
    {
        public static List<MenuItemRow> GetItems(string categoryName)
        {
            var list = new List<MenuItemRow>();

            using var conn = DatabaseService.GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT m.MenuItemID, m.ItemName, m.Price, m.IsAvailable
                FROM dbo.MenuItems m
                JOIN dbo.Categories c ON c.CategoryID = m.CategoryID
                WHERE c.CategoryName = @cat AND m.IsActive = 1
                ORDER BY m.MenuItemID", conn);
            cmd.Parameters.AddWithValue("@cat", categoryName);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new MenuItemRow
                {
                    MenuItemID = r.GetInt32(0),
                    ItemName = r.GetString(1),
                    Price = r.GetDecimal(2),
                    IsAvailable = r.GetBoolean(3)
                });
            }
            return list;
        }

        /// <summary>Returns null on success, or an error message.</summary>
        public static string? UpdatePrice(int menuItemId, decimal newPrice, int actingUserId)
        {
            if (!Session.IsInRole("Admin")) return "Only admins can change prices.";
            if (newPrice < 0) return "Price cannot be negative.";

            using var conn = DatabaseService.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            decimal oldPrice;
            using (var get = new SqlCommand(
                "SELECT Price FROM dbo.MenuItems WHERE MenuItemID = @id", conn, tx))
            {
                get.Parameters.AddWithValue("@id", menuItemId);
                var o = get.ExecuteScalar();
                if (o == null) return "Menu item not found.";
                oldPrice = Convert.ToDecimal(o);
            }

            using (var upd = new SqlCommand(
                "UPDATE dbo.MenuItems SET Price = @p, UpdatedAt = SYSUTCDATETIME() WHERE MenuItemID = @id",
                conn, tx))
            {
                upd.Parameters.AddWithValue("@p", newPrice);
                upd.Parameters.AddWithValue("@id", menuItemId);
                upd.ExecuteNonQuery();
            }

            using (var log = new SqlCommand(@"
                INSERT dbo.AuditLogs (UserID, Action, EntityName, EntityID, OldValue, NewValue)
                VALUES (@u, N'UPDATE_PRICE', N'MenuItems', @id, @old, @new)", conn, tx))
            {
                log.Parameters.AddWithValue("@u", actingUserId);
                log.Parameters.AddWithValue("@id", menuItemId.ToString());
                log.Parameters.AddWithValue("@old", oldPrice.ToString("0.00", CultureInfo.InvariantCulture));
                log.Parameters.AddWithValue("@new", newPrice.ToString("0.00", CultureInfo.InvariantCulture));
                log.ExecuteNonQuery();
            }

            tx.Commit();
            return null;
        }
    }
}