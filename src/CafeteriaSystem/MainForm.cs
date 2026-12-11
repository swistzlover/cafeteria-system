using CafeteriaSystem.Views;

namespace CafeteriaSystem;

// The main window: a top bar with one tab per screen, and one screen (view) at a time below it.
public partial class MainForm : Form
{
    private static readonly Color TabText = Color.FromArgb(200, 208, 220);
    private static readonly Color TabHover = Color.FromArgb(44, 54, 70);

    // Each screen is created once and reused, so text typed into a screen
    // is still there when you come back to it.
    private readonly DashboardView dashboardView = new();
    private readonly MenuView menuView = new();
    private readonly SuggestionsView suggestionsView = new();

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e) => ShowView(dashboardView, btnDashboard);

    // FR-013: opening the Dashboard re-reads both databases, so changes made in the other screens show up.
    private async void btnDashboard_Click(object sender, EventArgs e)
    {
        ShowView(dashboardView, btnDashboard);
        await dashboardView.RefreshDataAsync();
    }

    private void btnMenu_Click(object sender, EventArgs e) => ShowView(menuView, btnMenu);

    private void btnSuggestions_Click(object sender, EventArgs e) => ShowView(suggestionsView, btnSuggestions);

    private void btnExit_Click(object sender, EventArgs e) => Close();

    // Runs for both the Exit button and the window's X button.
    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        var answer = MessageBox.Show("Exit the Cafeteria System?", "Exit",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer == DialogResult.No)
            e.Cancel = true;
    }

    private void ShowView(UserControl view, Button activeButton)
    {
        if (!pnlContent.Controls.Contains(view))
        {
            pnlContent.Controls.Clear();
            view.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(view);
        }

        // The active tab is drawn as a mustard tag; the others stay plain text on the dark bar.
        foreach (var button in new[] { btnDashboard, btnMenu, btnSuggestions })
        {
            var active = button == activeButton;
            button.BackColor = active ? Theme.Mustard : Theme.Board;
            button.ForeColor = active ? Theme.Ink : TabText;
            // Border drawn in the fill color: a flat button outlines itself once it has been clicked.
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = button.BackColor;
            button.FlatAppearance.MouseOverBackColor = active ? Theme.Mustard : TabHover;
            button.FlatAppearance.MouseDownBackColor = active ? Theme.Mustard : TabHover;
            button.Cursor = active ? Cursors.Default : Cursors.Hand;
        }
    }
}
