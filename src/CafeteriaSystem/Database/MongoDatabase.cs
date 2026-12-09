using MongoDB.Bson;
using MongoDB.Driver;

namespace CafeteriaSystem.Database;

// MongoDB access through the official driver. The suggestion CRUD methods (AddSuggestion,
// GetSuggestions, UpdateSuggestion, DeleteSuggestion) go in this class. Update and delete
// must filter by the full ObjectId (_id), never by subject text.
internal static class MongoDatabase
{
    // Default: MongoDB running on this PC. To use another server, set the environment
    // variable CAFETERIA_MONGO_URI instead of editing this line. See README.md.
    private const string DefaultUri = "mongodb://localhost:27017";
    private const string DatabaseName = "cafeteria_db";

    // One shared client for the whole app, created the first time it is needed.
    private static readonly Lazy<IMongoDatabase> database = new(() =>
    {
        var uri = Environment.GetEnvironmentVariable("CAFETERIA_MONGO_URI");
        var settings = MongoClientSettings.FromConnectionString(string.IsNullOrWhiteSpace(uri) ? DefaultUri : uri);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        return new MongoClient(settings).GetDatabase(DatabaseName);
    });

    // Typed as BsonDocument for now. Once the group agrees on a Suggestion class,
    // change this to IMongoCollection<Suggestion>.
    internal static IMongoCollection<BsonDocument> Suggestions() =>
        database.Value.GetCollection<BsonDocument>("suggestions");

    // Used by the Dashboard's setup check. Proves the server is reachable
    // and that database/seed-mongo.js has been run on this PC.
    internal static string CheckSetup()
    {
        try
        {
            var count = Suggestions().CountDocuments(FilterDefinition<BsonDocument>.Empty);
            return count == 0
                ? "connected, but 0 suggestions. Run database/seed-mongo.js."
                : $"connected, {count} suggestions";
        }
        catch (Exception ex)
        {
            return "NOT ready. " + ex.Message;
        }
    }
}
