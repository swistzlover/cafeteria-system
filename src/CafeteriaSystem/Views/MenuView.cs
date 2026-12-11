using System.Globalization;
using CafeteriaSystem.Database;
using CafeteriaSystem.Models;

namespace CafeteriaSystem.Views;

// Menu Catalog screen (FR-001 to FR-004). Stores data in SQL Server through ADO.NET.
public partial class MenuView : UserControl
{
    // The menu item clicked in the grid. Update and Delete act on this item only.
    private MenuItem? selected;

    public MenuView()
    {
        InitializeComponent();
        Theme.Primary(btnAdd);
        Theme.Secondary(btnUpdate);
        Theme.Destructive(btnDelete);
        Theme.Secondary(btnClear);
        Theme.Secondary(btnView);
        Theme.Grid(dgvMenuItems);
    }

    private void MenuView_Load(object sender, EventArgs e)
    {
        LoadCategories();
        LoadMenuItems();
    }

    // FR-001
    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!TryReadFields(out var name, out var price, out var categoryId))
            return;
        RunWrite(() => SqlDatabase.AddMenuItem(name, price, categoryId), $"Added \"{name}\".");
    }

    // FR-002
    private void btnView_Click(object sender, EventArgs e) => LoadMenuItems();

    // FR-003
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selected is null)
        {
            ShowError("Select a menu item in the list first.");
            return;
        }
        if (!TryReadFields(out var name, out var price, out var categoryId))
            return;
        var id = selected.MenuItemId;
        RunWrite(() => SqlDatabase.UpdateMenuItem(id, name, price, categoryId), $"Updated menu item ID {id}.");
    }

    // FR-004
    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selected is null)
        {
            ShowError("Select a menu item in the list first.");
            return;
        }
        var answer = MessageBox.Show($"Delete \"{selected.Name}\" (ID {selected.MenuItemId})?\nThis cannot be undone.",
            "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes)
        {
            ShowInfo("Delete cancelled. Nothing was changed.");
            return;
        }
        var item = selected;
        RunWrite(() => SqlDatabase.DeleteMenuItem(item.MenuItemId), $"Deleted \"{item.Name}\".");
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        ShowInfo("Form cleared.");
    }

    // Clicking a row fills the fields and remembers which item Update and Delete act on.
    private void dgvMenuItems_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvMenuItems.Rows[e.RowIndex].DataBoundItem is not MenuItem item)
            return;
        selected = item;
        txtName.Text = item.Name;
        txtPrice.Text = item.Price.ToString("0.00", CultureInfo.InvariantCulture);
        cboCategory.SelectedItem = cboCategory.Items.Cast<Category>().FirstOrDefault(c => c.CategoryId == item.CategoryId);
        ShowInfo($"Selected ID {item.MenuItemId}. Edit and click Update, or click Delete.");
    }

    private void dgvMenuItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        dgvMenuItems.ClearSelection();
        Theme.DigitsColumn(dgvMenuItems, "MenuItemId");
        Theme.DigitsColumn(dgvMenuItems, "Price", "N2");
        Theme.FitToContent(dgvMenuItems, "MenuItemId", "Price");
    }

    // Runs one write, then reloads the grid so it shows what is really stored.
    // write returns the number of rows changed: 1 means success, 0 means the row was already gone.
    private void RunWrite(Func<int> write, string successMessage)
    {
        int rows;
        try
        {
            rows = write();
        }
        catch (Exception ex)
        {
            ShowError("Nothing was saved. SQL Server error: " + ex.Message);
            return;
        }

        if (rows != 1)
        {
            LoadMenuItems();
            ShowError("That menu item no longer exists. The list was reloaded.");
            return;
        }

        ClearFields();
        if (LoadMenuItems())
            ShowInfo(successMessage);
        else
            ShowError(successMessage + " But the list could not be reloaded. Click View to try again.");
    }

    private bool LoadMenuItems()
    {
        try
        {
            var items = SqlDatabase.GetMenuItems();
            dgvMenuItems.DataSource = items;
            ShowInfo(items.Count == 0 ? "No menu items yet." : $"{items.Count} menu items loaded.");
            return true;
        }
        catch (Exception ex)
        {
            // Clear the grid so old rows are not mistaken for current data.
            dgvMenuItems.DataSource = null;
            ShowError("Could not load menu items. SQL Server error: " + ex.Message);
            return false;
        }
    }

    private void LoadCategories()
    {
        try
        {
            // Items are added directly instead of through DataSource: a data-bound ComboBox
            // jumps back to its first item when cleared, which would hide a missing category.
            cboCategory.Items.Clear();
            cboCategory.Items.AddRange(SqlDatabase.GetCategories().ToArray());
            cboCategory.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            ShowError("Could not load categories. SQL Server error: " + ex.Message);
        }
    }

    // Validation for Add and Update (FR-001, FR-003). Shows a message and returns false on the first problem.
    private bool TryReadFields(out string name, out decimal price, out int categoryId)
    {
        name = txtName.Text.Trim();
        categoryId = 0;

        if (name.Length is < 1 or > 100)
        {
            price = 0;
            return Invalid(txtName, "Name is required and must be 1 to 100 characters.");
        }

        if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out price)
            || price < 0.01m || price > 9999.99m || decimal.Round(price, 2) != price)
            return Invalid(txtPrice, "Price must be a number from 0.01 to 9,999.99 with at most 2 decimals.");

        if (cboCategory.SelectedItem is not Category category)
            return Invalid(cboCategory, "Choose a category.");

        categoryId = category.CategoryId;
        return true;
    }

    private bool Invalid(Control field, string message)
    {
        ShowError(message);
        field.Focus();
        return false;
    }

    private void ClearFields()
    {
        selected = null;
        txtName.Clear();
        txtPrice.Clear();
        cboCategory.SelectedIndex = -1;
        dgvMenuItems.ClearSelection();
    }

    private void ShowInfo(string message)
    {
        lblStatus.ForeColor = Theme.Muted;
        lblStatus.Text = message;
    }

    private void ShowError(string message)
    {
        lblStatus.ForeColor = Theme.Danger;
        lblStatus.Text = message;
    }
}
