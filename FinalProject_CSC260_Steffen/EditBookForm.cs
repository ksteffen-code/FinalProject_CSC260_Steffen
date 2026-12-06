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
        public EditBookForm(Book selected)
        {
            InitializeComponent();
        }
        private Book bookToEdit;

        public bool WasRemoved { get; internal set; }

        /*public bool WasRemoved(Book book)
{

}*/



        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            //return books.Remove(book);
        }

        private void EditBookForm_Load(object sender, EventArgs e)
        {
            lblTitlePlaceholder.Text = lblTitle.Text;
            lblAuthorPlaceholder.Text = lblAuthor.Text;

            //lblTitle.Text = ;
            //lblAuthor.Text = ;
            //nudPageCount.Value = ;
            //cbType = ;
            //cbGenre = ;
            //grpStatus = ;
            //nudRating = ;

        }
    }
}
