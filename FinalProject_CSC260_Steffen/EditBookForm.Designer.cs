namespace FinalProject_CSC260_Steffen
{
    partial class EditBookForm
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
            lblDateAdded = new Label();
            lblTitle = new Label();
            lblAuthor = new Label();
            lblRating = new Label();
            lblStatus = new Label();
            lblGenre = new Label();
            lblType = new Label();
            lblPageCount = new Label();
            grpStatus = new GroupBox();
            rbReading = new RadioButton();
            rbTBR = new RadioButton();
            rbFinished = new RadioButton();
            nudRating = new NumericUpDown();
            cbGenre = new ComboBox();
            cbType = new ComboBox();
            nudPageCount = new NumericUpDown();
            txtAuthor = new TextBox();
            txtTitle = new TextBox();
            btnUpdate = new Button();
            btnCancel = new Button();
            btnRemove = new Button();
            lblAuthorPlaceholder = new Label();
            pnlEditForm = new Panel();
            lblAddedDate = new Label();
            lblTitlePlaceholder = new Label();
            grpStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRating).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPageCount).BeginInit();
            pnlEditForm.SuspendLayout();
            SuspendLayout();
            // 
            // lblDateAdded
            // 
            lblDateAdded.AutoSize = true;
            lblDateAdded.BackColor = Color.FromArgb(246, 242, 234);
            lblDateAdded.Font = new Font("Segoe UI", 12F);
            lblDateAdded.Location = new Point(548, 40);
            lblDateAdded.Name = "lblDateAdded";
            lblDateAdded.Size = new Size(146, 32);
            lblDateAdded.TabIndex = 1;
            lblDateAdded.Text = "Date Added:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F);
            lblTitle.Location = new Point(120, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(65, 32);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Title:";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 12F);
            lblAuthor.Location = new Point(97, 87);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(92, 32);
            lblAuthor.TabIndex = 3;
            lblAuthor.Text = "Author:";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Font = new Font("Segoe UI", 12F);
            lblRating.Location = new Point(97, 434);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(87, 32);
            lblRating.TabIndex = 11;
            lblRating.Text = "Rating:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F);
            lblStatus.Location = new Point(97, 310);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(83, 32);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status:";
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Font = new Font("Segoe UI", 12F);
            lblGenre.Location = new Point(106, 251);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(83, 32);
            lblGenre.TabIndex = 9;
            lblGenre.Text = "Genre:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 12F);
            lblType.Location = new Point(115, 194);
            lblType.Name = "lblType";
            lblType.Size = new Size(70, 32);
            lblType.TabIndex = 8;
            lblType.Text = "Type:";
            // 
            // lblPageCount
            // 
            lblPageCount.AutoSize = true;
            lblPageCount.Font = new Font("Segoe UI", 12F);
            lblPageCount.Location = new Point(61, 141);
            lblPageCount.Name = "lblPageCount";
            lblPageCount.Size = new Size(142, 32);
            lblPageCount.TabIndex = 7;
            lblPageCount.Text = "Page Count:";
            // 
            // grpStatus
            // 
            grpStatus.Controls.Add(rbReading);
            grpStatus.Controls.Add(rbTBR);
            grpStatus.Controls.Add(rbFinished);
            grpStatus.Location = new Point(217, 298);
            grpStatus.Name = "grpStatus";
            grpStatus.Size = new Size(381, 116);
            grpStatus.TabIndex = 23;
            grpStatus.TabStop = false;
            // 
            // rbReading
            // 
            rbReading.AutoSize = true;
            rbReading.Font = new Font("Segoe UI", 12F);
            rbReading.Location = new Point(13, 44);
            rbReading.Name = "rbReading";
            rbReading.Size = new Size(125, 36);
            rbReading.TabIndex = 14;
            rbReading.TabStop = true;
            rbReading.Text = "Reading";
            rbReading.UseVisualStyleBackColor = true;
            // 
            // rbTBR
            // 
            rbTBR.AutoSize = true;
            rbTBR.Font = new Font("Segoe UI", 12F);
            rbTBR.Location = new Point(13, 9);
            rbTBR.Name = "rbTBR";
            rbTBR.Size = new Size(80, 36);
            rbTBR.TabIndex = 13;
            rbTBR.TabStop = true;
            rbTBR.Text = "TBR";
            rbTBR.UseVisualStyleBackColor = true;
            // 
            // rbFinished
            // 
            rbFinished.AutoSize = true;
            rbFinished.Font = new Font("Segoe UI", 12F);
            rbFinished.Location = new Point(13, 79);
            rbFinished.Name = "rbFinished";
            rbFinished.Size = new Size(128, 36);
            rbFinished.TabIndex = 12;
            rbFinished.TabStop = true;
            rbFinished.Text = "Finished";
            rbFinished.UseVisualStyleBackColor = true;
            rbFinished.CheckedChanged += rbFinished_CheckedChanged;
            // 
            // nudRating
            // 
            nudRating.DecimalPlaces = 1;
            nudRating.Font = new Font("Segoe UI", 12F);
            nudRating.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRating.Location = new Point(217, 432);
            nudRating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nudRating.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRating.Name = "nudRating";
            nudRating.Size = new Size(381, 39);
            nudRating.TabIndex = 22;
            nudRating.TextAlign = HorizontalAlignment.Right;
            nudRating.Value = new decimal(new int[] { 5, 0, 0, 65536 });
            // 
            // cbGenre
            // 
            cbGenre.Font = new Font("Segoe UI", 12F);
            cbGenre.FormattingEnabled = true;
            cbGenre.Location = new Point(224, 249);
            cbGenre.Name = "cbGenre";
            cbGenre.Size = new Size(381, 40);
            cbGenre.TabIndex = 21;
            cbGenre.Click += cbGenre_Click;
            // 
            // cbType
            // 
            cbType.Font = new Font("Segoe UI", 12F);
            cbType.FormattingEnabled = true;
            cbType.Location = new Point(224, 192);
            cbType.Name = "cbType";
            cbType.Size = new Size(381, 40);
            cbType.TabIndex = 20;
            cbType.SelectedIndexChanged += cbType_SelectedIndexChanged;
            // 
            // nudPageCount
            // 
            nudPageCount.Font = new Font("Segoe UI", 12F);
            nudPageCount.Location = new Point(224, 140);
            nudPageCount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudPageCount.Name = "nudPageCount";
            nudPageCount.Size = new Size(381, 39);
            nudPageCount.TabIndex = 19;
            nudPageCount.TextAlign = HorizontalAlignment.Right;
            // 
            // txtAuthor
            // 
            txtAuthor.Font = new Font("Segoe UI", 12F);
            txtAuthor.Location = new Point(224, 88);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(381, 39);
            txtAuthor.TabIndex = 18;
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 12F);
            txtTitle.Location = new Point(224, 36);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(381, 39);
            txtTitle.TabIndex = 17;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 12F);
            btnUpdate.Location = new Point(137, 499);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(131, 46);
            btnUpdate.TabIndex = 24;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 12F);
            btnCancel.Location = new Point(274, 499);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(131, 46);
            btnCancel.TabIndex = 25;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnRemove
            // 
            btnRemove.Font = new Font("Segoe UI", 12F);
            btnRemove.Location = new Point(411, 499);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(131, 46);
            btnRemove.TabIndex = 26;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblAuthorPlaceholder
            // 
            lblAuthorPlaceholder.AutoSize = true;
            lblAuthorPlaceholder.BackColor = Color.FromArgb(246, 242, 234);
            lblAuthorPlaceholder.Font = new Font("Segoe UI", 12F);
            lblAuthorPlaceholder.Location = new Point(67, 90);
            lblAuthorPlaceholder.Name = "lblAuthorPlaceholder";
            lblAuthorPlaceholder.Size = new Size(218, 32);
            lblAuthorPlaceholder.TabIndex = 28;
            lblAuthorPlaceholder.Text = "Author Placeholder";
            // 
            // pnlEditForm
            // 
            pnlEditForm.BackColor = Color.FromArgb(246, 242, 234);
            pnlEditForm.BorderStyle = BorderStyle.FixedSingle;
            pnlEditForm.Controls.Add(cbType);
            pnlEditForm.Controls.Add(lblTitle);
            pnlEditForm.Controls.Add(btnRemove);
            pnlEditForm.Controls.Add(lblAuthor);
            pnlEditForm.Controls.Add(btnCancel);
            pnlEditForm.Controls.Add(lblPageCount);
            pnlEditForm.Controls.Add(btnUpdate);
            pnlEditForm.Controls.Add(lblType);
            pnlEditForm.Controls.Add(grpStatus);
            pnlEditForm.Controls.Add(lblGenre);
            pnlEditForm.Controls.Add(nudRating);
            pnlEditForm.Controls.Add(lblStatus);
            pnlEditForm.Controls.Add(cbGenre);
            pnlEditForm.Controls.Add(lblRating);
            pnlEditForm.Controls.Add(txtTitle);
            pnlEditForm.Controls.Add(nudPageCount);
            pnlEditForm.Controls.Add(txtAuthor);
            pnlEditForm.Location = new Point(57, 148);
            pnlEditForm.Name = "pnlEditForm";
            pnlEditForm.Size = new Size(660, 580);
            pnlEditForm.TabIndex = 29;
            // 
            // lblAddedDate
            // 
            lblAddedDate.AutoSize = true;
            lblAddedDate.BackColor = Color.FromArgb(246, 242, 234);
            lblAddedDate.Font = new Font("Segoe UI", 12F);
            lblAddedDate.Location = new Point(548, 90);
            lblAddedDate.Name = "lblAddedDate";
            lblAddedDate.Size = new Size(64, 32);
            lblAddedDate.TabIndex = 30;
            lblAddedDate.Text = "Date";
            // 
            // lblTitlePlaceholder
            // 
            lblTitlePlaceholder.AutoSize = true;
            lblTitlePlaceholder.Font = new Font("Segoe UI", 20F);
            lblTitlePlaceholder.Location = new Point(67, 23);
            lblTitlePlaceholder.Name = "lblTitlePlaceholder";
            lblTitlePlaceholder.Size = new Size(316, 54);
            lblTitlePlaceholder.TabIndex = 0;
            lblTitlePlaceholder.Text = "Title Placeholder";
            // 
            // EditBookForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 242, 234);
            ClientSize = new Size(790, 768);
            ControlBox = false;
            Controls.Add(lblTitlePlaceholder);
            Controls.Add(lblAddedDate);
            Controls.Add(lblAuthorPlaceholder);
            Controls.Add(lblDateAdded);
            Controls.Add(pnlEditForm);
            Name = "EditBookForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit Book";
            Load += EditBookForm_Load;
            grpStatus.ResumeLayout(false);
            grpStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRating).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPageCount).EndInit();
            pnlEditForm.ResumeLayout(false);
            pnlEditForm.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblDateAdded;
        private Label lblTitle;
        private Label lblAuthor;
        private Label lblRating;
        private Label lblStatus;
        private Label lblGenre;
        private Label lblType;
        private Label lblPageCount;
        private GroupBox grpStatus;
        private RadioButton rbReading;
        private RadioButton rbTBR;
        private RadioButton rbFinished;
        private NumericUpDown nudRating;
        private ComboBox cbGenre;
        private ComboBox cbType;
        private NumericUpDown nudPageCount;
        private TextBox txtAuthor;
        private TextBox txtTitle;
        private Button btnUpdate;
        private Button btnCancel;
        private Button btnRemove;
        private Label lblAuthorPlaceholder;
        private Panel pnlEditForm;
        private Label lblAddedDate;
        private Label lblTitlePlaceholder;
        private Panel panel2;
    }
}