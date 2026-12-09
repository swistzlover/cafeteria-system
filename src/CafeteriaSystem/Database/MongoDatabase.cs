using CafeteriaSystem.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CafeteriaSystem.Database;

// MongoDB access through the official driver. Update and delete always filter by the
// full ObjectId (_id), never by subject text, so only the selected document is touched.
internal static class MongoDatabase
{
    // Default: MongoDB running on this PC. To use another server, set the environment
    // variable CAFETERIA_MONGO_URI instead of editing this line. See README.md.
    private const string DefaultUri = "mongodb://localhost:27017";
    private const string DatabaseName = "cafeteria_db";

    // One shared client for the whole app, created the first time it is needed.
    private static readonly Lazy<IMongoCollection<Suggestion>> suggestions = new(() =>
    {
        var uri = Environment.GetEnvironmentVariable("CAFETERIA_MONGO_URI");
        var settings = MongoClientSettings.FromConnectionString(string.IsNullOrWhiteSpace(uri) ? DefaultUri : uri);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        return new MongoClient(settings).GetDatabase(DatabaseName).GetCollection<Suggestion>("suggestions");
    });

    // ---- Diner Suggestions CRUD ----

    // Create (FR-005). MongoDB assigns the new ObjectId and the driver writes it back into suggestion.Id.
    internal static void AddSuggestion(Suggestion suggestion) => suggestions.Value.InsertOne(suggestion);

    // Read (FR-006). Newest first.
    internal static List<Suggestion> GetSuggestions() =>
        suggestions.Value.Find(FilterDefinition<Suggestion>.Empty)
            .SortByDescending(s => s.CreatedAt)
            .ToList();

    // Update (FR-007). $set on subject and message. When there are no optional values,
    // $unset removes the whole "details" field instead of storing an empty one.
    // Returns false if no document has this ObjectId any more.
    internal static bool UpdateSuggestion(ObjectId id, string subject, string message, SuggestionDetails? details)
    {
        var update = Builders<Suggestion>.Update
            .Set(s => s.Subject, subject)
            .Set(s => s.Message, message);
        update = details is null
            ? update.Unset(s => s.Details)
            : update.Set(s => s.Details, details);
        return suggestions.Value.UpdateOne(s => s.Id == id, update).MatchedCount == 1;
    }

    // Delete (FR-008). Returns false if no document has this ObjectId any more.
    internal static bool DeleteSuggestion(ObjectId id) =>
        suggestions.Value.DeleteOne(s => s.Id == id).DeletedCount == 1;

    // ---- Dashboard reads ----

    // FR-010. Counts the whole collection, not just the preview rows.
    internal static long CountSuggestions() =>
        suggestions.Value.CountDocuments(FilterDefinition<Suggestion>.Empty);

    // FR-012. Limit is applied by MongoDB, so only these documents are sent to the app.
    internal static List<Suggestion> GetNewestSuggestions(int limit) =>
        suggestions.Value.Find(FilterDefinition<Suggestion>.Empty)
            .SortByDescending(s => s.CreatedAt)
            .Limit(limit)
            .ToList();
}
