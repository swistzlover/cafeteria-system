namespace CafeteriaSystem.Views;

partial class MenuView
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
        dgvMenuItems = new DataGridView();
        pnlEditor = new Card();
        lblEditorTitle = new Label();
        lblEditorHint = new Label();
        lblName = new Label();
        txtName = new TextBox();
        lblPrice = new Label();
        txtPrice = new TextBox();
        lblCategory = new Label();
        cboCategory = new ComboBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        lblStatus = new Label();
        pnlList.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMenuItems).BeginInit();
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
        lblSubtitle.Text = "SQL SERVER  ·  cafeteria_db.dbo.MenuItems";
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Bahnschrift SemiBold", 22F);
        lblTitle.ForeColor = Color.FromArgb(28, 36, 48);
        lblTitle.Location = new Point(28, 36);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Menu Catalog";
        //
        // pnlList
        //
        pnlList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlList.Controls.Add(dgvMenuItems);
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
        lblListTitle.Text = "All menu items";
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
        // dgvMenuItems
        //
        dgvMenuItems.AllowUserToAddRows = false;
        dgvMenuItems.AllowUserToDeleteRows = false;
        dgvMenuItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvMenuItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMenuItems.Location = new Point(1, 56);
        dgvMenuItems.MultiSelect = false;
        dgvMenuItems.Name = "dgvMenuItems";
        dgvMenuItems.ReadOnly = true;
        dgvMenuItems.RowHeadersVisible = false;
        dgvMenuItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMenuItems.Size = new Size(654, 435);
        dgvMenuItems.TabIndex = 2;
        dgvMenuItems.CellClick += dgvMenuItems_CellClick;
        dgvMenuItems.DataBindingComplete += dgvMenuItems_DataBindingComplete;
        //
        // pnlEditor
        //
        pnlEditor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlEditor.Controls.Add(lblStatus);
        pnlEditor.Controls.Add(btnClear);
        pnlEditor.Controls.Add(btnDelete);
        pnlEditor.Controls.Add(btnUpdate);
        pnlEditor.Controls.Add(btnAdd);
        pnlEditor.Controls.Add(cboCategory);
        pnlEditor.Controls.Add(lblCategory);
        pnlEditor.Controls.Add(txtPrice);
        pnlEditor.Controls.Add(lblPrice);
        pnlEditor.Controls.Add(txtName);
        pnlEditor.Controls.Add(lblName);
        pnlEditor.Controls.Add(lblEditorHint);
        pnlEditor.Controls.Add(lblEditorTitle);
        pnlEditor.Location = new Point(708, 88);
        pnlEditor.Name = "pnlEditor";
        pnlEditor.Size = new Size(360, 364);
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
        lblEditorTitle.Text = "Menu item";
        //
        // lblEditorHint
        //
        lblEditorHint.AutoSize = true;
        lblEditorHint.ForeColor = Color.FromArgb(95, 107, 122);
        lblEditorHint.Location = new Point(20, 42);
        lblEditorHint.Name = "lblEditorHint";
        lblEditorHint.TabIndex = 1;
        lblEditorHint.Text = "Click a row in the list to edit or delete it.";
        //
        // lblName
        //
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI Semibold", 9F);
        lblName.Location = new Point(20, 74);
        lblName.Name = "lblName";
        lblName.TabIndex = 2;
        lblName.Text = "Name";
        //
        // txtName
        //
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Location = new Point(20, 94);
        txtName.Name = "txtName";
        txtName.Size = new Size(320, 23);
        txtName.TabIndex = 3;
        //
        // lblPrice
        //
        lblPrice.AutoSize = true;
        lblPrice.Font = new Font("Segoe UI Semibold", 9F);
        lblPrice.Location = new Point(20, 130);
        lblPrice.Name = "lblPrice";
        lblPrice.TabIndex = 4;
        lblPrice.Text = "Price (PHP)";
        //
        // txtPrice
        //
        txtPrice.BorderStyle = BorderStyle.FixedSingle;
        txtPrice.Font = new Font("Consolas", 10F);
        txtPrice.Location = new Point(20, 150);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(150, 23);
        txtPrice.TabIndex = 5;
        //
        // lblCategory
        //
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Segoe UI Semibold", 9F);
        lblCategory.Location = new Point(190, 130);
        lblCategory.Name = "lblCategory";
        lblCategory.TabIndex = 6;
        lblCategory.Text = "Category";
        //
        // cboCategory
        //
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Location = new Point(190, 150);
        cboCategory.Name = "cboCategory";
        cboCategory.Size = new Size(150, 23);
        cboCategory.TabIndex = 7;
        //
        // btnAdd
        //
        btnAdd.Location = new Point(20, 196);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(155, 34);
        btnAdd.TabIndex = 8;
        btnAdd.Text = "Add";
        btnAdd.Click += btnAdd_Click;
        //
        // btnUpdate
        //
        btnUpdate.Location = new Point(185, 196);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(155, 34);
        btnUpdate.TabIndex = 9;
        btnUpdate.Text = "Update";
        btnUpdate.Click += btnUpdate_Click;
        //
        // btnDelete
        //
        btnDelete.Location = new Point(20, 238);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(155, 34);
        btnDelete.TabIndex = 10;
        btnDelete.Text = "Delete";
        btnDelete.Click += btnDelete_Click;
        //
        // btnClear
        //
        btnClear.Location = new Point(185, 238);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(155, 34);
        btnClear.TabIndex = 11;
        btnClear.Text = "Clear";
        btnClear.Click += btnClear_Click;
        //
        // lblStatus
        //
        lblStatus.ForeColor = Color.FromArgb(95, 107, 122);
        lblStatus.Location = new Point(20, 288);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(320, 60);
        lblStatus.TabIndex = 12;
        //
        // MenuView
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(236, 239, 243);
        Controls.Add(pnlEditor);
        Controls.Add(pnlList);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Name = "MenuView";
        Size = new Size(1100, 604);
        Load += MenuView_Load;
        pnlList.ResumeLayout(false);
        pnlList.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMenuItems).EndInit();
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
    private DataGridView dgvMenuItems;
    private Card pnlEditor;
    private Label lblEditorTitle;
    private Label lblEditorHint;
    private Label lblName;
    private TextBox txtName;
    private Label lblPrice;
    private TextBox txtPrice;
    private Label lblCategory;
    private ComboBox cboCategory;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Label lblStatus;
}