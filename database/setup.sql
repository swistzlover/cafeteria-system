-- Creates the cafeteria_db database with sample menu data.
--
-- WARNING: this is a RESET script. Running it again deletes every menu item and
-- category in cafeteria_db and puts the sample data back. Use it to give every
-- groupmate the same starting data, and to reset before running tests.
--
-- Run it in SSMS (open the file, press Execute), or from a terminal:
--   sqlcmd -S .\SQLEXPRESS -E -i database\setup.sql

IF DB_ID('cafeteria_db') IS NULL
    CREATE DATABASE cafeteria_db;
GO

USE cafeteria_db;
GO

DROP TABLE IF EXISTS dbo.MenuItems;
DROP TABLE IF EXISTS dbo.Categories;
GO

CREATE TABLE dbo.Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.MenuItems (
    MenuItemId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL,
    Price      DECIMAL(8,2)  NOT NULL CHECK (Price >= 0),
    CategoryId INT           NOT NULL REFERENCES dbo.Categories(CategoryId)
);
GO

-- Desserts has no items on purpose, so the dashboard can be tested with a zero count.
INSERT INTO dbo.Categories (Name) VALUES
    (N'Rice Meals'), (N'Drinks'), (N'Snacks'), (N'Desserts');

INSERT INTO dbo.MenuItems (Name, Price, CategoryId)
SELECT item.Name, item.Price, c.CategoryId
FROM (VALUES
    (N'Chicken Adobo with Rice', 85.00, N'Rice Meals'),
    (N'Pork Sisig with Rice',    95.00, N'Rice Meals'),
    (N'Beef Tapa with Rice',     90.00, N'Rice Meals'),
    (N'Iced Tea',                25.00, N'Drinks'),
    (N'Bottled Water',           20.00, N'Drinks'),
    (N'Hot Coffee',              30.00, N'Drinks'),
    (N'Banana Cue',              20.00, N'Snacks'),
    (N'Siopao',                  35.00, N'Snacks')
) AS item (Name, Price, Category)
JOIN dbo.Categories AS c ON c.Name = item.Category;
GO

-- Check: should list 8 items.
SELECT m.MenuItemId, m.Name, m.Price, c.Name AS Category
FROM dbo.MenuItems AS m
JOIN dbo.Categories AS c ON c.CategoryId = m.CategoryId
ORDER BY m.MenuItemId;
