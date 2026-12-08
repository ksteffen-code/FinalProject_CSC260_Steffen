using FinalProject_CSC260_Steffen.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProject_CSC260_Steffen
{
    public partial class EditBookForm : Form
    {
        private Book bookToEdit;
        public bool WasRemoved { get; private set; }
        public EditBookForm(Book selected)
        {
            InitializeComponent();
            bookToEdit = selected;
        }

        private void EditBookForm_Load(object sender, EventArgs e)
        {
            //Update the placeholder text to book selected to edit
            lblTitlePlaceholder.Text = bookToEdit.Title;
            lblAuthorPlaceholder.Text = bookToEdit.Author;

            //Fill in already provided information
            txtTitle.Text = bookToEdit.Title;
            txtAuthor.Text = bookToEdit.Author;
            nudPageCount.Value = bookToEdit.PageCount;

            //Display genre or subject
            if (bookToEdit is FictionBook)
            {
                lblGenre.Text = "Genre:";
                cbGenre.Text = ((FictionBook)bookToEdit).Genre;
            }
            else
            {
                lblGenre.Text = "Subject:";
                cbGenre.Text = ((NonFictionBook)bookToEdit).Subject;
            }

            //Status
            if (bookToEdit.Status == ReadingStatus.Finished)
                rbFinished.Checked = true;
            else if (bookToEdit.Status == ReadingStatus.Reading)
                rbReading.Checked = true;
            else
                rbTBR.Checked = true;

            //Rating only when finished
            if (bookToEdit.Rating > 0)
                nudRating.Value = (decimal)bookToEdit.Rating;
            else
                nudRating.Value = 5;

            //Adjust rating on/off when status changes
            rbFinished.CheckedChanged += (s, ev) => nudRating.Enabled = rbFinished.Checked;

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //Validate input
            if (txtTitle.Text == "" || txtAuthor.Text == "")
            {
                MessageBox.Show("Please enter a title and author.");
                return;
            }

            //Update changed text or values
            bookToEdit.Title = txtTitle.Text;
            bookToEdit.Author = txtAuthor.Text;
            bookToEdit.PageCount = (int)nudPageCount.Value;

            if ((bookToEdit is FictionBook))
                ((FictionBook)bookToEdit).Genre = cbGenre.Text;
            else
                ((NonFictionBook)bookToEdit).Subject = cbGenre.Text;

            if (rbFinished.Checked)
            {
                bookToEdit.Status = ReadingStatus.Finished;
                bookToEdit.Rating = (double)nudRating.Value;
            }
            else 
            {
                if (rbReading.Checked)
                    bookToEdit.Status = ReadingStatus.Reading;
                else 
                    bookToEdit.Status = ReadingStatus.TBR;

                bookToEdit.Rating = 0;
            }

            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show($"Do you want to remove '{bookToEdit.Title}'?\n\nYou cannot undo this action.", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                WasRemoved = true;
                Close();
            }
            
        }

        
    }
}
