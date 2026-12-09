// Creates the suggestions collection in cafeteria_db with sample diner suggestions.
//
// WARNING: this is a RESET script. Running it again deletes every suggestion in
// cafeteria_db and puts the sample data back. Use it to give every groupmate the
// same starting data, and to reset before running tests.
//
// Run it from a terminal:   mongosh --file database/seed-mongo.js
// Or in Compass: open the "_MONGOSH" tab at the bottom, paste this whole file, press Enter.

db = db.getSiblingDB("cafeteria_db");
db.suggestions.drop();

// Six suggestions, so the dashboard's "newest 5" preview can be tested.
// The last one has no details on purpose: MongoDB documents do not need the same fields.
db.suggestions.insertMany([
  {
    subject: "More vegetarian meals",
    message: "There is only one vegetarian option on Fridays.",
    details: { rating: 3, tags: ["vegetarian", "menu"], mealTime: "lunch" },
    createdAt: new Date("2026-12-01T04:10:00Z")
  },
  {
    subject: "Longer lunch line hours",
    message: "The line at noon is too long, please open a second counter.",
    details: { rating: 2, tags: ["queue", "service"], mealTime: "lunch" },
    createdAt: new Date("2026-12-02T04:30:00Z")
  },
  {
    subject: "Cold iced tea please",
    message: "The iced tea is often warm by afternoon.",
    details: { rating: 3, tags: ["drinks"], mealTime: "afternoon" },
    createdAt: new Date("2026-12-03T07:15:00Z")
  },
  {
    subject: "Great sisig",
    message: "The pork sisig is the best meal on the menu.",
    details: { rating: 5, tags: ["menu", "praise"], mealTime: "lunch" },
    createdAt: new Date("2026-12-04T04:05:00Z")
  },
  {
    subject: "Add breakfast meals",
    message: "Please serve silog meals before 9am.",
    details: { rating: 4, tags: ["menu", "breakfast"], mealTime: "breakfast" },
    createdAt: new Date("2026-12-05T00:45:00Z")
  },
  {
    subject: "Cleaner tables",
    message: "Tables near the window are not wiped between groups.",
    createdAt: new Date("2026-12-06T05:20:00Z")
  }
]);

print("suggestions in cafeteria_db: " + db.suggestions.countDocuments({}));
