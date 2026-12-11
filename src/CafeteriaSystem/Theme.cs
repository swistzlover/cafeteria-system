namespace CafeteriaSystem;

// One place for the app's colors, fonts and control styles, so every screen looks the same.
// The look borrows from a school canteen: a dark menu board across the top, a mustard
// price-tag color for the main action, and receipt-style digits for IDs, prices and counts.
public static class Theme
{
    public static readonly Color Board = Color.FromArgb(28, 36, 48);       // top bar
    public static readonly Color Canvas = Color.FromArgb(236, 239, 243);   // window background
    public static readonly Color Surface = Color.White;                    // cards
    public static readonly Color Line = Color.FromArgb(214, 219, 227);     // borders and grid lines
    public static readonly Color Ink = Color.FromArgb(28, 36, 48);         // main text
    public static readonly Color Muted = Color.FromArgb(95, 107, 122);     // secondary text
    public static readonly Color Mustard = Color.FromArgb(242, 183, 5);    // main action, active tab
    public static readonly Color MustardDark = Color.FromArgb(217, 162, 0);
    public static readonly Color Highlight = Color.FromArgb(255, 243, 196); // selected grid row
    public static readonly Color Danger = Color.FromArgb(176, 42, 31);

    public static readonly Font Display = new("Bahnschrift SemiBold", 22F);
    public static readonly Font Heading = new("Bahnschrift SemiBold", 12F);
    public static readonly Font Label = new("Segoe UI Semibold", 9F);
    public static readonly Font Digits = new("Consolas", 10F);

    // Main action on a screen (Add).
    public static void Primary(Button b) => Style(b, Mustard, Ink, Mustard, MustardDark);

    // Ordinary actions (View, Update, Clear, Refresh).
    public static void Secondary(Button b) => Style(b, Surface, Ink, Line, Canvas);

    // Delete: same shape as Secondary, red text so it is never clicked by habit.
    public static void Destructive(Button b) => Style(b, Surface, Danger, Color.FromArgb(230, 190, 185), Color.FromArgb(252, 238, 236));

    private static void Style(Button b, Color back, Color fore, Color border, Color hover)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.BackColor = back;
        b.ForeColor = fore;
        b.FlatAppearance.BorderColor = border;
        b.FlatAppearance.MouseOverBackColor = hover;
        b.FlatAppearance.MouseDownBackColor = hover;
        b.Font = Label;
        b.Cursor = Cursors.Hand;
        b.UseVisualStyleBackColor = false;
    }

    public static void Grid(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Surface;
        g.EnableHeadersVisualStyles = false;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Line;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 34;
        g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Canvas,
            ForeColor = Muted,
            SelectionBackColor = Canvas,
            SelectionForeColor = Muted,
            Font = Label,
            Padding = new Padding(10, 0, 0, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        g.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Surface,
            ForeColor = Ink,
            SelectionBackColor = Highlight,
            SelectionForeColor = Ink,
            Padding = new Padding(10, 0, 0, 0)
        };
        g.RowTemplate.Height = 32;
        g.AllowUserToResizeRows = false;
    }

    // Short columns (IDs, ratings, dates) take only the width their content needs,
    // so the remaining width goes to the text columns instead of cutting off an ID.
    public static void FitToContent(DataGridView g, params string[] names)
    {
        foreach (var name in names)
            if (g.Columns[name] is { } column)
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
    }

    // Receipt-style digits for a numeric column (ID, price, count).
    public static void DigitsColumn(DataGridView g, string name, string? format = null)
    {
        if (g.Columns[name] is not { } column)
            return;
        column.DefaultCellStyle.Font = Digits;
        if (format is not null)
            column.DefaultCellStyle.Format = format;
    }
}

// A white panel with a thin border, used for every card on every screen.
public class Card : Panel
{
    public Card()
    {
        BackColor = Theme.Surface;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.Line);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}
