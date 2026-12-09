# Cafeteria Menu and Diner Suggestions

Final project for Event-Driven Programming, Application Development, and Advanced Database.

A Windows Forms app with three screens:

| Screen | Database | Subject it is graded in |
|---|---|---|
| Menu Catalog | SQL Server (`cafeteria_db`, tables `Categories` and `MenuItems`) through ADO.NET | Event-Driven Programming |
| Diner Suggestions | MongoDB (`cafeteria_db`, collection `suggestions`) | Advanced Database |
| Dashboard | Reads from both, never writes | Both |

The two databases are separate on purpose. They never sync, and a suggestion does not point to a menu item.

## 1. Install (once per PC, takes 1 to 2 hours, do it before the group meets)

All free.

1. **Visual Studio 2022 or 2026 Community**, with the **.NET desktop development** workload ticked. <https://visualstudio.microsoft.com/downloads/>
2. **SQL Server 2022 Express**, choose **Basic** install. Keep the instance name `SQLEXPRESS`. <https://www.microsoft.com/en-us/sql-server/sql-server-downloads>
3. **SQL Server Management Studio (SSMS)**, to look at tables and run `setup.sql`. <https://aka.ms/ssmsfullsetup>
4. **MongoDB Community Server**, keep "Install MongoD as a Service" ticked, and tick "Install MongoDB Compass". <https://www.mongodb.com/try/download/community>
5. **Git**. <https://git-scm.com/download/win>

## 2. Get the code

```powershell
git clone <repo URL>
cd cafeteria-system
```

## 3. Create the databases (once per PC, and again whenever you want to reset the data)

Both scripts are **reset scripts**: running them again wipes that database's data and puts the samples back.

- **SQL Server:** open `database/setup.sql` in SSMS (connect to `.\SQLEXPRESS` with Windows Authentication) and press Execute. It should list 8 menu items.
- **MongoDB:** open Compass, connect to `mongodb://localhost:27017`, open the `_MONGOSH` tab at the bottom, paste all of `database/seed-mongo.js`, press Enter. It should print `suggestions in cafeteria_db: 6`.

## 4. Run

Open `CafeteriaSystem.sln` in Visual Studio and press F5.

The Dashboard opens first. With fresh sample data, your PC is ready when it shows:

```
Menu items: 8
Suggestions: 6
```

If a total says `Unavailable`, the red line at the bottom of the Dashboard says why. Common causes:

- `SQL Server: ... network-related` means SQL Server Express is not installed or its instance is not named `SQLEXPRESS`. See "Different server name" below.
- `Invalid object name 'dbo.MenuItems'` means `setup.sql` was not run yet.
- `MongoDB: ... timeout` means the MongoDB service is not running.
- `Suggestions: 0` (not Unavailable) means MongoDB works but `seed-mongo.js` was not run yet.

### Different server name

Do not edit the connection string in the code, because that breaks it for everyone else. Set an environment variable on your own PC instead, then restart Visual Studio:

```powershell
setx CAFETERIA_SQL_CONNECTION_STRING "Server=YOURPC\YOURINSTANCE;Database=cafeteria_db;Integrated Security=True;TrustServerCertificate=True"
setx CAFETERIA_MONGO_URI "mongodb://localhost:27017"
```

Never put a password in the code or in this repo.

### If SQL Server Express will not install: use LocalDB

SQL Server Express setup can fail with error 1706 ("Microsoft ODBC Driver 17 for SQL Server cannot be found") on a PC that already has a newer ODBC Driver 17. LocalDB is a small SQL Server that comes with Visual Studio and works with this app unchanged. Check for it with `sqllocaldb info`; if it lists `MSSQLLocalDB`:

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
  MainForm.cs          sidebar navigation and Exit (FR-014)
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
  requirements.md      FR-001 to FR-014 and the 23 planned tests
```

## Working together without breaking each other's work

1. **Pull before you start:** `git pull`.
2. **One person per screen at a time.** Two people editing the same `*.Designer.cs` file (by dragging controls in the designer) causes merge conflicts that are painful to fix.
3. **Commit small and often**, with a message saying what you did: `git add .` then `git commit -m "Add menu item Add button"` then `git push`.
4. **Test results are recorded only after a test is actually run.** A test not run yet stays `Not Executed`. Never copy the instructor sample's `Pass` results.
