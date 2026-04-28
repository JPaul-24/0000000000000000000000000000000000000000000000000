namespace LibraryManagementSystem
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            txtCategory = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            dgvBooks = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnLogout = new Button();
            lblTitle = new Label();
            lblCategory = new Label();
            lblAuthor = new Label();
            txtBorrower = new TextBox();
            btnBorrow = new Button();
            btnreturn = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(31, 104);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(178, 23);
            txtTitle.TabIndex = 0;
            txtTitle.TextChanged += textBox1_TextChanged;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(30, 173);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(178, 23);
            txtAuthor.TabIndex = 1;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(31, 234);
            txtCategory.Multiline = true;
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(178, 23);
            txtCategory.TabIndex = 2;
            txtCategory.TextChanged += textBox3_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(128, 255, 128);
            btnAdd.Location = new Point(315, 418);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(86, 58);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(255, 255, 128);
            btnUpdate.Location = new Point(405, 418);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(86, 58);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 128, 128);
            btnDelete.Location = new Point(497, 418);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(86, 58);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.ActiveCaption;
            btnLoad.Location = new Point(589, 418);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(86, 58);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "LOAD";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // dgvBooks
            // 
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(266, 79);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.Size = new Size(505, 261);
            dgvBooks.TabIndex = 7;
            dgvBooks.CellClick += dgvBooks_CellClick;
            dgvBooks.CellContentClick += dgvBooks_CellContentClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(292, 56);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(351, 42);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.SpringGreen;
            btnSearch.Location = new Point(649, 56);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(111, 42);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(721, 507);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(84, 40);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "LOG OUT";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Historic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(31, 69);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(60, 32);
            lblTitle.TabIndex = 11;
            lblTitle.Text = "Title";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI Historic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategory.Location = new Point(30, 199);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(110, 32);
            lblCategory.TabIndex = 12;
            lblCategory.Text = "Category";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI Historic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAuthor.Location = new Point(30, 138);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(87, 32);
            lblAuthor.TabIndex = 13;
            lblAuthor.Text = "Author";
            // 
            // txtBorrower
            // 
            txtBorrower.Location = new Point(31, 288);
            txtBorrower.Name = "txtBorrower";
            txtBorrower.Size = new Size(178, 23);
            txtBorrower.TabIndex = 14;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = SystemColors.MenuHighlight;
            btnBorrow.Location = new Point(31, 317);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(75, 23);
            btnBorrow.TabIndex = 15;
            btnBorrow.Text = "BORROW";
            btnBorrow.UseVisualStyleBackColor = false;
            // 
            // btnreturn
            // 
            btnreturn.Location = new Point(133, 317);
            btnreturn.Name = "btnreturn";
            btnreturn.Size = new Size(75, 23);
            btnreturn.TabIndex = 16;
            btnreturn.Text = "RETURN";
            btnreturn.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 532);
            Controls.Add(btnreturn);
            Controls.Add(btnBorrow);
            Controls.Add(txtBorrower);
            Controls.Add(lblAuthor);
            Controls.Add(lblCategory);
            Controls.Add(lblTitle);
            Controls.Add(btnLogout);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvBooks);
            Controls.Add(btnLoad);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtCategory);
            Controls.Add(txtAuthor);
            Controls.Add(txtTitle);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtCategory;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnLoad;
        private DataGridView dgvBooks;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnLogout;
        private Label lblTitle;
        private Label lblCategory;
        private Label lblAuthor;
        private TextBox txtBorrower;
        private Button btnBorrow;
        private Button btnreturn;
    }
}