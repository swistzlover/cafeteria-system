using CafeteriaSystem.Database;

namespace CafeteriaSystem.Views;

// Dashboard screen (FR-009 to FR-013). Reads from both databases and never writes.
public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        Theme.Secondary(btnRefresh);
        Theme.Grid(dgvNewest);
        Theme.Grid(dgvCategories);

        // The two count tiles split the width of the card below them, at any window size.
        pnlNewest.SizeChanged += (_, _) =>
        {
            var width = (pnlNewest.Width - 20) / 2;
            pnlMenuTile.Width = width;
            pnlSuggestionTile.Left = pnlMenuTile.Right + 20;
            pnlSuggestionTile.Width = pnlNewest.Right - pnlSuggestionTile.Left;
        };
    }

    private async void DashboardView_Load(object sender, EventArgs e) => await RefreshDataAsync();

    private async void btnRefresh_Click(object sender, EventArgs e) => await RefreshDataAsync();

    // FR-013. Called on first load, by the Refresh button, and by MainForm each time the
    // Dashboard is opened from the top bar. The two databases are read separately, so if
    // one fails the other still shows its data.
    public async Task RefreshDataAsync()
    {
        btnRefresh.Enabled = false;
        lblStatus.ForeColor = Theme.Muted;
        lblStatus.Text = "Loading...";

        // Both reads run off the UI thread, at the same time, so the window does not freeze.
        var sqlRead = Task.Run(() => (Total: SqlDatabase.CountMenuItems(), PerCategory: SqlDatabase.GetCategoryCounts()));
        var mongoRead = Task.Run(() => (Total: MongoDatabase.CountSuggestions(), Newest: MongoDatabase.GetNewestSuggestions(5)));
        var errors = new List<string>();

        try
        {
            var sql = await sqlRead;
            ShowTotal(lblMenuTotal, sql.Total);
            dgvCategories.DataSource = sql.PerCategory;
        }
        catch (Exception ex)
        {
            ShowTotal(lblMenuTotal, null);
            dgvCategories.DataSource = null;
            errors.Add("SQL Server: " + ex.Message);
        }

        try
        {
            var mongo = await mongoRead;
            ShowTotal(lblSuggestionTotal, mongo.Total);
            dgvNewest.DataSource = mongo.Newest.Select(s => s.ToRow()).ToList();
        }
        catch (Exception ex)
        {
            ShowTotal(lblSuggestionTotal, null);
            dgvNewest.DataSource = null;
            errors.Add("MongoDB: " + ex.Message);
        }

        if (errors.Count == 0)
        {
            lblStatus.Text = $"Updated at {DateTime.Now:HH:mm:ss}.";
        }
        else
        {
            lblStatus.ForeColor = Theme.Danger;
            lblStatus.Text = string.Join("   |   ", errors);
        }
        btnRefresh.Enabled = true;
    }

    // Each tile's caption says what is counted ("Menu items", "Suggestions"); the big label shows the number.
    // null means the database could not be read: "Unavailable" in red, never 0, so a broken
    // connection is never mistaken for an empty table.
    private static void ShowTotal(Label total, long? count)
    {
        total.Text = count?.ToString() ?? "Unavailable";
        total.ForeColor = count is null ? Theme.Danger : Theme.Ink;
    }

    // The preview only needs subject, message, rating and date.
    private void dgvNewest_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (var name in new[] { "Id", "Tags", "MealTime" })
            if (dgvNewest.Columns[name] is { } column)
                column.Visible = false;
        Theme.FitToContent(dgvNewest, "Rating", "Added");
        dgvNewest.ClearSelection();
    }

    private void dgvCategories_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        Theme.DigitsColumn(dgvCategories, "Items");
        dgvCategories.ClearSelection();
    }
}
