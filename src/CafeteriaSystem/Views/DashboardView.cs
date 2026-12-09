using CafeteriaSystem.Database;

namespace CafeteriaSystem.Views;

// Dashboard screen. Reads from both databases and never writes.
// For now it only runs a setup check, so each groupmate can confirm that
// SQL Server and MongoDB are installed and the setup scripts were run.
// To build here: menu item total, suggestion total, items per category, newest 5 suggestions.
public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
    }

    private async void DashboardView_Load(object sender, EventArgs e) => await CheckSetupAsync();

    private async void btnCheckSetup_Click(object sender, EventArgs e) => await CheckSetupAsync();

    private async Task CheckSetupAsync()
    {
        btnCheckSetup.Enabled = false;
        lblSqlStatus.Text = "SQL Server: checking...";
        lblMongoStatus.Text = "MongoDB: checking...";

        // Run both checks off the UI thread so the window does not freeze while waiting.
        var sqlCheck = Task.Run(SqlDatabase.CheckSetup);
        var mongoCheck = Task.Run(MongoDatabase.CheckSetup);

        lblSqlStatus.Text = "SQL Server: " + await sqlCheck;
        lblMongoStatus.Text = "MongoDB: " + await mongoCheck;
        btnCheckSetup.Enabled = true;
    }
}
