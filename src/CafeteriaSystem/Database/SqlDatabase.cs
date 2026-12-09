using System.Data;
using CafeteriaSystem.Models;
using Microsoft.Data.SqlClient;

namespace CafeteriaSystem.Database;

// SQL Server access through ADO.NET. Every value from the user goes in as a typed
// parameter (@Name, @Price), never pasted into the SQL text, so input cannot change the query.
internal static class SqlDatabase
{
    // Default: local SQL Server Express, signed in with your Windows account (no password).
    // If your PC uses a different server name, set the environment variable
    // CAFETERIA_SQL_CONNECTION_STRING instead of editing this line. See README.md.
    private const string DefaultConnectionString =
        @"Server=.\SQLEXPRESS;Database=cafeteria_db;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5";

    private static SqlConnection OpenConnection()
    {
        var value = Environment.GetEnvironmentVariable("CAFETERIA_SQL_CONNECTION_STRING");
        var connection = new SqlConnection(string.IsNullOrWhiteSpace(value) ? DefaultConnectionString : value);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    // ---- Menu Catalog CRUD ----

    // Create (FR-001). Returns the number of rows inserted (1 on success).
    internal static int AddMenuItem(string name, decimal price, int categoryId)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(
            "INSERT INTO dbo.MenuItems (Name, Price, CategoryId) VALUES (@Name, @Price, @CategoryId);",
            connection);
        AddMenuItemParameters(command, name, price, categoryId);
        return command.ExecuteNonQuery();
    }

    // Read (FR-002). Joins Categories so the grid can show the category name.
    internal static List<MenuItem> GetMenuItems()
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("""
            SELECT m.MenuItemId, m.Name, m.Price, m.CategoryId, c.Name
            FROM dbo.MenuItems AS m
            JOIN dbo.Categories AS c ON c.CategoryId = m.CategoryId
            ORDER BY m.MenuItemId;
            """, connection);
        using var reader = command.ExecuteReader();
        var items = new List<MenuItem>();
        while (reader.Read())
            items.Add(new MenuItem(reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2),
                reader.GetInt32(3), reader.GetString(4)));
        return items;
    }

    // Update (FR-003). Changes only the row with this MenuItemId. Returns rows changed (1, or 0 if it no longer exists).
    internal static int UpdateMenuItem(int menuItemId, string name, decimal price, int categoryId)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(
            "UPDATE dbo.MenuItems SET Name = @Name, Price = @Price, CategoryId = @CategoryId WHERE MenuItemId = @MenuItemId;",
            connection);
        AddMenuItemParameters(command, name, price, categoryId);
        command.Parameters.Add("@MenuItemId", SqlDbType.Int).Value = menuItemId;
        return command.ExecuteNonQuery();
    }

    // Delete (FR-004). Removes only the row with this MenuItemId. Returns rows deleted.
    internal static int DeleteMenuItem(int menuItemId)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("DELETE FROM dbo.MenuItems WHERE MenuItemId = @MenuItemId;", connection);
        command.Parameters.Add("@MenuItemId", SqlDbType.Int).Value = menuItemId;
        return command.ExecuteNonQuery();
    }

    // Fills the category dropdown.
    internal static List<Category> GetCategories()
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("SELECT CategoryId, Name FROM dbo.Categories ORDER BY Name;", connection);
        using var reader = command.ExecuteReader();
        var categories = new List<Category>();
        while (reader.Read())
            categories.Add(new Category(reader.GetInt32(0), reader.GetString(1)));
        return categories;
    }

    private static void AddMenuItemParameters(SqlCommand command, string name, decimal price, int categoryId)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
        var priceParameter = command.Parameters.Add("@Price", SqlDbType.Decimal);
        priceParameter.Precision = 8;
        priceParameter.Scale = 2;
        priceParameter.Value = price;
        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;
    }

    // ---- Dashboard reads ----

    // FR-009. ExecuteScalar returns the single value of COUNT(*).
    internal static int CountMenuItems()
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.MenuItems;", connection);
        return (int)command.ExecuteScalar();
    }

    // FR-011. LEFT JOIN keeps categories with no items, so they show 0 instead of disappearing.
    internal static List<CategoryCount> GetCategoryCounts()
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("""
            SELECT c.Name, COUNT(m.MenuItemId)
            FROM dbo.Categories AS c
            LEFT JOIN dbo.MenuItems AS m ON m.CategoryId = c.CategoryId
            GROUP BY c.CategoryId, c.Name
            ORDER BY c.Name;
            """, connection);
        using var reader = command.ExecuteReader();
        var counts = new List<CategoryCount>();
        while (reader.Read())
            counts.Add(new CategoryCount(reader.GetString(0), reader.GetInt32(1)));
        return counts;
    }
}
