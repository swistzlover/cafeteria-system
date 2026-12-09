namespace CafeteriaSystem.Views;

partial class SuggestionsView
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
        grpEditor = new GroupBox();
        lblTagsHint = new Label();
        cboMealTime = new ComboBox();
        lblMealTime = new Label();
        txtTags = new TextBox();
        lblTags = new Label();
        cboRating = new ComboBox();
        lblRating = new Label();
        txtMessage = new TextBox();
        lblMessage = new Label();
        txtSubject = new TextBox();
        lblSubject = new Label();
        btnAdd = new Button();
        btnView = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        lblStatus = new Label();
        dgvSuggestions = new DataGridView();
        grpEditor.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSuggestions).BeginInit();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(260, 37);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Diner Suggestions";
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.ForeColor = Color.DimGray;
        lblSubtitle.Location = new Point(28, 60);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(250, 15);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "MongoDB: cafeteria_db.suggestions";
        //
        // grpEditor
        //
        grpEditor.Controls.Add(lblTagsHint);
        grpEditor.Controls.Add(cboMealTime);
        grpEditor.Controls.Add(lblMealTime);
        grpEditor.Controls.Add(txtTags);
        grpEditor.Controls.Add(lblTags);
        grpEditor.Controls.Add(cboRating);
        grpEditor.Controls.Add(lblRating);
        grpEditor.Controls.Add(txtMessage);
        grpEditor.Controls.Add(lblMessage);
        grpEditor.Controls.Add(txtSubject);
        grpEditor.Controls.Add(lblSubject);
        grpEditor.Location = new Point(28, 90);
        grpEditor.Name = "grpEditor";
        grpEditor.Size = new Size(800, 150);
        grpEditor.TabIndex = 2;
        grpEditor.TabStop = false;
        grpEditor.Text = "Suggestion (Rating, Tags and Meal time are optional)";
        //
        // lblTagsHint
        //
        lblTagsHint.AutoSize = true;
        lblTagsHint.ForeColor = Color.DimGray;
        lblTagsHint.Location = new Point(580, 86);
        lblTagsHint.Name = "lblTagsHint";
        lblTagsHint.Size = new Size(160, 15);
        lblTagsHint.TabIndex = 10;
        lblTagsHint.Text = "comma-separated, e.g. menu, drinks";
        //
        // cboMealTime
        //
        cboMealTime.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMealTime.Items.AddRange(new object[] { "(none)", "breakfast", "lunch", "afternoon", "dinner" });
        cboMealTime.Location = new Point(580, 110);
        cboMealTime.Name = "cboMealTime";
        cboMealTime.Size = new Size(140, 23);
        cboMealTime.TabIndex = 9;
        //
        // lblMealTime
        //
        lblMealTime.AutoSize = true;
        lblMealTime.Location = new Point(500, 113);
        lblMealTime.Name = "lblMealTime";
        lblMealTime.Size = new Size(63, 15);
        lblMealTime.TabIndex = 8;
        lblMealTime.Text = "Meal time";
        //
        // txtTags
        //
        txtTags.Location = new Point(580, 60);
        txtTags.Name = "txtTags";
        txtTags.Size = new Size(200, 23);
        txtTags.TabIndex = 7;
        //
        // lblTags
        //
        lblTags.AutoSize = true;
        lblTags.Location = new Point(500, 63);
        lblTags.Name = "lblTags";
        lblTags.Size = new Size(30, 15);
        lblTags.TabIndex = 6;
        lblTags.Text = "Tags";
        //
        // cboRating
        //
        cboRating.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRating.Items.AddRange(new object[] { "(none)", "1", "2", "3", "4", "5" });
        cboRating.Location = new Point(580, 28);
        cboRating.Name = "cboRating";
        cboRating.Size = new Size(80, 23);
        cboRating.TabIndex = 5;
        //
        // lblRating
        //
        lblRating.AutoSize = true;
        lblRating.Location = new Point(500, 31);
        lblRating.Name = "lblRating";
        lblRating.Size = new Size(41, 15);
        lblRating.TabIndex = 4;
        lblRating.Text = "Rating";
        //
        // txtMessage
        //
        txtMessage.Location = new Point(90, 60);
        txtMessage.Multiline = true;
        txtMessage.Name = "txtMessage";
        txtMessage.ScrollBars = ScrollBars.Vertical;
        txtMessage.Size = new Size(380, 73);
        txtMessage.TabIndex = 3;
        //
        // lblMessage
        //
        lblMessage.AutoSize = true;
        lblMessage.Location = new Point(16, 63);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(53, 15);
        lblMessage.TabIndex = 2;
        lblMessage.Text = "Message";
        //
        // txtSubject
        //
        txtSubject.Location = new Point(90, 28);
        txtSubject.Name = "txtSubject";
        txtSubject.Size = new Size(380, 23);
        txtSubject.TabIndex = 1;
        //
        // lblSubject
        //
        lblSubject.AutoSize = true;
        lblSubject.Location = new Point(16, 31);
        lblSubject.Name = "lblSubject";
        lblSubject.Size = new Size(46, 15);
        lblSubject.TabIndex = 0;
        lblSubject.Text = "Subject";
        //
        // btnAdd
        //
        btnAdd.Location = new Point(28, 252);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 30);
        btnAdd.TabIndex = 3;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        //
        // btnView
        //
        btnView.Location = new Point(124, 252);
        btnView.Name = "btnView";
        btnView.Size = new Size(90, 30);
        btnView.TabIndex = 4;
        btnView.Text = "View";
        btnView.UseVisualStyleBackColor = true;
        btnView.Click += btnView_Click;
        //
        // btnUpdate
        //
        btnUpdate.Location = new Point(220, 252);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(90, 30);
        btnUpdate.TabIndex = 5;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        //
        // btnDelete
        //
        btnDelete.Location = new Point(316, 252);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 30);
        btnDelete.TabIndex = 6;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        //
        // btnClear
        //
        btnClear.Location = new Point(412, 252);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(90, 30);
        btnClear.TabIndex = 7;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        //
        // lblStatus
        //
        lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoEllipsis = true;
        lblStatus.ForeColor = Color.DimGray;
        lblStatus.Location = new Point(28, 292);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(800, 20);
        lblStatus.TabIndex = 8;
        //
        // dgvSuggestions
        //
        dgvSuggestions.AllowUserToAddRows = false;
        dgvSuggestions.AllowUserToDeleteRows = false;
        dgvSuggestions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSuggestions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSuggestions.BackgroundColor = Color.White;
        dgvSuggestions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSuggestions.Location = new Point(28, 320);
        dgvSuggestions.MultiSelect = false;
        dgvSuggestions.Name = "dgvSuggestions";
        dgvSuggestions.ReadOnly = true;
        dgvSuggestions.RowHeadersVisible = false;
        dgvSuggestions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSuggestions.Size = new Size(800, 300);
        dgvSuggestions.TabIndex = 9;
        dgvSuggestions.CellClick += dgvSuggestions_CellClick;
        dgvSuggestions.DataBindingComplete += dgvSuggestions_DataBindingComplete;
        //
        // SuggestionsView
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(dgvSuggestions);
        Controls.Add(lblStatus);
        Controls.Add(btnClear);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnView);
        Controls.Add(btnAdd);
        Controls.Add(grpEditor);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Name = "SuggestionsView";
        Size = new Size(860, 640);
        Load += SuggestionsView_Load;
        grpEditor.ResumeLayout(false);
        grpEditor.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSuggestions).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblSubtitle;
    private GroupBox grpEditor;
    private Label lblSubject;
    private TextBox txtSubject;
    private Label lblMessage;
    private TextBox txtMessage;
    private Label lblRating;
    private ComboBox cboRating;
    private Label lblTags;
    private TextBox txtTags;
    private Label lblTagsHint;
    private Label lblMealTime;
    private ComboBox cboMealTime;
    private Button btnAdd;
    private Button btnView;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Label lblStatus;
    private DataGridView dgvSuggestions;
}
