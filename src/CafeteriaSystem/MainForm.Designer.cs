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
        pnlTopBar = new Panel();
        btnExit = new Button();
        btnSuggestions = new Button();
        btnMenu = new Button();
        btnDashboard = new Button();
        lblAppTitle = new Label();
        pnlContent = new Panel();
        pnlTopBar.SuspendLayout();
        SuspendLayout();
        //
        // pnlTopBar
        //
        pnlTopBar.BackColor = Color.FromArgb(28, 36, 48);
        pnlTopBar.Controls.Add(btnExit);
        pnlTopBar.Controls.Add(btnSuggestions);
        pnlTopBar.Controls.Add(btnMenu);
        pnlTopBar.Controls.Add(btnDashboard);
        pnlTopBar.Controls.Add(lblAppTitle);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(1100, 56);
        pnlTopBar.TabIndex = 0;
        //
        // btnExit
        //
        btnExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExit.FlatAppearance.BorderColor = Color.FromArgb(70, 82, 100);
        btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(44, 54, 70);
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI Semibold", 9F);
        btnExit.ForeColor = Color.FromArgb(200, 208, 220);
        btnExit.Location = new Point(996, 11);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(80, 34);
        btnExit.TabIndex = 4;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        //
        // btnSuggestions
        //
        btnSuggestions.FlatAppearance.BorderSize = 0;
        btnSuggestions.FlatStyle = FlatStyle.Flat;
        btnSuggestions.Font = new Font("Segoe UI Semibold", 9.75F);
        btnSuggestions.Location = new Point(424, 11);
        btnSuggestions.Name = "btnSuggestions";
        btnSuggestions.Size = new Size(156, 34);
        btnSuggestions.TabIndex = 3;
        btnSuggestions.Text = "Diner Suggestions";
        btnSuggestions.UseVisualStyleBackColor = false;
        btnSuggestions.Click += btnSuggestions_Click;
        //
        // btnMenu
        //
        btnMenu.FlatAppearance.BorderSize = 0;
        btnMenu.FlatStyle = FlatStyle.Flat;
        btnMenu.Font = new Font("Segoe UI Semibold", 9.75F);
        btnMenu.Location = new Point(290, 11);
        btnMenu.Name = "btnMenu";
        btnMenu.Size = new Size(130, 34);
        btnMenu.TabIndex = 2;
        btnMenu.Text = "Menu Catalog";
        btnMenu.UseVisualStyleBackColor = false;
        btnMenu.Click += btnMenu_Click;
        //
        // btnDashboard
        //
        btnDashboard.FlatAppearance.BorderSize = 0;
        btnDashboard.FlatStyle = FlatStyle.Flat;
        btnDashboard.Font = new Font("Segoe UI Semibold", 9.75F);
        btnDashboard.Location = new Point(172, 11);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(114, 34);
        btnDashboard.TabIndex = 1;
        btnDashboard.Text = "Dashboard";
        btnDashboard.UseVisualStyleBackColor = false;
        btnDashboard.Click += btnDashboard_Click;
        //
        // lblAppTitle
        //
        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Bahnschrift SemiBold", 16F);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(24, 14);
        lblAppTitle.Name = "lblAppTitle";
        lblAppTitle.Size = new Size(104, 27);
        lblAppTitle.TabIndex = 0;
        lblAppTitle.Text = "Cafeteria";
        //
        // pnlContent
        //
        pnlContent.BackColor = Color.FromArgb(236, 239, 243);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 56);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1100, 604);
        pnlContent.TabIndex = 1;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 660);
        Controls.Add(pnlContent);
        Controls.Add(pnlTopBar);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(980, 700);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Cafeteria Menu and Diner Suggestions";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlTopBar;
    private Label lblAppTitle;
    private Button btnDashboard;
    private Button btnMenu;
    private Button btnSuggestions;
    private Button btnExit;
    private Panel pnlContent;
}
