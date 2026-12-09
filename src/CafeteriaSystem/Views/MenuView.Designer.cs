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
        grpEditor = new GroupBox();
        cboCategory = new ComboBox();
        lblCategory = new Label();
        txtPrice = new TextBox();
        lblPrice = new Label();
        txtName = new TextBox();
        lblName = new Label();
        btnAdd = new Button();
        btnView = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        lblStatus = new Label();
        dgvMenuItems = new DataGridView();
        grpEditor.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMenuItems).BeginInit();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(205, 37);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Menu Catalog";
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.ForeColor = Color.DimGray;
        lblSubtitle.Location = new Point(28, 60);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(250, 15);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "SQL Server: cafeteria_db.dbo.MenuItems";
        //
        // grpEditor
        //
        grpEditor.Controls.Add(cboCategory);
        grpEditor.Controls.Add(lblCategory);
        grpEditor.Controls.Add(txtPrice);
        grpEditor.Controls.Add(lblPrice);
        grpEditor.Controls.Add(txtName);
        grpEditor.Controls.Add(lblName);
        grpEditor.Location = new Point(28, 90);
        grpEditor.Name = "grpEditor";
        grpEditor.Size = new Size(520, 140);
        grpEditor.TabIndex = 2;
        grpEditor.TabStop = false;
        grpEditor.Text = "Menu item";
        //
        // cboCategory
        //
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Location = new Point(110, 98);
        cboCategory.Name = "cboCategory";
        cboCategory.Size = new Size(200, 23);
        cboCategory.TabIndex = 5;
        //
        // lblCategory
        //
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(16, 101);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(55, 15);
        lblCategory.TabIndex = 4;
        lblCategory.Text = "Category";
        //
        // txtPrice
        //
        txtPrice.Location = new Point(110, 63);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(120, 23);
        txtPrice.TabIndex = 3;
        //
        // lblPrice
        //
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(16, 66);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(65, 15);
        lblPrice.TabIndex = 2;
        lblPrice.Text = "Price (PHP)";
        //
        // txtName
        //
        txtName.Location = new Point(110, 28);
        txtName.Name = "txtName";
        txtName.Size = new Size(380, 23);
        txtName.TabIndex = 1;
        //
        // lblName
        //
        lblName.AutoSize = true;
        lblName.Location = new Point(16, 31);
        lblName.Name = "lblName";
        lblName.Size = new Size(39, 15);
        lblName.TabIndex = 0;
        lblName.Text = "Name";
        //
        // btnAdd
        //
        btnAdd.Location = new Point(28, 244);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 30);
        btnAdd.TabIndex = 3;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        //
        // btnView
        //
        btnView.Location = new Point(124, 244);
        btnView.Name = "btnView";
        btnView.Size = new Size(90, 30);
        btnView.TabIndex = 4;
        btnView.Text = "View";
        btnView.UseVisualStyleBackColor = true;
        btnView.Click += btnView_Click;
        //
        // btnUpdate
        //
        btnUpdate.Location = new Point(220, 244);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(90, 30);
        btnUpdate.TabIndex = 5;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        //
        // btnDelete
        //
        btnDelete.Location = new Point(316, 244);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 30);
        btnDelete.TabIndex = 6;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        //
        // btnClear
        //
        btnClear.Location = new Point(412, 244);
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
        lblStatus.Location = new Point(28, 284);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(800, 20);
        lblStatus.TabIndex = 8;
        //
        // dgvMenuItems
        //
        dgvMenuItems.AllowUserToAddRows = false;
        dgvMenuItems.AllowUserToDeleteRows = false;
        dgvMenuItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvMenuItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMenuItems.BackgroundColor = Color.White;
        dgvMenuItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMenuItems.Location = new Point(28, 312);
        dgvMenuItems.MultiSelect = false;
        dgvMenuItems.Name = "dgvMenuItems";
        dgvMenuItems.ReadOnly = true;
        dgvMenuItems.RowHeadersVisible = false;
        dgvMenuItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMenuItems.Size = new Size(800, 308);
        dgvMenuItems.TabIndex = 9;
        dgvMenuItems.CellClick += dgvMenuItems_CellClick;
        dgvMenuItems.DataBindingComplete += dgvMenuItems_DataBindingComplete;
        //
        // MenuView
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(dgvMenuItems);
        Controls.Add(lblStatus);
        Controls.Add(btnClear);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnView);
        Controls.Add(btnAdd);
        Controls.Add(grpEditor);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Name = "MenuView";
        Size = new Size(860, 640);
        Load += MenuView_Load;
        grpEditor.ResumeLayout(false);
        grpEditor.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMenuItems).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblSubtitle;
    private GroupBox grpEditor;
    private Label lblName;
    private TextBox txtName;
    private Label lblPrice;
    private TextBox txtPrice;
    private Label lblCategory;
    private ComboBox cboCategory;
    private Button btnAdd;
    private Button btnView;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Label lblStatus;
    private DataGridView dgvMenuItems;
}
