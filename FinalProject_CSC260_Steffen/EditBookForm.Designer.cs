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
            lblTitlePlaceholder = new Label();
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
            dateTimePicker1 = new DateTimePicker();
            lblAuthorPlaceholder = new Label();
            grpStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRating).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPageCount).BeginInit();
            SuspendLayout();
            // 
            // lblTitlePlaceholder
            // 
            lblTitlePlaceholder.AutoSize = true;
            lblTitlePlaceholder.Font = new Font("Bookman Old Style", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitlePlaceholder.Location = new Point(52, 23);
            lblTitlePlaceholder.Name = "lblTitlePlaceholder";
            lblTitlePlaceholder.Size = new Size(343, 45);
            lblTitlePlaceholder.TabIndex = 0;
            lblTitlePlaceholder.Text = "Title Placeholder";
            // 
            // lblDateAdded
            // 
            lblDateAdded.AutoSize = true;
            lblDateAdded.Location = new Point(60, 153);
            lblDateAdded.Name = "lblDateAdded";
            lblDateAdded.Size = new Size(112, 25);
            lblDateAdded.TabIndex = 1;
            lblDateAdded.Text = "Date Added:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(121, 232);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(48, 25);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Title:";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(98, 274);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(71, 25);
            lblAuthor.TabIndex = 3;
            lblAuthor.Text = "Author:";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(105, 559);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(67, 25);
            lblRating.TabIndex = 11;
            lblRating.Text = "Rating:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(105, 444);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(64, 25);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status:";
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(107, 401);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(62, 25);
            lblGenre.TabIndex = 9;
            lblGenre.Text = "Genre:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(116, 358);
            lblType.Name = "lblType";
            lblType.Size = new Size(53, 25);
            lblType.TabIndex = 8;
            lblType.Text = "Type:";
            // 
            // lblPageCount
            // 
            lblPageCount.AutoSize = true;
            lblPageCount.Location = new Point(62, 318);
            lblPageCount.Name = "lblPageCount";
            lblPageCount.Size = new Size(107, 25);
            lblPageCount.TabIndex = 7;
            lblPageCount.Text = "Page Count:";
            // 
            // grpStatus
            // 
            grpStatus.Controls.Add(rbReading);
            grpStatus.Controls.Add(rbTBR);
            grpStatus.Controls.Add(rbFinished);
            grpStatus.Location = new Point(192, 431);
            grpStatus.Name = "grpStatus";
            grpStatus.Size = new Size(264, 116);
            grpStatus.TabIndex = 23;
            grpStatus.TabStop = false;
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
            // 
            // nudRating
            // 
            nudRating.Location = new Point(192, 556);
            nudRating.Name = "nudRating";
            nudRating.Size = new Size(264, 31);
            nudRating.TabIndex = 22;
            // 
            // cbGenre
            // 
            cbGenre.FormattingEnabled = true;
            cbGenre.Location = new Point(192, 398);
            cbGenre.Name = "cbGenre";
            cbGenre.Size = new Size(264, 33);
            cbGenre.TabIndex = 21;
            // 
            // cbType
            // 
            cbType.FormattingEnabled = true;
            cbType.Location = new Point(192, 355);
            cbType.Name = "cbType";
            cbType.Size = new Size(264, 33);
            cbType.TabIndex = 20;
            // 
            // nudPageCount
            // 
            nudPageCount.Location = new Point(192, 316);
            nudPageCount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudPageCount.Name = "nudPageCount";
            nudPageCount.Size = new Size(264, 31);
            nudPageCount.TabIndex = 19;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(192, 274);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(264, 31);
            txtAuthor.TabIndex = 18;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(192, 232);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(264, 31);
            txtTitle.TabIndex = 17;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(64, 618);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 24;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(196, 618);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 25;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(324, 618);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(112, 34);
            btnRemove.TabIndex = 26;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Enabled = false;
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(300, 148);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(156, 31);
            dateTimePicker1.TabIndex = 27;
            // 
            // lblAuthorPlaceholder
            // 
            lblAuthorPlaceholder.AutoSize = true;
            lblAuthorPlaceholder.Font = new Font("Bookman Old Style", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAuthorPlaceholder.Location = new Point(57, 85);
            lblAuthorPlaceholder.Name = "lblAuthorPlaceholder";
            lblAuthorPlaceholder.Size = new Size(274, 33);
            lblAuthorPlaceholder.TabIndex = 28;
            lblAuthorPlaceholder.Text = "Author Placeholder";
            // 
            // EditBookForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(526, 707);
            Controls.Add(lblAuthorPlaceholder);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnRemove);
            Controls.Add(btnCancel);
            Controls.Add(btnUpdate);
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
            Controls.Add(lblDateAdded);
            Controls.Add(lblTitlePlaceholder);
            Name = "EditBookForm";
            Text = "Edit Book";
            Load += EditBookForm_Load;
            grpStatus.ResumeLayout(false);
            grpStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRating).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPageCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitlePlaceholder;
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
        private DateTimePicker dateTimePicker1;
        private Label lblAuthorPlaceholder;
    }
}