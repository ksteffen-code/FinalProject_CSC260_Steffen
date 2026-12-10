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
            splitContainer1 = new SplitContainer();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)nudPageCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRating).BeginInit();
            grpStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gvLibrary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F);
            lblTitle.Location = new Point(104, 38);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(65, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title:";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 12F);
            lblAuthor.Location = new Point(79, 89);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(92, 32);
            lblAuthor.TabIndex = 1;
            lblAuthor.Text = "Author:";
            // 
            // lblPageCount
            // 
            lblPageCount.AutoSize = true;
            lblPageCount.Font = new Font("Segoe UI", 12F);
            lblPageCount.Location = new Point(31, 131);
            lblPageCount.Name = "lblPageCount";
            lblPageCount.Size = new Size(142, 32);
            lblPageCount.TabIndex = 2;
            lblPageCount.Text = "Page Count:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 12F);
            lblType.Location = new Point(102, 181);
            lblType.Name = "lblType";
            lblType.Size = new Size(70, 32);
            lblType.TabIndex = 3;
            lblType.Text = "Type:";
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Font = new Font("Segoe UI", 12F);
            lblGenre.Location = new Point(86, 235);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(83, 32);
            lblGenre.TabIndex = 4;
            lblGenre.Text = "Genre:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F);
            lblStatus.Location = new Point(91, 284);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(83, 32);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status:";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Font = new Font("Segoe UI", 12F);
            lblRating.Location = new Point(82, 415);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(87, 32);
            lblRating.TabIndex = 6;
            lblRating.Text = "Rating:";
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 12F);
            txtTitle.Location = new Point(184, 33);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(347, 39);
            txtTitle.TabIndex = 7;
            // 
            // txtAuthor
            // 
            txtAuthor.Font = new Font("Segoe UI", 12F);
            txtAuthor.Location = new Point(184, 84);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(347, 39);
            txtAuthor.TabIndex = 8;
            // 
            // nudPageCount
            // 
            nudPageCount.Font = new Font("Segoe UI", 12F);
            nudPageCount.Location = new Point(184, 129);
            nudPageCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudPageCount.Name = "nudPageCount";
            nudPageCount.Size = new Size(347, 39);
            nudPageCount.TabIndex = 9;
            nudPageCount.TextAlign = HorizontalAlignment.Right;
            // 
            // cbType
            // 
            cbType.Font = new Font("Segoe UI", 12F);
            cbType.FormattingEnabled = true;
            cbType.Items.AddRange(new object[] { "Fiction", "Non-Fiction" });
            cbType.Location = new Point(184, 180);
            cbType.Name = "cbType";
            cbType.Size = new Size(349, 40);
            cbType.TabIndex = 10;
            cbType.SelectedIndexChanged += cbType_SelectedIndexChanged;
            // 
            // cbGenre
            // 
            cbGenre.Font = new Font("Segoe UI", 12F);
            cbGenre.FormattingEnabled = true;
            cbGenre.Location = new Point(182, 232);
            cbGenre.MaxDropDownItems = 4;
            cbGenre.Name = "cbGenre";
            cbGenre.Size = new Size(349, 40);
            cbGenre.Sorted = true;
            cbGenre.TabIndex = 11;
            cbGenre.Click += cbGenre_Click;
            // 
            // rbFinished
            // 
            rbFinished.AutoSize = true;
            rbFinished.Location = new Point(13, 79);
            rbFinished.Name = "rbFinished";
            rbFinished.Size = new Size(128, 36);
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
            rbTBR.Size = new Size(80, 36);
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
            rbReading.Size = new Size(125, 36);
            rbReading.TabIndex = 14;
            rbReading.TabStop = true;
            rbReading.Text = "Reading";
            rbReading.UseVisualStyleBackColor = true;
            // 
            // nudRating
            // 
            nudRating.Font = new Font("Segoe UI", 12F);
            nudRating.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRating.Location = new Point(184, 415);
            nudRating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nudRating.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRating.Name = "nudRating";
            nudRating.Size = new Size(349, 39);
            nudRating.TabIndex = 15;
            nudRating.TextAlign = HorizontalAlignment.Right;
            nudRating.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // grpStatus
            // 
            grpStatus.Controls.Add(rbReading);
            grpStatus.Controls.Add(rbTBR);
            grpStatus.Controls.Add(rbFinished);
            grpStatus.Font = new Font("Segoe UI", 12F);
            grpStatus.Location = new Point(184, 279);
            grpStatus.Name = "grpStatus";
            grpStatus.Size = new Size(349, 125);
            grpStatus.TabIndex = 16;
            grpStatus.TabStop = false;
            // 
            // txtTotalBooks
            // 
            txtTotalBooks.BackColor = Color.FromArgb(216, 224, 208);
            txtTotalBooks.BorderStyle = BorderStyle.None;
            txtTotalBooks.Enabled = false;
            txtTotalBooks.Font = new Font("Segoe UI", 12F);
            txtTotalBooks.ForeColor = Color.Black;
            txtTotalBooks.Location = new Point(182, 10);
            txtTotalBooks.Name = "txtTotalBooks";
            txtTotalBooks.ReadOnly = true;
            txtTotalBooks.Size = new Size(133, 32);
            txtTotalBooks.TabIndex = 17;
            txtTotalBooks.TextAlign = HorizontalAlignment.Center;
            // 
            // txtTBR
            // 
            txtTBR.BackColor = Color.FromArgb(216, 224, 208);
            txtTBR.BorderStyle = BorderStyle.None;
            txtTBR.Enabled = false;
            txtTBR.Font = new Font("Segoe UI", 12F);
            txtTBR.ForeColor = Color.Black;
            txtTBR.Location = new Point(631, 10);
            txtTBR.Name = "txtTBR";
            txtTBR.ReadOnly = true;
            txtTBR.Size = new Size(133, 32);
            txtTBR.TabIndex = 18;
            txtTBR.TextAlign = HorizontalAlignment.Center;
            // 
            // txtAvgRating
            // 
            txtAvgRating.BackColor = Color.FromArgb(216, 224, 208);
            txtAvgRating.BorderStyle = BorderStyle.None;
            txtAvgRating.Enabled = false;
            txtAvgRating.Font = new Font("Segoe UI", 12F);
            txtAvgRating.ForeColor = Color.Black;
            txtAvgRating.Location = new Point(1004, 10);
            txtAvgRating.Name = "txtAvgRating";
            txtAvgRating.ReadOnly = true;
            txtAvgRating.Size = new Size(133, 32);
            txtAvgRating.TabIndex = 19;
            txtAvgRating.TextAlign = HorizontalAlignment.Center;
            // 
            // lblTotalBooks
            // 
            lblTotalBooks.AutoSize = true;
            lblTotalBooks.BackColor = Color.FromArgb(216, 224, 208);
            lblTotalBooks.Font = new Font("Segoe UI", 12F);
            lblTotalBooks.Location = new Point(330, 9);
            lblTotalBooks.Name = "lblTotalBooks";
            lblTotalBooks.Size = new Size(136, 32);
            lblTotalBooks.TabIndex = 20;
            lblTotalBooks.Text = "Total Books";
            // 
            // lblTBR
            // 
            lblTBR.AutoSize = true;
            lblTBR.BackColor = Color.FromArgb(216, 224, 208);
            lblTBR.Font = new Font("Segoe UI", 12F);
            lblTBR.Location = new Point(777, 9);
            lblTBR.Name = "lblTBR";
            lblTBR.Size = new Size(55, 32);
            lblTBR.TabIndex = 21;
            lblTBR.Text = "TBR";
            // 
            // lblAverageRating
            // 
            lblAverageRating.AutoSize = true;
            lblAverageRating.BackColor = Color.FromArgb(216, 224, 208);
            lblAverageRating.Font = new Font("Segoe UI", 12F);
            lblAverageRating.Location = new Point(1151, 9);
            lblAverageRating.Name = "lblAverageRating";
            lblAverageRating.Size = new Size(176, 32);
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
            gvLibrary.Location = new Point(42, 94);
            gvLibrary.MultiSelect = false;
            gvLibrary.Name = "gvLibrary";
            gvLibrary.ReadOnly = true;
            gvLibrary.RowHeadersVisible = false;
            gvLibrary.RowHeadersWidth = 62;
            gvLibrary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gvLibrary.Size = new Size(789, 360);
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
            btnEdit.Font = new Font("Segoe UI", 12F);
            btnEdit.Location = new Point(245, 475);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(134, 42);
            btnEdit.TabIndex = 24;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnRemove
            // 
            btnRemove.Font = new Font("Segoe UI", 12F);
            btnRemove.Location = new Point(395, 475);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(134, 42);
            btnRemove.TabIndex = 25;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 12F);
            btnAdd.Location = new Point(163, 484);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(134, 42);
            btnAdd.TabIndex = 26;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 12F);
            btnClear.Location = new Point(315, 484);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(134, 42);
            btnClear.TabIndex = 27;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // txtTitleOrAuthorSearch
            // 
            txtTitleOrAuthorSearch.Font = new Font("Segoe UI", 12F);
            txtTitleOrAuthorSearch.Location = new Point(42, 34);
            txtTitleOrAuthorSearch.Name = "txtTitleOrAuthorSearch";
            txtTitleOrAuthorSearch.PlaceholderText = "Title/Author";
            txtTitleOrAuthorSearch.Size = new Size(301, 39);
            txtTitleOrAuthorSearch.TabIndex = 28;
            // 
            // cbStatusSearch
            // 
            cbStatusSearch.Font = new Font("Segoe UI", 12F);
            cbStatusSearch.ForeColor = Color.Gray;
            cbStatusSearch.FormattingEnabled = true;
            cbStatusSearch.Items.AddRange(new object[] { "TBR", "Reading", "Finished" });
            cbStatusSearch.Location = new Point(358, 33);
            cbStatusSearch.Name = "cbStatusSearch";
            cbStatusSearch.Size = new Size(193, 40);
            cbStatusSearch.TabIndex = 29;
            cbStatusSearch.Text = "Status";
            // 
            // btnClearSearch
            // 
            btnClearSearch.Font = new Font("Segoe UI", 12F);
            btnClearSearch.Location = new Point(697, 33);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(134, 42);
            btnClearSearch.TabIndex = 30;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ControlLightLight;
            btnSearch.Font = new Font("Segoe UI", 12F);
            btnSearch.Location = new Point(557, 33);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(134, 42);
            btnSearch.TabIndex = 31;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.BorderStyle = BorderStyle.FixedSingle;
            splitContainer1.IsSplitterFixed = true;
            splitContainer1.Location = new Point(59, 147);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.FromArgb(246, 242, 234);
            splitContainer1.Panel1.Controls.Add(btnSearch);
            splitContainer1.Panel1.Controls.Add(gvLibrary);
            splitContainer1.Panel1.Controls.Add(btnClearSearch);
            splitContainer1.Panel1.Controls.Add(btnEdit);
            splitContainer1.Panel1.Controls.Add(cbStatusSearch);
            splitContainer1.Panel1.Controls.Add(btnRemove);
            splitContainer1.Panel1.Controls.Add(txtTitleOrAuthorSearch);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.FromArgb(246, 242, 234);
            splitContainer1.Panel2.Controls.Add(cbGenre);
            splitContainer1.Panel2.Controls.Add(lblTitle);
            splitContainer1.Panel2.Controls.Add(lblAuthor);
            splitContainer1.Panel2.Controls.Add(lblPageCount);
            splitContainer1.Panel2.Controls.Add(btnClear);
            splitContainer1.Panel2.Controls.Add(lblType);
            splitContainer1.Panel2.Controls.Add(btnAdd);
            splitContainer1.Panel2.Controls.Add(lblGenre);
            splitContainer1.Panel2.Controls.Add(lblStatus);
            splitContainer1.Panel2.Controls.Add(lblRating);
            splitContainer1.Panel2.Controls.Add(txtTitle);
            splitContainer1.Panel2.Controls.Add(txtAuthor);
            splitContainer1.Panel2.Controls.Add(nudPageCount);
            splitContainer1.Panel2.Controls.Add(cbType);
            splitContainer1.Panel2.Controls.Add(nudRating);
            splitContainer1.Panel2.Controls.Add(grpStatus);
            splitContainer1.Panel2MinSize = 150;
            splitContainer1.Size = new Size(1504, 549);
            splitContainer1.SplitterDistance = 880;
            splitContainer1.SplitterWidth = 50;
            splitContainer1.TabIndex = 32;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(216, 224, 208);
            panel1.Controls.Add(lblTotalBooks);
            panel1.Controls.Add(txtTotalBooks);
            panel1.Controls.Add(lblTBR);
            panel1.Controls.Add(lblAverageRating);
            panel1.Controls.Add(txtTBR);
            panel1.Controls.Add(txtAvgRating);
            panel1.Location = new Point(59, 52);
            panel1.Name = "panel1";
            panel1.Size = new Size(1504, 52);
            panel1.TabIndex = 33;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(235, 227, 216);
            ClientSize = new Size(1619, 740);
            Controls.Add(splitContainer1);
            Controls.Add(panel1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Library";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudPageCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRating).EndInit();
            grpStatus.ResumeLayout(false);
            grpStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gvLibrary).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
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
        private SplitContainer splitContainer1;
        private Panel panel1;
    }
}
