namespace CafeteriaSystem.Views;

partial class DashboardView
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

    #region Component Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblSubtitle = new Label();
        btnRefresh = new Button();
        pnlMenuTile = new Card();
        lblMenuCaption = new Label();
        lblMenuTotal = new Label();
        pnlSuggestionTile = new Card();
        lblSuggestionCaption = new Label();
        lblSuggestionTotal = new Label();
        pnlNewest = new Card();
        lblNewestTitle = new Label();
        dgvNewest = new DataGridView();
        pnlCategories = new Card();
        lblCategoriesTitle = new Label();
        dgvCategories = new DataGridView();
        lblStatus = new Label();
        pnlMenuTile.SuspendLayout();
        pnlSuggestionTile.SuspendLayout();
        pnlNewest.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvNewest).BeginInit();
        pnlCategories.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        SuspendLayout();
        //
        // lblSubtitle (small source line above the title)
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI Semibold", 8.25F);
        lblSubtitle.ForeColor = Color.FromArgb(95, 107, 122);
        lblSubtitle.Location = new Point(32, 20);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 0;
        lblSubtitle.Text = "SQL SERVER + MONGODB  ·  read only";
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Bahnschrift SemiBold", 22F);
        lblTitle.ForeColor = Color.FromArgb(28, 36, 48);
        lblTitle.Location = new Point(28, 36);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Dashboard";
        //
        // btnRefresh
        //
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(968, 40);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(100, 32);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "Refresh";
        btnRefresh.Click += btnRefresh_Click;
        //
        // pnlMenuTile
        //
        pnlMenuTile.Controls.Add(lblMenuTotal);
        pnlMenuTile.Controls.Add(lblMenuCaption);
        pnlMenuTile.Location = new Point(32, 88);
        pnlMenuTile.Name = "pnlMenuTile";
        pnlMenuTile.Size = new Size(318, 108);
        pnlMenuTile.TabIndex = 3;
        //
        // lblMenuCaption
        //
        lblMenuCaption.AutoSize = true;
        lblMenuCaption.Font = new Font("Segoe UI Semibold", 9F);
        lblMenuCaption.ForeColor = Color.FromArgb(95, 107, 122);
        lblMenuCaption.Location = new Point(20, 16);
        lblMenuCaption.Name = "lblMenuCaption";
        lblMenuCaption.TabIndex = 0;
        lblMenuCaption.Text = "Menu items  ·  SQL Server";
        //
        // lblMenuTotal
        //
        lblMenuTotal.AutoSize = true;
        lblMenuTotal.Font = new Font("Bahnschrift SemiBold", 30F);
        lblMenuTotal.ForeColor = Color.FromArgb(28, 36, 48);
        lblMenuTotal.Location = new Point(16, 40);
        lblMenuTotal.Name = "lblMenuTotal";
        lblMenuTotal.TabIndex = 1;
        lblMenuTotal.Text = "...";
        //
        // pnlSuggestionTile
        //
        pnlSuggestionTile.Controls.Add(lblSuggestionTotal);
        pnlSuggestionTile.Controls.Add(lblSuggestionCaption);
        pnlSuggestionTile.Location = new Point(370, 88);
        pnlSuggestionTile.Name = "pnlSuggestionTile";
        pnlSuggestionTile.Size = new Size(318, 108);
        pnlSuggestionTile.TabIndex = 4;
        //
        // lblSuggestionCaption
        //
        lblSuggestionCaption.AutoSize = true;
        lblSuggestionCaption.Font = new Font("Segoe UI Semibold", 9F);
        lblSuggestionCaption.ForeColor = Color.FromArgb(95, 107, 122);
        lblSuggestionCaption.Location = new Point(20, 16);
        lblSuggestionCaption.Name = "lblSuggestionCaption";
        lblSuggestionCaption.TabIndex = 0;
        lblSuggestionCaption.Text = "Suggestions  ·  MongoDB";
        //
        // lblSuggestionTotal
        //
        lblSuggestionTotal.AutoSize = true;
        lblSuggestionTotal.Font = new Font("Bahnschrift SemiBold", 30F);
        lblSuggestionTotal.ForeColor = Color.FromArgb(28, 36, 48);
        lblSuggestionTotal.Location = new Point(16, 40);
        lblSuggestionTotal.Name = "lblSuggestionTotal";
        lblSuggestionTotal.TabIndex = 1;
        lblSuggestionTotal.Text = "...";
        //
        // pnlNewest
        //
        pnlNewest.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlNewest.Controls.Add(dgvNewest);
        pnlNewest.Controls.Add(lblNewestTitle);
        pnlNewest.Location = new Point(32, 216);
        pnlNewest.Name = "pnlNewest";
        pnlNewest.Size = new Size(656, 334);
        pnlNewest.TabIndex = 5;
        //
        // lblNewestTitle
        //
        lblNewestTitle.AutoSize = true;
        lblNewestTitle.Font = new Font("Bahnschrift SemiBold", 12F);
        lblNewestTitle.ForeColor = Color.FromArgb(28, 36, 48);
        lblNewestTitle.Location = new Point(20, 18);
        lblNewestTitle.Name = "lblNewestTitle";
        lblNewestTitle.TabIndex = 0;
        lblNewestTitle.Text = "Newest 5 suggestions";
        //
        // dgvNewest
        //
        dgvNewest.AllowUserToAddRows = false;
        dgvNewest.AllowUserToDeleteRows = false;
        dgvNewest.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvNewest.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvNewest.Location = new Point(1, 56);
        dgvNewest.Name = "dgvNewest";
        dgvNewest.ReadOnly = true;
        dgvNewest.RowHeadersVisible = false;
        dgvNewest.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvNewest.Size = new Size(654, 277);
        dgvNewest.TabIndex = 1;
        dgvNewest.DataBindingComplete += dgvNewest_DataBindingComplete;
        //
        // pnlCategories
        //
        pnlCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        pnlCategories.Controls.Add(dgvCategories);
        pnlCategories.Controls.Add(lblCategoriesTitle);
        pnlCategories.Location = new Point(708, 88);
        pnlCategories.Name = "pnlCategories";
        pnlCategories.Size = new Size(360, 492);
        pnlCategories.TabIndex = 6;
        //
        // lblCategoriesTitle
        //
        lblCategoriesTitle.AutoSize = true;
        lblCategoriesTitle.Font = new Font("Bahnschrift SemiBold", 12F);
        lblCategoriesTitle.ForeColor = Color.FromArgb(28, 36, 48);
        lblCategoriesTitle.Location = new Point(20, 18);
        lblCategoriesTitle.Name = "lblCategoriesTitle";
        lblCategoriesTitle.TabIndex = 0;
        lblCategoriesTitle.Text = "Menu items per category";
        //
        // dgvCategories
        //
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.Location = new Point(1, 56);
        dgvCategories.Name = "dgvCategories";
        dgvCategories.ReadOnly = true;
        dgvCategories.RowHeadersVisible = false;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.Size = new Size(358, 435);
        dgvCategories.TabIndex = 1;
        dgvCategories.DataBindingComplete += dgvCategories_DataBindingComplete;
        //
        // lblStatus
        //
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoEllipsis = true;
        lblStatus.ForeColor = Color.FromArgb(95, 107, 122);
        lblStatus.Location = new Point(32, 560);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(656, 20);
        lblStatus.TabIndex = 7;
        //
        // DashboardView
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(236, 239, 243);
        Controls.Add(lblStatus);
        Controls.Add(pnlCategories);
        Controls.Add(pnlNewest);
        Controls.Add(pnlSuggestionTile);
        Controls.Add(pnlMenuTile);
        Controls.Add(btnRefresh);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Name = "DashboardView";
        Size = new Size(1100, 604);
        Load += DashboardView_Load;
        pnlMenuTile.ResumeLayout(false);
        pnlMenuTile.PerformLayout();
        pnlSuggestionTile.ResumeLayout(false);
        pnlSuggestionTile.PerformLayout();
        pnlNewest.ResumeLayout(false);
        pnlNewest.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvNewest).EndInit();
        pnlCategories.ResumeLayout(false);
        pnlCategories.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblSubtitle;
    private Button btnRefresh;
    private Card pnlMenuTile;
    private Label lblMenuCaption;
    private Label lblMenuTotal;
    private Card pnlSuggestionTile;
    private Label lblSuggestionCaption;
    private Label lblSuggestionTotal;
    private Card pnlNewest;
    private Label lblNewestTitle;
    private DataGridView dgvNewest;
    private Card pnlCategories;
    private Label lblCategoriesTitle;
    private DataGridView dgvCategories;
    private Label lblStatus;
}