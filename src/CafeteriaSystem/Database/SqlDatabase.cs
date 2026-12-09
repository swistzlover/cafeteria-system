using Microsoft.Data.SqlClient;

namespace CafeteriaSystem.Database;

// SQL Server access through ADO.NET. The menu CRUD methods (AddMenuItem, GetMenuItems,
// UpdateMenuItem, DeleteMenuItem) go in this class. Always use parameters (@Name, @Price),
// never string concatenation, so user input cannot change the SQL.
internal static class SqlDatabase
{
    // Default: local SQL Server Express, signed in with your Windows account (no password).
    // If your PC uses a different server name, set the environment variable
    // CAFETERIA_SQL_CONNECTION_STRING instead of editing this line. See README.md.
    private const string DefaultConnectionString =
        @"Server=.\SQLEXPRESS;Database=cafeteria_db;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5";

    internal static SqlConnection OpenConnection()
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

    // Used by the Dashboard's setup check. Proves the server is reachable
    // and that database/setup.sql has been run on this PC.
    internal static string CheckSetup()
    {
        try
        {
            using var connection = OpenConnection();
            using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.MenuItems;", connection);
            return $"connected, {command.ExecuteScalar()} menu items";
        }
        catch (Exception ex)
        {
            return "NOT ready. " + ex.Message;
        }
    }
}
