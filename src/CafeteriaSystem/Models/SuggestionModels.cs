using System.ComponentModel;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CafeteriaSystem.Models;

// One document in the MongoDB "suggestions" collection.
// BsonIgnoreIfNull leaves a field out of the document entirely when it has no value,
// so a suggestion with no rating, tags or meal time has no "details" field at all.
[BsonIgnoreExtraElements]
public class Suggestion
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("subject")]
    public string Subject { get; set; } = "";

    [BsonElement("message")]
    public string Message { get; set; } = "";

    [BsonElement("details"), BsonIgnoreIfNull]
    public SuggestionDetails? Details { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; }

    // Flattens the document into one grid row. Missing optional fields show as blank.
    public SuggestionRow ToRow() => new(
        Id.ToString(),
        Subject,
        Message,
        Details?.Rating?.ToString() ?? "",
        Details?.Tags is { } tags ? string.Join(", ", tags) : "",
        Details?.MealTime ?? "",
        CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
}

// The optional nested document inside a suggestion.
[BsonIgnoreExtraElements]
public class SuggestionDetails
{
    [BsonElement("rating"), BsonIgnoreIfNull]
    public int? Rating { get; set; }

    [BsonElement("tags"), BsonIgnoreIfNull]
    public List<string>? Tags { get; set; }

    [BsonElement("mealTime"), BsonIgnoreIfNull]
    public string? MealTime { get; set; }
}

// What the grids show for one suggestion.
public record SuggestionRow(
    [property: DisplayName("ObjectId")] string Id,
    string Subject,
    string Message,
    string Rating,
    string Tags,
    [property: DisplayName("Meal time")] string MealTime,
    [property: DisplayName("Added")] string Added);
