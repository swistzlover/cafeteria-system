namespace CafeteriaSystem;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlSidebar = new Panel();
        btnExit = new Button();
        btnSuggestions = new Button();
        btnMenu = new Button();
        btnDashboard = new Button();
        lblAppTitle = new Label();
        pnlContent = new Panel();
        pnlSidebar.SuspendLayout();
        SuspendLayout();
        //
        // pnlSidebar
        //
        pnlSidebar.BackColor = Color.FromArgb(38, 50, 56);
        pnlSidebar.Controls.Add(btnExit);
        pnlSidebar.Controls.Add(btnSuggestions);
        pnlSidebar.Controls.Add(btnMenu);
        pnlSidebar.Controls.Add(btnDashboard);
        pnlSidebar.Controls.Add(lblAppTitle);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(220, 640);
        pnlSidebar.TabIndex = 0;
        //
        // btnExit
        //
        btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.ForeColor = Color.White;
        btnExit.Location = new Point(16, 584);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(188, 40);
        btnExit.TabIndex = 4;
        btnExit.Text = "Exit";
        btnExit.TextAlign = ContentAlignment.MiddleLeft;
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        //
        // btnSuggestions
        //
        btnSuggestions.FlatAppearance.BorderSize = 0;
        btnSuggestions.FlatStyle = FlatStyle.Flat;
        btnSuggestions.ForeColor = Color.White;
        btnSuggestions.Location = new Point(16, 196);
        btnSuggestions.Name = "btnSuggestions";
        btnSuggestions.Size = new Size(188, 40);
        btnSuggestions.TabIndex = 3;
        btnSuggestions.Text = "Diner Suggestions";
        btnSuggestions.TextAlign = ContentAlignment.MiddleLeft;
        btnSuggestions.UseVisualStyleBackColor = false;
        btnSuggestions.Click += btnSuggestions_Click;
        //
        // btnMenu
        //
        btnMenu.FlatAppearance.BorderSize = 0;
        btnMenu.FlatStyle = FlatStyle.Flat;
        btnMenu.ForeColor = Color.White;
        btnMenu.Location = new Point(16, 150);
        btnMenu.Name = "btnMenu";
        btnMenu.Size = new Size(188, 40);
        btnMenu.TabIndex = 2;
        btnMenu.Text = "Menu Catalog";
        btnMenu.TextAlign = ContentAlignment.MiddleLeft;
        btnMenu.UseVisualStyleBackColor = false;
        btnMenu.Click += btnMenu_Click;
        //
        // btnDashboard
        //
        btnDashboard.FlatAppearance.BorderSize = 0;
        btnDashboard.FlatStyle = FlatStyle.Flat;
        btnDashboard.ForeColor = Color.White;
        btnDashboard.Location = new Point(16, 104);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(188, 40);
        btnDashboard.TabIndex = 1;
        btnDashboard.Text = "Dashboard";
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
        btnDashboard.UseVisualStyleBackColor = false;
        btnDashboard.Click += btnDashboard_Click;
        //
        // lblAppTitle
        //
        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(16, 28);
        lblAppTitle.Name = "lblAppTitle";
        lblAppTitle.Size = new Size(122, 28);
        lblAppTitle.TabIndex = 0;
        lblAppTitle.Text = "Cafeteria";
        //
        // pnlContent
        //
        pnlContent.BackColor = Color.FromArgb(245, 247, 248);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(220, 0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(860, 640);
        pnlContent.TabIndex = 1;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1080, 640);
        Controls.Add(pnlContent);
        Controls.Add(pnlSidebar);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(900, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Cafeteria Menu and Diner Suggestions";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
        pnlSidebar.ResumeLayout(false);
        pnlSidebar.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlSidebar;
    private Label lblAppTitle;
    private Button btnDashboard;
    private Button btnMenu;
    private Button btnSuggestions;
    private Button btnExit;
    private Panel pnlContent;
}
