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
        private Library library;
        public bool WasRemoved { get; private set; }
        public EditBookForm(Book selected, Library library)
        {
            InitializeComponent();
            bookToEdit = selected;
            this.library = library;
        }

        private void EditBookForm_Load(object sender, EventArgs e)
        {
            //Update the placeholder text to book selected to edit and date added
            lblTitlePlaceholder.Text = bookToEdit.Title;
            lblAuthorPlaceholder.Text = bookToEdit.Author;
            lblAddedDate.Text = bookToEdit.DateAdded.ToShortDateString();

            //Fill in already provided information
            txtTitle.Text = bookToEdit.Title;
            txtAuthor.Text = bookToEdit.Author;
            nudPageCount.Value = bookToEdit.PageCount;

            //Fill in type & genre/subject
            cbType.Items.Clear();
            cbType.Items.Add("Fiction");
            cbType.Items.Add("Non-Fiction");
            cbType.SelectedItem = bookToEdit.GetTypeLabel();

            FillGenreList(bookToEdit.GetTypeLabel());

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

            nudRating.Enabled = rbFinished.Checked;

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //Validate input -- all information put in
            if (txtAuthor.Text == "" || txtTitle.Text == "" || cbType.SelectedIndex < 0 || cbGenre.Text == "" || nudPageCount.Value == 0 || (!rbFinished.Checked && !rbReading.Checked && !rbTBR.Checked))
            {
                MessageBox.Show("Please enter all information");
                return;
            }

            //Not a duplicate
            foreach (Book b in library.GetAllBooks())
            {
                if (b.Title.ToLower() == txtTitle.Text.ToLower() &&
                   b.Author.ToLower() == txtAuthor.Text.ToLower())
                {
                    DialogResult result = MessageBox.Show("Another book with this title is already in your library. Do you still want to save?", "Confirm", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.No)
                        return;

                    break;
                }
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

        //Cancel book
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        //Remove book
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

        //Genre or Subject
        private void FillGenreList(string type)
        {
            cbGenre.Items.Clear();

            if (cbType.Text == "Fiction")
            {
                lblGenre.Text = "Genre:";
                cbGenre.Text = "";
                cbGenre.Items.AddRange(new string[] { "Fantasy", "Thriller", "Mystery", "Romance", "Historical Fiction", "Contemporary", "Science Fiction", "Action & Adventure" });
            }
            else
            {
                lblGenre.Text = "Subject:";
                cbGenre.Text = "";
                cbGenre.Items.AddRange(new string[] { "Travel", "Memoir/Autobiography", "Biography", "History", "Mythology", "Science", "Home & Garden", "Food, Crafts & Hobbies" });
            }
        }

        private void cbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillGenreList(cbType.Text);
            cbGenre.Text = "";
        }

        //Only add rating if finished
        private void rbFinished_CheckedChanged(object sender, EventArgs e)
        {
            nudRating.Enabled = rbFinished.Checked;
        }

        //Ensure type is selected before being able to select genre/subject
        private void cbGenre_Click(object sender, EventArgs e)
        {
            if (cbType.Text == "")
            {
                MessageBox.Show("Please select your book type first");
            }
        }
    }
}
