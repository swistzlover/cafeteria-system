using CafeteriaSystem.Database;
using CafeteriaSystem.Models;

namespace CafeteriaSystem.Views;

// Diner Suggestions screen (FR-005 to FR-008). Stores data in MongoDB.
public partial class SuggestionsView : UserControl
{
    // The documents shown in the grid, and the one clicked. Update and Delete act on its ObjectId only.
    private List<Suggestion> loaded = [];
    private Suggestion? selected;

    public SuggestionsView()
    {
        InitializeComponent();
        Theme.Primary(btnAdd);
        Theme.Secondary(btnUpdate);
        Theme.Destructive(btnDelete);
        Theme.Secondary(btnClear);
        Theme.Secondary(btnView);
        Theme.Grid(dgvSuggestions);
    }

    private void SuggestionsView_Load(object sender, EventArgs e)
    {
        ClearFields();
        LoadSuggestions();
    }

    // FR-005
    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!TryReadFields(out var subject, out var message, out var details))
            return;
        var suggestion = new Suggestion
        {
            Subject = subject,
            Message = message,
            Details = details,
            CreatedAt = DateTime.UtcNow
        };
        RunWrite(() =>
        {
            MongoDatabase.AddSuggestion(suggestion);
            return true;
        }, $"Added \"{subject}\".");
    }

    // FR-006
    private void btnView_Click(object sender, EventArgs e) => LoadSuggestions();

    // FR-007
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selected is null)
        {
            ShowError("Select a suggestion in the list first.");
            return;
        }
        if (!TryReadFields(out var subject, out var message, out var details))
            return;
        var id = selected.Id;
        RunWrite(() => MongoDatabase.UpdateSuggestion(id, subject, message, details), $"Updated suggestion {id}.");
    }

    // FR-008
    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selected is null)
        {
            ShowError("Select a suggestion in the list first.");
            return;
        }
        var answer = MessageBox.Show($"Delete the suggestion \"{selected.Subject}\"?\nThis cannot be undone.",
            "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes)
        {
            ShowInfo("Delete cancelled. Nothing was changed.");
            return;
        }
        var item = selected;
        RunWrite(() => MongoDatabase.DeleteSuggestion(item.Id), $"Deleted \"{item.Subject}\".");
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        ShowInfo("Form cleared.");
    }

    // Clicking a row fills the fields and remembers which document Update and Delete act on.
    private void dgvSuggestions_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvSuggestions.Rows[e.RowIndex].DataBoundItem is not SuggestionRow row)
            return;
        selected = loaded.FirstOrDefault(s => s.Id.ToString() == row.Id);
        if (selected is null)
            return;

        txtSubject.Text = selected.Subject;
        txtMessage.Text = selected.Message;
        cboRating.SelectedIndex = selected.Details?.Rating ?? 0;
        txtTags.Text = selected.Details?.Tags is { } tags ? string.Join(", ", tags) : "";
        cboMealTime.SelectedIndex = Math.Max(0, cboMealTime.Items.IndexOf(selected.Details?.MealTime ?? ""));
        ShowInfo($"Selected {selected.Id}. Edit and click Update, or click Delete.");
    }

    private void dgvSuggestions_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        Theme.DigitsColumn(dgvSuggestions, "Id");
        Theme.FitToContent(dgvSuggestions, "Id", "Rating", "MealTime", "Added");
        dgvSuggestions.ClearSelection();
    }

    // Runs one write, then reloads the grid so it shows what is really stored.
    // write returns true on success, false if the document was already gone.
    private void RunWrite(Func<bool> write, string successMessage)
    {
        bool found;
        try
        {
            found = write();
        }
        catch (Exception ex)
        {
            ShowError("Nothing was saved. MongoDB error: " + ex.Message);
            return;
        }

        if (!found)
        {
            LoadSuggestions();
            ShowError("That suggestion no longer exists. The list was reloaded.");
            return;
        }

        ClearFields();
        if (LoadSuggestions())
            ShowInfo(successMessage);
        else
            ShowError(successMessage + " But the list could not be reloaded. Click View to try again.");
    }

    private bool LoadSuggestions()
    {
        try
        {
            loaded = MongoDatabase.GetSuggestions();
            dgvSuggestions.DataSource = loaded.Select(s => s.ToRow()).ToList();
            ShowInfo(loaded.Count == 0 ? "No suggestions yet." : $"{loaded.Count} suggestions loaded.");
            return true;
        }
        catch (Exception ex)
        {
            // Clear the grid so old rows are not mistaken for current data.
            loaded = [];
            dgvSuggestions.DataSource = null;
            ShowError("Could not load suggestions. MongoDB error: " + ex.Message);
            return false;
        }
    }

    // Validation for Add and Update (FR-005, FR-007). Shows a message and returns false on the first problem.
    // Optional values go into a nested details document; if none is given, details stays null
    // and the document is saved without a details field.
    private bool TryReadFields(out string subject, out string message, out SuggestionDetails? details)
    {
        subject = txtSubject.Text.Trim();
        message = txtMessage.Text.Trim();
        details = null;

        if (subject.Length is < 1 or > 100)
            return Invalid(txtSubject, "Subject is required and must be 1 to 100 characters.");
        if (message.Length is < 1 or > 500)
            return Invalid(txtMessage, "Message is required and must be 1 to 500 characters.");

        int? rating = cboRating.SelectedIndex > 0 ? cboRating.SelectedIndex : null;
        var tags = txtTags.Text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        string? mealTime = cboMealTime.SelectedIndex > 0 ? cboMealTime.Text : null;

        if (rating is not null || tags.Count > 0 || mealTime is not null)
            details = new SuggestionDetails { Rating = rating, Tags = tags.Count > 0 ? tags : null, MealTime = mealTime };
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
        txtSubject.Clear();
        txtMessage.Clear();
        cboRating.SelectedIndex = 0;
        txtTags.Clear();
        cboMealTime.SelectedIndex = 0;
        dgvSuggestions.ClearSelection();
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
