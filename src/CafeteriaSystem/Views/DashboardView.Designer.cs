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
        grpSetupCheck = new GroupBox();
        btnCheckSetup = new Button();
        lblMongoStatus = new Label();
        lblSqlStatus = new Label();
        grpSetupCheck.SuspendLayout();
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
        // grpSetupCheck
        //
        grpSetupCheck.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpSetupCheck.Controls.Add(btnCheckSetup);
        grpSetupCheck.Controls.Add(lblMongoStatus);
        grpSetupCheck.Controls.Add(lblSqlStatus);
        grpSetupCheck.Location = new Point(28, 96);
        grpSetupCheck.Name = "grpSetupCheck";
        grpSetupCheck.Size = new Size(800, 130);
        grpSetupCheck.TabIndex = 2;
        grpSetupCheck.TabStop = false;
        grpSetupCheck.Text = "Setup check";
        //
        // btnCheckSetup
        //
        btnCheckSetup.Location = new Point(16, 88);
        btnCheckSetup.Name = "btnCheckSetup";
        btnCheckSetup.Size = new Size(120, 28);
        btnCheckSetup.TabIndex = 2;
        btnCheckSetup.Text = "Check again";
        btnCheckSetup.UseVisualStyleBackColor = true;
        btnCheckSetup.Click += btnCheckSetup_Click;
        //
        // lblMongoStatus
        //
        lblMongoStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblMongoStatus.AutoEllipsis = true;
        lblMongoStatus.Location = new Point(16, 56);
        lblMongoStatus.Name = "lblMongoStatus";
        lblMongoStatus.Size = new Size(768, 20);
        lblMongoStatus.TabIndex = 1;
        lblMongoStatus.Text = "MongoDB: not checked";
        //
        // lblSqlStatus
        //
        lblSqlStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSqlStatus.AutoEllipsis = true;
        lblSqlStatus.Location = new Point(16, 28);
        lblSqlStatus.Name = "lblSqlStatus";
        lblSqlStatus.Size = new Size(768, 20);
        lblSqlStatus.TabIndex = 0;
        lblSqlStatus.Text = "SQL Server: not checked";
        //
        // DashboardView
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(grpSetupCheck);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Name = "DashboardView";
        Size = new Size(860, 640);
        Load += DashboardView_Load;
        grpSetupCheck.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblSubtitle;
    private GroupBox grpSetupCheck;
    private Button btnCheckSetup;
    private Label lblMongoStatus;
    private Label lblSqlStatus;
}
