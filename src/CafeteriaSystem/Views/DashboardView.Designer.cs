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
        grpTotals = new GroupBox();
        lblSuggestionTotal = new Label();
        lblMenuTotal = new Label();
        grpCategories = new GroupBox();
        dgvCategories = new DataGridView();
        grpNewest = new GroupBox();
        dgvNewest = new DataGridView();
        lblStatus = new Label();
        grpTotals.SuspendLayout();
        grpCategories.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        grpNewest.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvNewest).BeginInit();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(166, 37);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Dashboard";
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.ForeColor = Color.DimGray;
        lblSubtitle.Location = new Point(28, 60);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(230, 15);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Live totals from SQL Server and MongoDB";
        //
        // btnRefresh
        //
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(700, 28);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(128, 32);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        //
        // grpTotals
        //
        grpTotals.Controls.Add(lblSuggestionTotal);
        grpTotals.Controls.Add(lblMenuTotal);
        grpTotals.Location = new Point(28, 90);
        grpTotals.Name = "grpTotals";
        grpTotals.Size = new Size(300, 180);
        grpTotals.TabIndex = 3;
        grpTotals.TabStop = false;
        grpTotals.Text = "Record totals";
        //
        // lblSuggestionTotal
        //
        lblSuggestionTotal.AutoSize = true;
        lblSuggestionTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblSuggestionTotal.Location = new Point(16, 100);
        lblSuggestionTotal.Name = "lblSuggestionTotal";
        lblSuggestionTotal.Size = new Size(140, 25);
        lblSuggestionTotal.TabIndex = 1;
        lblSuggestionTotal.Text = "Suggestions: ...";
        //
        // lblMenuTotal
        //
        lblMenuTotal.AutoSize = true;
        lblMenuTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblMenuTotal.Location = new Point(16, 44);
        lblMenuTotal.Name = "lblMenuTotal";
        lblMenuTotal.Size = new Size(140, 25);
        lblMenuTotal.TabIndex = 0;
        lblMenuTotal.Text = "Menu items: ...";
        //
        // grpCategories
        //
        grpCategories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpCategories.Controls.Add(dgvCategories);
        grpCategories.Location = new Point(344, 90);
        grpCategories.Name = "grpCategories";
        grpCategories.Size = new Size(484, 180);
        grpCategories.TabIndex = 4;
        grpCategories.TabStop = false;
        grpCategories.Text = "Menu items per category";
        //
        // dgvCategories
        //
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.BackgroundColor = Color.White;
        dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCategories.Location = new Point(12, 28);
        dgvCategories.Size = new Size(460, 140);
        dgvCategories.Name = "dgvCategories";
        dgvCategories.ReadOnly = true;
        dgvCategories.RowHeadersVisible = false;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.TabIndex = 0;
        dgvCategories.DataBindingComplete += dgvCategories_DataBindingComplete;
        //
        // grpNewest
        //
        grpNewest.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpNewest.Controls.Add(dgvNewest);
        grpNewest.Location = new Point(28, 286);
        grpNewest.Name = "grpNewest";
        grpNewest.Size = new Size(800, 300);
        grpNewest.TabIndex = 5;
        grpNewest.TabStop = false;
        grpNewest.Text = "Newest 5 suggestions";
        //
        // dgvNewest
        //
        dgvNewest.AllowUserToAddRows = false;
        dgvNewest.AllowUserToDeleteRows = false;
        dgvNewest.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvNewest.BackgroundColor = Color.White;
        dgvNewest.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvNewest.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvNewest.Location = new Point(12, 28);
        dgvNewest.Size = new Size(776, 260);
        dgvNewest.Name = "dgvNewest";
        dgvNewest.ReadOnly = true;
        dgvNewest.RowHeadersVisible = false;
        dgvNewest.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvNewest.TabIndex = 0;
        dgvNewest.DataBindingComplete += dgvNewest_DataBindingComplete;
        //
        // lblStatus
        //
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoEllipsis = true;
        lblStatus.ForeColor = Color.DimGray;
        lblStatus.Location = new Point(28, 600);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(800, 20);
        lblStatus.TabIndex = 6;
        //
        // DashboardView
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(lblStatus);
        Controls.Add(grpNewest);
        Controls.Add(grpCategories);
        Controls.Add(grpTotals);
        Controls.Add(btnRefresh);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Name = "DashboardView";
        Size = new Size(860, 640);
        Load += DashboardView_Load;
        grpTotals.ResumeLayout(false);
        grpTotals.PerformLayout();
        grpCategories.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        grpNewest.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvNewest).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblSubtitle;
    private Button btnRefresh;
    private GroupBox grpTotals;
    private Label lblMenuTotal;
    private Label lblSuggestionTotal;
    private GroupBox grpCategories;
    private DataGridView dgvCategories;
    private GroupBox grpNewest;
    private DataGridView dgvNewest;
    private Label lblStatus;
}
