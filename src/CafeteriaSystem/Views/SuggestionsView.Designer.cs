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
        pnlList = new Card();
        lblListTitle = new Label();
        btnView = new Button();
        dgvSuggestions = new DataGridView();
        pnlEditor = new Card();
        lblEditorTitle = new Label();
        lblEditorHint = new Label();
        lblSubject = new Label();
        txtSubject = new TextBox();
        lblMessage = new Label();
        txtMessage = new TextBox();
        lblRating = new Label();
        cboRating = new ComboBox();
        lblMealTime = new Label();
        cboMealTime = new ComboBox();
        lblTags = new Label();
        lblTagsHint = new Label();
        txtTags = new TextBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        lblStatus = new Label();
        pnlList.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSuggestions).BeginInit();
        pnlEditor.SuspendLayout();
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
        lblSubtitle.Text = "MONGODB  ·  cafeteria_db.suggestions";
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Bahnschrift SemiBold", 22F);
        lblTitle.ForeColor = Color.FromArgb(28, 36, 48);
        lblTitle.Location = new Point(28, 36);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Diner Suggestions";
        //
        // pnlList
        //
        pnlList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlList.Controls.Add(dgvSuggestions);
        pnlList.Controls.Add(btnView);
        pnlList.Controls.Add(lblListTitle);
        pnlList.Location = new Point(32, 88);
        pnlList.Name = "pnlList";
        pnlList.Size = new Size(656, 492);
        pnlList.TabIndex = 3;
        //
        // lblListTitle
        //
        lblListTitle.AutoSize = true;
        lblListTitle.Font = new Font("Bahnschrift SemiBold", 12F);
        lblListTitle.ForeColor = Color.FromArgb(28, 36, 48);
        lblListTitle.Location = new Point(20, 18);
        lblListTitle.Name = "lblListTitle";
        lblListTitle.TabIndex = 0;
        lblListTitle.Text = "All suggestions, newest first";
        //
        // btnView
        //
        btnView.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnView.Location = new Point(552, 13);
        btnView.Name = "btnView";
        btnView.Size = new Size(84, 30);
        btnView.TabIndex = 1;
        btnView.Text = "View";
        btnView.Click += btnView_Click;
        //
        // dgvSuggestions
        //
        dgvSuggestions.AllowUserToAddRows = false;
        dgvSuggestions.AllowUserToDeleteRows = false;
        dgvSuggestions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSuggestions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSuggestions.Location = new Point(1, 56);
        dgvSuggestions.MultiSelect = false;
        dgvSuggestions.Name = "dgvSuggestions";
        dgvSuggestions.ReadOnly = true;
        dgvSuggestions.RowHeadersVisible = false;
        dgvSuggestions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSuggestions.Size = new Size(654, 435);
        dgvSuggestions.TabIndex = 2;
        dgvSuggestions.CellClick += dgvSuggestions_CellClick;
        dgvSuggestions.DataBindingComplete += dgvSuggestions_DataBindingComplete;
        //
        // pnlEditor
        //
        pnlEditor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlEditor.Controls.Add(lblStatus);
        pnlEditor.Controls.Add(btnClear);
        pnlEditor.Controls.Add(btnDelete);
        pnlEditor.Controls.Add(btnUpdate);
        pnlEditor.Controls.Add(btnAdd);
        pnlEditor.Controls.Add(txtTags);
        pnlEditor.Controls.Add(lblTagsHint);
        pnlEditor.Controls.Add(lblTags);
        pnlEditor.Controls.Add(cboMealTime);
        pnlEditor.Controls.Add(lblMealTime);
        pnlEditor.Controls.Add(cboRating);
        pnlEditor.Controls.Add(lblRating);
        pnlEditor.Controls.Add(txtMessage);
        pnlEditor.Controls.Add(lblMessage);
        pnlEditor.Controls.Add(txtSubject);
        pnlEditor.Controls.Add(lblSubject);
        pnlEditor.Controls.Add(lblEditorHint);
        pnlEditor.Controls.Add(lblEditorTitle);
        pnlEditor.Location = new Point(708, 88);
        pnlEditor.Name = "pnlEditor";
        pnlEditor.Size = new Size(360, 492);
        pnlEditor.TabIndex = 2;
        //
        // lblEditorTitle
        //
        lblEditorTitle.AutoSize = true;
        lblEditorTitle.Font = new Font("Bahnschrift SemiBold", 12F);
        lblEditorTitle.ForeColor = Color.FromArgb(28, 36, 48);
        lblEditorTitle.Location = new Point(20, 18);
        lblEditorTitle.Name = "lblEditorTitle";
        lblEditorTitle.TabIndex = 0;
        lblEditorTitle.Text = "Suggestion";
        //
        // lblEditorHint
        //
        lblEditorHint.AutoSize = true;
        lblEditorHint.ForeColor = Color.FromArgb(95, 107, 122);
        lblEditorHint.Location = new Point(20, 42);
        lblEditorHint.Name = "lblEditorHint";
        lblEditorHint.TabIndex = 1;
        lblEditorHint.Text = "Rating, meal time and tags are optional.";
        //
        // lblSubject
        //
        lblSubject.AutoSize = true;
        lblSubject.Font = new Font("Segoe UI Semibold", 9F);
        lblSubject.Location = new Point(20, 74);
        lblSubject.Name = "lblSubject";
        lblSubject.TabIndex = 2;
        lblSubject.Text = "Subject";
        //
        // txtSubject
        //
        txtSubject.BorderStyle = BorderStyle.FixedSingle;
        txtSubject.Location = new Point(20, 94);
        txtSubject.Name = "txtSubject";
        txtSubject.Size = new Size(320, 23);
        txtSubject.TabIndex = 3;
        //
        // lblMessage
        //
        lblMessage.AutoSize = true;
        lblMessage.Font = new Font("Segoe UI Semibold", 9F);
        lblMessage.Location = new Point(20, 130);
        lblMessage.Name = "lblMessage";
        lblMessage.TabIndex = 4;
        lblMessage.Text = "Message";
        //
        // txtMessage
        //
        txtMessage.BorderStyle = BorderStyle.FixedSingle;
        txtMessage.Location = new Point(20, 150);
        txtMessage.Multiline = true;
        txtMessage.Name = "txtMessage";
        txtMessage.ScrollBars = ScrollBars.Vertical;
        txtMessage.Size = new Size(320, 70);
        txtMessage.TabIndex = 5;
        //
        // lblRating
        //
        lblRating.AutoSize = true;
        lblRating.Font = new Font("Segoe UI Semibold", 9F);
        lblRating.Location = new Point(20, 232);
        lblRating.Name = "lblRating";
        lblRating.TabIndex = 6;
        lblRating.Text = "Rating";
        //
        // cboRating
        //
        cboRating.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRating.Items.AddRange(new object[] { "(none)", "1", "2", "3", "4", "5" });
        cboRating.Location = new Point(20, 252);
        cboRating.Name = "cboRating";
        cboRating.Size = new Size(150, 23);
        cboRating.TabIndex = 7;
        //
        // lblMealTime
        //
        lblMealTime.AutoSize = true;
        lblMealTime.Font = new Font("Segoe UI Semibold", 9F);
        lblMealTime.Location = new Point(190, 232);
        lblMealTime.Name = "lblMealTime";
        lblMealTime.TabIndex = 8;
        lblMealTime.Text = "Meal time";
        //
        // cboMealTime
        //
        cboMealTime.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMealTime.Items.AddRange(new object[] { "(none)", "breakfast", "lunch", "afternoon", "dinner" });
        cboMealTime.Location = new Point(190, 252);
        cboMealTime.Name = "cboMealTime";
        cboMealTime.Size = new Size(150, 23);
        cboMealTime.TabIndex = 9;
        //
        // lblTags
        //
        lblTags.AutoSize = true;
        lblTags.Font = new Font("Segoe UI Semibold", 9F);
        lblTags.Location = new Point(20, 288);
        lblTags.Name = "lblTags";
        lblTags.TabIndex = 10;
        lblTags.Text = "Tags";
        //
        // lblTagsHint
        //
        lblTagsHint.AutoSize = true;
        lblTagsHint.ForeColor = Color.FromArgb(95, 107, 122);
        lblTagsHint.Location = new Point(56, 288);
        lblTagsHint.Name = "lblTagsHint";
        lblTagsHint.TabIndex = 11;
        lblTagsHint.Text = "separate with commas, e.g. menu, drinks";
        //
        // txtTags
        //
        txtTags.BorderStyle = BorderStyle.FixedSingle;
        txtTags.Location = new Point(20, 308);
        txtTags.Name = "txtTags";
        txtTags.Size = new Size(320, 23);
        txtTags.TabIndex = 12;
        //
        // btnAdd
        //
        btnAdd.Location = new Point(20, 350);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(155, 34);
        btnAdd.TabIndex = 13;
        btnAdd.Text = "Add";
        btnAdd.Click += btnAdd_Click;
        //
        // btnUpdate
        //
        btnUpdate.Location = new Point(185, 350);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(155, 34);
        btnUpdate.TabIndex = 14;
        btnUpdate.Text = "Update";
        btnUpdate.Click += btnUpdate_Click;
        //
        // btnDelete
        //
        btnDelete.Location = new Point(20, 392);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(155, 34);
        btnDelete.TabIndex = 15;
        btnDelete.Text = "Delete";
        btnDelete.Click += btnDelete_Click;
        //
        // btnClear
        //
        btnClear.Location = new Point(185, 392);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(155, 34);
        btnClear.TabIndex = 16;
        btnClear.Text = "Clear";
        btnClear.Click += btnClear_Click;
        //
        // lblStatus
        //
        lblStatus.ForeColor = Color.FromArgb(95, 107, 122);
        lblStatus.Location = new Point(20, 440);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(320, 44);
        lblStatus.TabIndex = 17;
        //
        // SuggestionsView
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(236, 239, 243);
        Controls.Add(pnlEditor);
        Controls.Add(pnlList);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Name = "SuggestionsView";
        Size = new Size(1100, 604);
        Load += SuggestionsView_Load;
        pnlList.ResumeLayout(false);
        pnlList.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSuggestions).EndInit();
        pnlEditor.ResumeLayout(false);
        pnlEditor.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblSubtitle;
    private Card pnlList;
    private Label lblListTitle;
    private Button btnView;
    private DataGridView dgvSuggestions;
    private Card pnlEditor;
    private Label lblEditorTitle;
    private Label lblEditorHint;
    private Label lblSubject;
    private TextBox txtSubject;
    private Label lblMessage;
    private TextBox txtMessage;
    private Label lblRating;
    private ComboBox cboRating;
    private Label lblMealTime;
    private ComboBox cboMealTime;
    private Label lblTags;
    private Label lblTagsHint;
    private TextBox txtTags;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Label lblStatus;
}