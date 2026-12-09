namespace FinalProject_CSC260_Steffen
{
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
            lblTitle = new Label();
            lblAuthor = new Label();
            lblPageCount = new Label();
            lblType = new Label();
            lblGenre = new Label();
            lblStatus = new Label();
            lblRating = new Label();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            nudPageCount = new NumericUpDown();
            cbType = new ComboBox();
            cbGenre = new ComboBox();
            rbFinished = new RadioButton();
            rbTBR = new RadioButton();
            rbReading = new RadioButton();
            nudRating = new NumericUpDown();
            grpStatus = new GroupBox();
            txtTotalBooks = new TextBox();
            txtTBR = new TextBox();
            txtAvgRating = new TextBox();
            lblTotalBooks = new Label();
            lblTBR = new Label();
            lblAverageRating = new Label();
            gvLibrary = new DataGridView();
            colTitle = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnEdit = new Button();
            btnRemove = new Button();
            btnAdd = new Button();
            btnClear = new Button();
            txtTitleOrAuthorSearch = new TextBox();
            cbStatusSearch = new ComboBox();
            btnClearSearch = new Button();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)nudPageCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRating).BeginInit();
            grpStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gvLibrary).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(512, 233);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(48, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title:";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(489, 270);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(71, 25);
            lblAuthor.TabIndex = 1;
            lblAuthor.Text = "Author:";
            // 
            // lblPageCount
            // 
            lblPageCount.AutoSize = true;
            lblPageCount.Location = new Point(453, 308);
            lblPageCount.Name = "lblPageCount";
            lblPageCount.Size = new Size(107, 25);
            lblPageCount.TabIndex = 2;
            lblPageCount.Text = "Page Count:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(507, 345);
            lblType.Name = "lblType";
            lblType.Size = new Size(53, 25);
            lblType.TabIndex = 3;
            lblType.Text = "Type:";
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(498, 383);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(62, 25);
            lblGenre.TabIndex = 4;
            lblGenre.Text = "Genre:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(496, 419);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(64, 25);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status:";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(498, 550);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(67, 25);
            lblRating.TabIndex = 6;
            lblRating.Text = "Rating:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(588, 231);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(150, 31);
            txtTitle.TabIndex = 7;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(588, 268);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(150, 31);
            txtAuthor.TabIndex = 8;
            // 
            // nudPageCount
            // 
            nudPageCount.Location = new Point(588, 308);
            nudPageCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudPageCount.Name = "nudPageCount";
            nudPageCount.Size = new Size(150, 31);
            nudPageCount.TabIndex = 9;
            // 
            // cbType
            // 
            cbType.FormattingEnabled = true;
            cbType.Items.AddRange(new object[] { "Fiction", "Non-Fiction" });
            cbType.Location = new Point(584, 349);
            cbType.Name = "cbType";
            cbType.Size = new Size(154, 33);
            cbType.TabIndex = 10;
            cbType.SelectedIndexChanged += cbType_SelectedIndexChanged;
            // 
            // cbGenre
            // 
            cbGenre.FormattingEnabled = true;
            cbGenre.Location = new Point(584, 388);
            cbGenre.MaxDropDownItems = 4;
            cbGenre.Name = "cbGenre";
            cbGenre.Size = new Size(154, 33);
            cbGenre.Sorted = true;
            cbGenre.TabIndex = 11;
            cbGenre.Click += cbGenre_Click;
            // 
            // rbFinished
            // 
            rbFinished.AutoSize = true;
            rbFinished.Location = new Point(13, 79);
            rbFinished.Name = "rbFinished";
            rbFinished.Size = new Size(102, 29);
            rbFinished.TabIndex = 12;
            rbFinished.TabStop = true;
            rbFinished.Text = "Finished";
            rbFinished.UseVisualStyleBackColor = true;
            rbFinished.CheckedChanged += rbFinished_CheckedChanged;
            // 
            // rbTBR
            // 
            rbTBR.AutoSize = true;
            rbTBR.Location = new Point(13, 9);
            rbTBR.Name = "rbTBR";
            rbTBR.Size = new Size(67, 29);
            rbTBR.TabIndex = 13;
            rbTBR.TabStop = true;
            rbTBR.Text = "TBR";
            rbTBR.UseVisualStyleBackColor = true;
            // 
            // rbReading
            // 
            rbReading.AutoSize = true;
            rbReading.Location = new Point(13, 44);
            rbReading.Name = "rbReading";
            rbReading.Size = new Size(101, 29);
            rbReading.TabIndex = 14;
            rbReading.TabStop = true;
            rbReading.Text = "Reading";
            rbReading.UseVisualStyleBackColor = true;
            // 
            // nudRating
            // 
            nudRating.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRating.Location = new Point(584, 548);
            nudRating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nudRating.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRating.Name = "nudRating";
            nudRating.Size = new Size(150, 31);
            nudRating.TabIndex = 15;
            nudRating.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // grpStatus
            // 
            grpStatus.Controls.Add(rbReading);
            grpStatus.Controls.Add(rbTBR);
            grpStatus.Controls.Add(rbFinished);
            grpStatus.Location = new Point(584, 427);
            grpStatus.Name = "grpStatus";
            grpStatus.Size = new Size(163, 116);
            grpStatus.TabIndex = 16;
            grpStatus.TabStop = false;
            // 
            // txtTotalBooks
            // 
            txtTotalBooks.Location = new Point(64, 27);
            txtTotalBooks.Name = "txtTotalBooks";
            txtTotalBooks.ReadOnly = true;
            txtTotalBooks.Size = new Size(98, 31);
            txtTotalBooks.TabIndex = 17;
            // 
            // txtTBR
            // 
            txtTBR.Location = new Point(316, 27);
            txtTBR.Name = "txtTBR";
            txtTBR.ReadOnly = true;
            txtTBR.Size = new Size(98, 31);
            txtTBR.TabIndex = 18;
            // 
            // txtAvgRating
            // 
            txtAvgRating.Location = new Point(501, 27);
            txtAvgRating.Name = "txtAvgRating";
            txtAvgRating.ReadOnly = true;
            txtAvgRating.Size = new Size(98, 31);
            txtAvgRating.TabIndex = 19;
            // 
            // lblTotalBooks
            // 
            lblTotalBooks.AutoSize = true;
            lblTotalBooks.Location = new Point(168, 30);
            lblTotalBooks.Name = "lblTotalBooks";
            lblTotalBooks.Size = new Size(103, 25);
            lblTotalBooks.TabIndex = 20;
            lblTotalBooks.Text = "Total Books";
            // 
            // lblTBR
            // 
            lblTBR.AutoSize = true;
            lblTBR.Location = new Point(420, 30);
            lblTBR.Name = "lblTBR";
            lblTBR.Size = new Size(42, 25);
            lblTBR.TabIndex = 21;
            lblTBR.Text = "TBR";
            // 
            // lblAverageRating
            // 
            lblAverageRating.AutoSize = true;
            lblAverageRating.Location = new Point(605, 30);
            lblAverageRating.Name = "lblAverageRating";
            lblAverageRating.Size = new Size(133, 25);
            lblAverageRating.TabIndex = 22;
            lblAverageRating.Text = "Average Rating";
            // 
            // gvLibrary
            // 
            gvLibrary.AllowUserToAddRows = false;
            gvLibrary.AllowUserToDeleteRows = false;
            gvLibrary.AllowUserToResizeColumns = false;
            gvLibrary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gvLibrary.Columns.AddRange(new DataGridViewColumn[] { colTitle, colAuthor, colStatus });
            gvLibrary.Location = new Point(64, 224);
            gvLibrary.MultiSelect = false;
            gvLibrary.Name = "gvLibrary";
            gvLibrary.ReadOnly = true;
            gvLibrary.RowHeadersVisible = false;
            gvLibrary.RowHeadersWidth = 62;
            gvLibrary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gvLibrary.Size = new Size(350, 360);
            gvLibrary.TabIndex = 23;
            gvLibrary.CellDoubleClick += gvLibrary_CellDoubleClick;
            // 
            // colTitle
            // 
            colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTitle.HeaderText = "Title";
            colTitle.MinimumWidth = 8;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colAuthor
            // 
            colAuthor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colAuthor.HeaderText = "Author";
            colAuthor.MinimumWidth = 8;
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 150;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(107, 627);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 24;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(253, 627);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(112, 34);
            btnRemove.TabIndex = 25;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(502, 630);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 26;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(635, 630);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 27;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // txtTitleOrAuthorSearch
            // 
            txtTitleOrAuthorSearch.Location = new Point(66, 105);
            txtTitleOrAuthorSearch.Name = "txtTitleOrAuthorSearch";
            txtTitleOrAuthorSearch.PlaceholderText = "Title/Author";
            txtTitleOrAuthorSearch.Size = new Size(218, 31);
            txtTitleOrAuthorSearch.TabIndex = 28;
            // 
            // cbStatusSearch
            // 
            cbStatusSearch.ForeColor = Color.Gray;
            cbStatusSearch.FormattingEnabled = true;
            cbStatusSearch.Items.AddRange(new object[] { "TBR", "Reading", "Finished" });
            cbStatusSearch.Location = new Point(290, 103);
            cbStatusSearch.Name = "cbStatusSearch";
            cbStatusSearch.Size = new Size(212, 33);
            cbStatusSearch.TabIndex = 29;
            cbStatusSearch.Text = "Status";
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(626, 103);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(112, 34);
            btnClearSearch.TabIndex = 30;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(508, 103);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 31;
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 717);
            Controls.Add(btnSearch);
            Controls.Add(btnClearSearch);
            Controls.Add(cbStatusSearch);
            Controls.Add(txtTitleOrAuthorSearch);
            Controls.Add(btnClear);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Controls.Add(btnEdit);
            Controls.Add(gvLibrary);
            Controls.Add(lblAverageRating);
            Controls.Add(lblTBR);
            Controls.Add(lblTotalBooks);
            Controls.Add(txtAvgRating);
            Controls.Add(txtTBR);
            Controls.Add(txtTotalBooks);
            Controls.Add(grpStatus);
            Controls.Add(nudRating);
            Controls.Add(cbGenre);
            Controls.Add(cbType);
            Controls.Add(nudPageCount);
            Controls.Add(txtAuthor);
            Controls.Add(txtTitle);
            Controls.Add(lblRating);
            Controls.Add(lblStatus);
            Controls.Add(lblGenre);
            Controls.Add(lblType);
            Controls.Add(lblPageCount);
            Controls.Add(lblAuthor);
            Controls.Add(lblTitle);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "My Library";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudPageCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRating).EndInit();
            grpStatus.ResumeLayout(false);
            grpStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gvLibrary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblAuthor;
        private Label lblPageCount;
        private Label lblType;
        private Label lblGenre;
        private Label lblStatus;
        private Label lblRating;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private NumericUpDown nudPageCount;
        private ComboBox cbType;
        private ComboBox cbGenre;
        private RadioButton rbFinished;
        private RadioButton rbTBR;
        private RadioButton rbReading;
        private NumericUpDown nudRating;
        private GroupBox grpStatus;
        private TextBox txtTotalBooks;
        private TextBox txtTBR;
        private TextBox txtAvgRating;
        private Label lblTotalBooks;
        private Label lblTBR;
        private Label lblAverageRating;
        private DataGridView gvLibrary;
        private Button btnEdit;
        private Button btnRemove;
        private Button btnAdd;
        private Button btnClear;
        private TextBox txtTitleOrAuthorSearch;
        private ComboBox cbStatusSearch;
        private Button btnClearSearch;
        private Button btnSearch;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colStatus;
    }
}
