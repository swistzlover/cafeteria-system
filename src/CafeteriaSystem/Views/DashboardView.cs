using CafeteriaSystem.Database;

namespace CafeteriaSystem.Views;

// Dashboard screen (FR-009 to FR-013). Reads from both databases and never writes.
public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
    }

    private async void DashboardView_Load(object sender, EventArgs e) => await RefreshDataAsync();

    private async void btnRefresh_Click(object sender, EventArgs e) => await RefreshDataAsync();

    // FR-013. Called on first load, by the Refresh button, and by MainForm each time the
    // Dashboard is opened from the sidebar. The two databases are read separately, so if
    // one fails the other still shows its data.
    public async Task RefreshDataAsync()
    {
        btnRefresh.Enabled = false;
        lblStatus.ForeColor = Color.DimGray;
        lblStatus.Text = "Loading...";

        // Both reads run off the UI thread, at the same time, so the window does not freeze.
        var sqlRead = Task.Run(() => (Total: SqlDatabase.CountMenuItems(), PerCategory: SqlDatabase.GetCategoryCounts()));
        var mongoRead = Task.Run(() => (Total: MongoDatabase.CountSuggestions(), Newest: MongoDatabase.GetNewestSuggestions(5)));
        var errors = new List<string>();

        try
        {
            var sql = await sqlRead;
            lblMenuTotal.Text = $"Menu items: {sql.Total}";
            dgvCategories.DataSource = sql.PerCategory;
        }
        catch (Exception ex)
        {
            // "Unavailable", not 0, so a broken connection is never mistaken for an empty table.
            lblMenuTotal.Text = "Menu items: Unavailable";
            dgvCategories.DataSource = null;
            errors.Add("SQL Server: " + ex.Message);
        }

        try
        {
            var mongo = await mongoRead;
            lblSuggestionTotal.Text = $"Suggestions: {mongo.Total}";
            dgvNewest.DataSource = mongo.Newest.Select(s => s.ToRow()).ToList();
        }
        catch (Exception ex)
        {
            lblSuggestionTotal.Text = "Suggestions: Unavailable";
            dgvNewest.DataSource = null;
            errors.Add("MongoDB: " + ex.Message);
        }

        if (errors.Count == 0)
        {
            lblStatus.Text = $"Updated at {DateTime.Now:HH:mm:ss}.";
        }
        else
        {
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Text = string.Join("   |   ", errors);
        }
        btnRefresh.Enabled = true;
    }

    // The preview only needs subject, message, rating and date.
    private void dgvNewest_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (var name in new[] { "Id", "Tags", "MealTime" })
            if (dgvNewest.Columns[name] is { } column)
                column.Visible = false;
        dgvNewest.ClearSelection();
    }

    private void dgvCategories_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e) =>
        dgvCategories.ClearSelection();
}
