# Functional Requirements

Source for section 3 of the project document (Application Development). Every requirement here is built, tested, and listed in the traceability table. Status: approved by Aaron 2026-12-09, and built.

Scope is deliberately small: full add, view, update and delete on both databases, validation, a dashboard, and navigation. The instructor sample's extras (bulk add, bulk delete, arrow buttons, embedded replies) are not in scope.

## Data

**SQL Server, database `cafeteria_db`**

| Table | Columns |
|---|---|
| `Categories` | `CategoryId` INT identity, primary key. `Name` NVARCHAR(50), required, unique |
| `MenuItems` | `MenuItemId` INT identity, primary key. `Name` NVARCHAR(100), required. `Price` DECIMAL(8,2), required, above 0. `CategoryId` INT, required, foreign key to `Categories` |

Categories are fixed sample data (Rice Meals, Drinks, Snacks, Desserts) loaded by `database/setup.sql`. The app does not add or edit categories.

**MongoDB, database `cafeteria_db`, collection `suggestions`**

| Field | Type | Required |
|---|---|---|
| `_id` | ObjectId, created by MongoDB | yes |
| `subject` | string | yes |
| `message` | string | yes |
| `details` | nested document, stored only when at least one of its fields is given | no |
| `details.rating` | integer 1 to 5 | no |
| `details.tags` | array of strings | no |
| `details.mealTime` | string: breakfast, lunch, afternoon or dinner | no |
| `createdAt` | date (UTC), set by the app when added | yes |

The two databases are independent. A suggestion does not reference a menu item.

## Requirements

| ID | Module / requirement | Acceptance criteria |
|---|---|---|
| FR-001 | Menu Catalog: add a menu item with valid information. | Name is trimmed and must be 1 to 100 characters. Price must be a number from 0.01 to 9,999.99 with at most 2 decimal places. A category must be chosen from the list. A valid item is stored once in `MenuItems` with a new `MenuItemId` and appears in the grid after it reloads. Invalid input shows a message naming the field and writes nothing. |
| FR-002 | Menu Catalog: view menu items. | The grid lists every stored item with its ID, name, price (2 decimals) and category name, ordered by ID. An empty table shows an empty grid and a "No menu items yet" message. A failed read shows an error message, not an empty grid. |
| FR-003 | Menu Catalog: update the selected menu item. | Clicking a grid row fills the fields. Update requires a selected item and applies the FR-001 validation. Only the selected row changes, and its `MenuItemId` stays the same. No selection or invalid input writes nothing. |
| FR-004 | Menu Catalog: delete the selected menu item after confirmation. | Delete requires a selected item. A Yes/No confirmation names the item. Yes removes that row only and reloads the grid. No, or no selection, writes nothing. |
| FR-005 | Diner Suggestions: add a suggestion with valid information. | Subject (1 to 100 characters) and Message (1 to 500 characters) are trimmed and required. Rating (1 to 5), Tags (comma-separated) and Meal time are optional. Optional values that are given are stored inside a nested `details` document. When none is given, the document has no `details` field at all. A valid suggestion is stored once with a new ObjectId and `createdAt`, and appears after the grid reloads. Invalid input shows a message naming the field and writes nothing. |
| FR-006 | Diner Suggestions: view suggestions. | The grid lists every stored suggestion with its ObjectId, subject, message, rating, tags, meal time and date, newest first. Missing optional fields show as blank. An empty collection and a failed read show different messages. |
| FR-007 | Diner Suggestions: update the selected suggestion. | Clicking a grid row fills the fields. Update requires a selection and applies the FR-005 validation. Only the document with that full ObjectId changes. Clearing all optional fields removes `details`. No selection or invalid input writes nothing. |
| FR-008 | Diner Suggestions: delete the selected suggestion after confirmation. | Delete requires a selection. A Yes/No confirmation names the subject. Yes removes the document with that ObjectId only and reloads the grid. No, or no selection, writes nothing. |
| FR-009 | Dashboard: show the total number of menu items from SQL Server. | The number matches `SELECT COUNT(*) FROM MenuItems`. An empty table shows 0. A failed connection shows "Unavailable", not 0. |
| FR-010 | Dashboard: show the total number of suggestions from MongoDB. | The number matches `countDocuments({})`, not the number of preview rows. An empty collection shows 0. A failed connection shows "Unavailable", not 0. |
| FR-011 | Dashboard: show the number of menu items in each category. | Every category is listed, including one with 0 items (Desserts in the sample data). Counts match a `LEFT JOIN ... GROUP BY` query. |
| FR-012 | Dashboard: show the 5 newest suggestions. | Shows at most 5 suggestions (fewer if fewer exist), newest first by `createdAt`, read-only. The limit is applied in the database query. |
| FR-013 | Dashboard: refresh the information. | The Refresh button re-reads both databases. Opening the Dashboard from the top bar also re-reads them, so changes made in the other screens appear. If one database fails, the other still shows its data. |
| FR-014 | Navigation: move between screens and exit. | The Dashboard opens first. The top bar shows one screen at a time and highlights the active tab. Text typed in a screen is kept when switching away and back. Exit, or the window's X button, asks for confirmation. No keeps the app open, Yes closes it. |

## Planned tests (23)

Titles only. Full steps, inputs and expected results go in section 7 of the project document. Status stays "Not Executed" until a test is actually run.

| Test | Requirement | What it checks |
|---|---|---|
| TC-001 | FR-001 | Add a valid menu item |
| TC-002 | FR-002 | View menu items, grid matches SQL Server |
| TC-003 | FR-003 | Update the selected menu item |
| TC-004 | FR-004 | Delete a menu item, confirm Yes |
| TC-005 | FR-001 | Reject a blank name and a missing category |
| TC-006 | FR-001 | Reject an invalid price (text, 0, negative, 3 decimals) |
| TC-007 | FR-003 | Reject an invalid update; stored row unchanged |
| TC-008 | FR-004 | Delete with nothing selected writes nothing |
| TC-009 | FR-004 | Cancel a delete (No); row kept |
| TC-010 | FR-005 | Add a suggestion with rating, tags and meal time |
| TC-011 | FR-005 | Add a suggestion with no optional fields; no `details` stored |
| TC-012 | FR-006 | View suggestions, grid matches MongoDB |
| TC-013 | FR-007 | Update the selected suggestion; same ObjectId |
| TC-014 | FR-008 | Delete a suggestion, confirm Yes |
| TC-015 | FR-005 | Reject a blank subject and a blank message |
| TC-016 | FR-008 | Delete with nothing selected writes nothing |
| TC-017 | FR-008 | Cancel a delete (No); document kept |
| TC-018 | FR-009 | Menu total matches SQL count |
| TC-019 | FR-010 | Suggestion total matches MongoDB count |
| TC-020 | FR-011 | Items per category, Desserts shows 0 |
| TC-021 | FR-012 | Preview shows only the newest 5 |
| TC-022 | FR-013 | Dashboard updates after adding and deleting in other screens |
| TC-023 | FR-014 | Navigate all screens, keep typed text, Exit No then Yes |
