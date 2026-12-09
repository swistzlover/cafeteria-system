using System.ComponentModel;

namespace CafeteriaSystem.Models;

// One row of dbo.MenuItems, joined with its category name for display.
// CategoryId is hidden in the grid but kept so the category dropdown can be set on selection.
public record MenuItem(
    [property: DisplayName("ID")] int MenuItemId,
    string Name,
    [property: DisplayName("Price (PHP)")] decimal Price,
    [property: Browsable(false)] int CategoryId,
    string Category);

// One row of dbo.Categories, used to fill the category dropdown.
public record Category(int CategoryId, string Name)
{
    public override string ToString() => Name;
}

// One line of the dashboard's "items per category" table.
public record CategoryCount(string Category, [property: DisplayName("Menu items")] int Items);
