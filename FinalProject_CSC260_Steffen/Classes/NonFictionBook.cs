using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FinalProject_CSC260_Steffen.Classes
{
    public class NonFictionBook : Book
    {
        public string Subject { get; set; }

        //Pass shared information to Book, then add subject
        public NonFictionBook(string title, string author, int pageCount, ReadingStatus status, double rating, string subject) : base(title, author, pageCount, status, rating)
        {
            Subject = subject;
        }

        //Non-fiction version of the details text
        public override string GetDetails()
        {
            return $"{Title} by {Author} | Subject: {Subject} | {PageCount} pages | Status: {Status}";
        }

        //Display and save book type
        public override string GetTypeLabel()
        {
            return "Non-Fiction";
        }
    }
}
