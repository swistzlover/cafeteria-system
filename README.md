# Cafeteria Menu and Diner Suggestions

Final project for Event-Driven Programming, Application Development, and Advanced Database.

A Windows Forms app with three screens:

| Screen | Database | Subject it is graded in |
|---|---|---|
| Menu Catalog | SQL Server (`cafeteria_db`, tables `Categories` and `MenuItems`) through ADO.NET | Event-Driven Programming |
| Diner Suggestions | MongoDB (`cafeteria_db`, collection `suggestions`) | Advanced Database |
| Dashboard | Reads from both, never writes | Both |

The two databases are separate on purpose. They never sync, and a suggestion does not point to a menu item.

## How it works

![How the Cafeteria System works: the app's three screens, the two code files that talk to the databases, SQL Server with fixed columns, MongoDB with optional fields, and the four steps of one delete](docs/images/how-it-works.png)

Read it top to bottom: a person clicks a screen in the app, the screen calls one of two code files, and each code file talks to its own database. The strip at the bottom follows one click (deleting a menu item) all the way through.

### The code, top to bottom

**Main window (`MainForm.cs`).** Each screen is created once and reused, so text typed into a screen is still there when you come back. One closing handler covers both the Exit button and the window's X button:

```csharp
private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
{
    var answer = MessageBox.Show("Exit the Cafeteria System?", "Exit",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
    if (answer == DialogResult.No)
        e.Cancel = true;
}
```

**Menu Catalog screen (`Views/MenuView.cs`).** Each button's event handler checks the input first, then calls the database:

```csharp
private void btnDelete_Click(object sender, EventArgs e)
{
    if (selected is null) { ShowError("Select a menu item in the list first."); return; }
    var answer = MessageBox.Show($"Delete \"{selected.Name}\" (ID {selected.MenuItemId})?\nThis cannot be undone.",
        "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
    if (answer != DialogResult.Yes) { ShowInfo("Delete cancelled. Nothing was changed."); return; }
    var item = selected;
    RunWrite(() => SqlDatabase.DeleteMenuItem(item.MenuItemId), $"Deleted \"{item.Name}\".");
}
```

`TryReadFields` checks the name (1 to 100 characters), the price (0.01 to 9,999.99, at most 2 decimals) and that a category is chosen. On the first problem it shows a red message and nothing is saved. After every successful change, the grid reloads from the database so it shows what is really stored.

**SQL Server (`Database/SqlDatabase.cs`, ADO.NET).** Every value goes in as a typed parameter, never pasted into the SQL text, so user input cannot change the query:

```csharp
internal static int AddMenuItem(string name, decimal price, int categoryId)
{
    using var connection = OpenConnection();
    using var command = new SqlCommand(
        "INSERT INTO dbo.MenuItems (Name, Price, CategoryId) VALUES (@Name, @Price, @CategoryId);", connection);
    AddMenuItemParameters(command, name, price, categoryId);
    return command.ExecuteNonQuery();
}

internal static int CountMenuItems()   // Dashboard: ExecuteScalar
{
    using var connection = OpenConnection();
    using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.MenuItems;", connection);
    return (int)command.ExecuteScalar();
}
```

Read uses `ExecuteReader` with a JOIN to get the category name. Update and Delete filter `WHERE MenuItemId = @MenuItemId`, so only the selected row changes. Items per category uses `LEFT JOIN ... GROUP BY`, so Desserts shows 0 instead of disappearing.

**MongoDB (`Database/MongoDatabase.cs`, official driver).** Update and delete always filter by the full ObjectId:

```csharp
internal static bool UpdateSuggestion(ObjectId id, string subject, string message, SuggestionDetails? details)
{
    var update = Builders<Suggestion>.Update.Set(s => s.Subject, subject).Set(s => s.Message, message);
    update = details is null ? update.Unset(s => s.Details) : update.Set(s => s.Details, details);
    return suggestions.Value.UpdateOne(s => s.Id == id, update).MatchedCount == 1;
}

internal static List<Suggestion> GetNewestSuggestions(int limit) =>   // Dashboard: newest 5
    suggestions.Value.Find(FilterDefinition<Suggestion>.Empty)
        .SortByDescending(s => s.CreatedAt).Limit(limit).ToList();
```

**The document model (`Models/SuggestionModels.cs`).** `[BsonIgnoreIfNull]` leaves an empty field out of the stored document. A suggestion with no rating, tags or meal time has no `details` field at all: documents in one collection do not need the same fields.

**Dashboard (`Views/DashboardView.cs`).** Reads both databases at the same time, off the main thread, so the window does not freeze. If one database is down, its total shows `Unavailable` (not 0) and the other keeps showing its data.

## Rubric check

**Event-Driven Programming**

| Criterion (points) | Where it is covered | Proven by |
|---|---|---|
| Windows Forms interface (10) | Top bar tabs, 3 screens, labelled fields, grids | Section 4 screenshots |
| Event handlers (20) | Click, CellClick, Load and FormClosing handlers; grids reload after every change; Dashboard re-reads on open | TC-022, TC-023 |
| ADO.NET connectivity (20) | SqlConnection, typed parameters, `ExecuteReader`, `ExecuteScalar` | TC-002, TC-018 |
| CRUD operations (40) | Add, view, update, delete by MenuItemId | TC-001 to TC-004 |
| Validation and error handling (10) | Field checks, Yes/No confirmation, red messages, `Unavailable` | TC-005 to TC-009, TC-024 |

**Application Development**

| Criterion (points) | Where it is covered |
|---|---|
| Functional requirements (30) | 14 requirements with measurable acceptance criteria (document Section 3) |
| Test scenarios and test cases (30) | 24 test cases (20 required), including invalid input, cancel, empty data and a database being down. The score depends on honest results recorded on testing day |
| Requirements traceability (30) | Every requirement mapped to its control, handler, database operation and tests (Section 8) |
| Documentation (10) | One editable .docx, this README, setup scripts |

**Advanced Database**

| Criterion (points) | Where it is covered | Proven by |
|---|---|---|
| Collection and document design (20) | Field and type table, optional nested `details`, ObjectId (Section 6) | TC-010, TC-011 |
| MongoDB CRUD (60) | InsertOne, Find, UpdateOne with `$set`/`$unset`, DeleteOne by `_id`, checked with `findOne` in Compass | TC-010 to TC-017 |
| Application integration (20) | Suggestions grid, Dashboard total and newest 5 | TC-012, TC-019, TC-021 |

**Instructor rules:** WinForms with ADO.NET and the official MongoDB driver; one editable document plus setup scripts and source; no passwords anywhere (Windows sign-in, local MongoDB); at least 20 test cases (24); untested cases stay `Not Executed`, and no `Pass` results are copied from the sample; the document follows the required demonstration order.

## Testing day and the project document

The document to submit is `docs/Cafeteria_Menu_Diner_Suggestions_Project.docx`, built from the instructor's template. Everything still to fill in is **highlighted yellow**: the 8 member names on the cover, 3 interface screenshots (Section 4), and for each test case its screenshots, Actual result, and Tested by / date.

For each test:

1. If an earlier test changed data, reset first (`setup.sql` in SSMS, `seed-mongo.js` in Compass), then click View in the app.
2. Follow the Steps. Paste each screenshot over its yellow line.
3. Write what actually happened, and set Status to `Pass` or `Fail`. An honest Fail is fine.
4. Remove the yellow highlight from what you filled in.

Split the 24 tests 3 per member, and put each tester's name in "Tested by".

- **TC-018 deletes every menu item on purpose.** Run `setup.sql` right after it.
- **TC-024 stops the MongoDB service**, which needs an administrator account. If that is not possible, leave it `Not Executed`.
- **Do not change the code on testing day.** The document contains a copy of the code, and that copy does not update itself.

Before exporting to PDF, right-click the Table of Contents and choose **Update Field**, then **Update entire table**, because the pasted pictures move the page numbers. Submit the PDF and keep the .docx as well.

## 0. Get access (once per person)

This repo is private. Without access, the link shows "404 Not Found".

1. Make a free GitHub account if you do not have one, and send your username to the repo owner.
2. The owner adds you under the repo's **Settings > Collaborators > Add people**.
3. Accept the invite from your email or your GitHub notifications.

## 1. Install (once per PC, takes 1 to 2 hours, do it before the group meets)

All free.

1. **Visual Studio 2022 or 2026 Community**, with the **.NET desktop development** workload ticked. <https://visualstudio.microsoft.com/downloads/>
2. **SQL Server 2022 Express**, choose **Basic** install. Keep the instance name `SQLEXPRESS`. <https://www.microsoft.com/en-us/sql-server/sql-server-downloads>
3. **SQL Server Management Studio (SSMS)**, to look at tables and run `setup.sql`. <https://aka.ms/ssmsfullsetup>
4. **MongoDB Community Server**, keep "Install MongoD as a Service" ticked, and tick "Install MongoDB Compass". <https://www.mongodb.com/try/download/community>
5. **Git**. <https://git-scm.com/download/win>

## 2. Get the code

In PowerShell, in the folder where you want the project:

```powershell
git clone https://github.com/swistzlover/cafeteria-system.git
cd cafeteria-system
```

The first time, Git opens a window asking you to sign in to GitHub. Sign in with the account that accepted the invite.

## 3. Create the databases (once per PC, and again whenever you want to reset the data)

Both scripts are **reset scripts**: running them again wipes that database's data and puts the samples back.

- **SQL Server:** open SSMS. Server name `.\SQLEXPRESS`, Authentication **Windows Authentication**, and tick **Trust server certificate** (newer SSMS versions refuse to connect without it). Click Connect, then **File > Open > File** and pick `database/setup.sql`, then press Execute. It should list 8 menu items.
- **MongoDB:** open Compass, connect to `mongodb://localhost:27017`, open the `_MONGOSH` tab at the bottom, paste all of `database/seed-mongo.js`, press Enter. It should print `suggestions in cafeteria_db: 6`.

## 4. Run

Open `CafeteriaSystem.sln` in Visual Studio and press F5.

The first F5 needs internet: Visual Studio downloads the two database libraries (Microsoft.Data.SqlClient and MongoDB.Driver), so it takes a minute. After that it runs offline.

The Dashboard opens first. With fresh sample data, your PC is ready when its two tiles show:

```
Menu items · SQL Server     8
Suggestions · MongoDB       6
```

If a tile says `Unavailable` in red, the red line at the bottom of the Dashboard says why. Common causes:

- `SQL Server: ... network-related` means SQL Server Express is not installed or its instance is not named `SQLEXPRESS`. See "Different server name" below.
- `Invalid object name 'dbo.MenuItems'` means `setup.sql` was not run yet.
- `MongoDB: ... timeout` means the MongoDB service is not running.
- Suggestions `0` (not Unavailable) means MongoDB works but `seed-mongo.js` was not run yet.

### Different server name

Do not edit the connection string in the code, because that breaks it for everyone else. Set an environment variable on your own PC instead, then restart Visual Studio:

```powershell
setx CAFETERIA_SQL_CONNECTION_STRING "Server=YOURPC\YOURINSTANCE;Database=cafeteria_db;Integrated Security=True;TrustServerCertificate=True"
setx CAFETERIA_MONGO_URI "mongodb://localhost:27017"
```

Never put a password in the code or in this repo.

### If SQL Server Express will not install: use LocalDB

SQL Server Express setup can fail with error 1706 ("Microsoft ODBC Driver 17 for SQL Server cannot be found") on a PC that already has a newer ODBC Driver 17. LocalDB is a small SQL Server that comes with Visual Studio and works with this app unchanged. Check for it with `sqllocaldb info`.

If that prints nothing or "not recognized", install it: open **Visual Studio Installer**, click **Modify**, go to **Individual components**, tick **SQL Server Express LocalDB**, and click Modify again. Then open a new PowerShell window.

Once `sqllocaldb info` lists `MSSQLLocalDB`, run these from inside the `cafeteria-system` folder:

```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i database\setup.sql
setx CAFETERIA_SQL_CONNECTION_STRING "Server=(localdb)\MSSQLLocalDB;Database=cafeteria_db;Integrated Security=True;TrustServerCertificate=True"
```

Restart Visual Studio after `setx`. In SSMS, connect to `(localdb)\MSSQLLocalDB` instead of `.\SQLEXPRESS`.

## Folder layout

```
database/
  setup.sql            SQL Server tables and sample menu
  seed-mongo.js        MongoDB sample suggestions
src/CafeteriaSystem/
  MainForm.cs          top bar navigation and Exit (FR-014)
  Views/
    DashboardView.cs   totals, items per category, newest 5 (FR-009 to FR-013)
    MenuView.cs        menu add/view/update/delete and validation (FR-001 to FR-004)
    SuggestionsView.cs suggestion add/view/update/delete and validation (FR-005 to FR-008)
  Database/
    SqlDatabase.cs     ADO.NET: SQL Server queries
    MongoDatabase.cs   MongoDB driver: collection operations
  Models/
    MenuModels.cs      MenuItem, Category, CategoryCount
    SuggestionModels.cs  Suggestion document and its optional nested details
docs/
  requirements.md      FR-001 to FR-014 and the planned tests
  Cafeteria_Menu_Diner_Suggestions_Project.docx   the project document to submit (24 test cases)
```

## Working together without breaking each other's work

1. **Pull before you start:** `git pull`.
2. **One person per screen at a time.** Two people editing the same `*.Designer.cs` file (by dragging controls in the designer) causes merge conflicts that are painful to fix.
3. **Commit small and often**, with a message saying what you did: `git add .` then `git commit -m "Add menu item Add button"` then `git push`.
4. **Test results are recorded only after a test is actually run.** A test not run yet stays `Not Executed`. Never copy the instructor sample's `Pass` results.
