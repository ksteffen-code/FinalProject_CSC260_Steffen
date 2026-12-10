using FinalProject_CSC260_Steffen.Classes;
using System.Runtime.InteropServices;

namespace FinalProject_CSC260_Steffen
{
    public partial class MainForm : Form
    {
        private Library library;
        private LibraryStorage storage;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            storage = new LibraryStorage("library.txt");
            library = storage.LoadFromFile();

            cbType.Items.Clear();
            cbType.Items.Add("Fiction");
            cbType.Items.Add("Non-Fiction");

            cbGenre.DropDownHeight = (cbGenre.ItemHeight * 4) + 2;

            cbStatusSearch.Items.Clear();
            cbStatusSearch.Items.Add("Finished");
            cbStatusSearch.Items.Add("Reading");
            cbStatusSearch.Items.Add("TBR");

            nudRating.Enabled = false;

            RefreshGrid(library.GetAllBooks());
            UpdateStatistics();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            storage.SaveToFile(library);
        }

        private void RefreshGrid(IEnumerable<Book> books)
        {
            gvLibrary.Rows.Clear();

            foreach (Book b in books)
            {
                int index = gvLibrary.Rows.Add(b.Title, b.Author, b.Status.ToString());
                gvLibrary.Rows[index].Tag = b;
            }
        }

        private void UpdateStatistics()
        {
            txtTotalBooks.Text = library.GetTotalCount().ToString();
            txtTBR.Text = library.GetCountByStatus(ReadingStatus.TBR).ToString();
            txtAvgRating.Text = library.GetAverageRating().ToString("0.0").ToString();
        }

        private Book GetSelectedBook()
        {
            if (gvLibrary.CurrentRow == null)
                return null;

            return gvLibrary.CurrentRow.Tag as Book;
        }

        /* ---- Buttons ---- */

        //Search through library
        private void btnSearch_Click(object sender, EventArgs e)
        {
            //Books matching title or author
            List<Book> results = library.FindBooks(txtTitleOrAuthorSearch.Text);

            //Status search
            if (cbStatusSearch.SelectedIndex >= 0)
            {
                ReadingStatus status = (ReadingStatus)cbStatusSearch.SelectedIndex;
                List<Book> statusMatches = library.FindBooks(status);

                List<Book> filtered = new List<Book>();

                foreach (Book b in results)
                {
                    if (b.Status == status)
                        filtered.Add(b);
                }

                results = filtered;
            }

            RefreshGrid(results);
        }

        //Clear search of library
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            cbStatusSearch.SelectedIndex = -1;
            cbStatusSearch.Text = "Status";
            txtTitleOrAuthorSearch.Clear();
            RefreshGrid(library.GetAllBooks());
        }

        private void btnAdd_Click(object sender, EventArgs e)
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
                if(b.Title.ToLower() == txtTitle.Text.ToLower() && 
                   b.Author.ToLower() == txtAuthor.Text.ToLower())
                {
                    DialogResult result = MessageBox.Show("This book is already in your library. Do you want to add again?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    
                    if (result == DialogResult.No)
                        return;

                    break;
                }
            }

            //Radio button status
            ReadingStatus status = ReadingStatus.TBR;
            if (rbFinished.Checked) status = ReadingStatus.Finished;
            else if (rbReading.Checked) status = ReadingStatus.Reading;

            //Only count rating if book is finished
            double rating = 0;
            if (rbFinished.Checked)
                rating = (double)nudRating.Value;

            int pages = (int)nudPageCount.Value;

            Book book;

            if (cbType.Text == "Fiction")
            {
                book = new FictionBook(txtTitle.Text, txtAuthor.Text, pages, status, rating, cbGenre.Text);
            }
            else
            {
                book = new NonFictionBook(txtTitle.Text, txtAuthor.Text, pages, status, rating, cbGenre.Text);
            }

            library.AddBook(book);

            RefreshGrid(library.GetAllBooks());
            UpdateStatistics();
            btnClear_Click(sender, e); //Clear form after added
        }

        //Clear adding book form
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            nudPageCount.Value = 0;
            cbType.SelectedIndex = -1;
            lblGenre.Text = "Genre:";
            cbGenre.Items.Clear();
            cbGenre.Text = "";
            rbFinished.Checked = false;
            rbReading.Checked = false;
            rbTBR.Checked = false;
            nudRating.Value = 5;
        }

        //Edit the selected book
        private void btnEdit_Click(object sender, EventArgs e)
        {
            Book selected = GetSelectedBook();
            if (selected == null)
            {
                MessageBox.Show("Please select a book to edit.");
                return;
            }

            EditBookForm editForm = new EditBookForm(selected, library);
            editForm.ShowDialog();

            if (editForm.WasRemoved)
                library.RemoveBook(selected);

            RefreshGrid(library.GetAllBooks());
            UpdateStatistics();
        }

        //Double click row to edit
        private void gvLibrary_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnEdit_Click(sender, e);
        }

        //Remove book from library
        private void btnRemove_Click(object sender, EventArgs e)
        {
            Book selected = GetSelectedBook();
            if (selected == null) return;

            var result = MessageBox.Show($"Do you want to remove '{selected.Title}'?\n\nYou cannot undo this action.", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                library.RemoveBook(selected);
                RefreshGrid(library.GetAllBooks());
                UpdateStatistics();
            }
        }

        //Genre or Subject
        private void cbType_SelectedIndexChanged(object sender, EventArgs e)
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
