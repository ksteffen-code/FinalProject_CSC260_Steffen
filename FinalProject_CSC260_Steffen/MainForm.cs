using FinalProject_CSC260_Steffen.Classes;
using System.Runtime.InteropServices;

namespace FinalProject_CSC260_Steffen
{
    public partial class MainForm : Form
    {
        private Library library;
        private LibraryStorage storage;
        //storage = new LibraryStorage("library.json");
        //library = storage.LoadFromFile();

        //stroage.SaveToFile(library);

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void RefreshGrid(IEnumerable<Book>books)
        {
            gvLibrary.Rows.Clear();

            foreach (Book b in books)
            {
                int index = gvLibrary.Rows.Add(b.Title, b.Author, b.Status.ToString());
            }
        }

        private void UpdateStatistics()
        {

        }

        /*private Book GetSelectedBook()
        {
            
        }*/

        //Buttons
        private void btnSearch_Click(object sender, EventArgs e)
        {
            
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            cbStatusSearch.Text = "Status";
            txtTitleOrAuthorSearch.Clear();
            RefreshGrid(library.GetAllBooks());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            RefreshGrid(library.GetAllBooks());
            UpdateStatistics();
            btnClear_Click(sender, e); //Clear form after added
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            nudPageCount.Value = 0;
            cbType.Text = "";
            cbGenre.Text = "";
            rbFinished.Checked = false;
            rbReading.Checked = false;
            rbTBR.Checked = false;
            nudRating.Value = 5;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            //Book selected = GetSelectedBook();
            /*if (selected == null) return;

            var result = MessageBox.Show($"Remove '{selected.Title}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                library.RemoveBook(selected);
                RefreshGrid(library.GetAllBooks());
                UpdateStatistics();
            }
*/        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            //Book selected = GetSelectedBook();
            //if (selected == null) return;

            //OPEN IN EDITBOOK FORM
        }

        //Genre or Subject
        private void cbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        //Only add rating if finished
        private void rbFinished_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFinished.Checked)
                nudRating.Enabled = true;
            else nudRating.Enabled = false;
        }

    }
}
