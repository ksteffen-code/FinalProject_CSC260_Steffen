using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FinalProject_CSC260_Steffen.Classes
{
    public class NonFictionBook : Book
    {
        public string Subject { get; set; }

        public NonFictionBook(string title, string author, int pageCount, ReadingStatus status, double rating, string subject) : base(title, author, pageCount, status, rating)
        {
            Subject = subject;
        }

        public override string GetDetails()
        {
            return $"{Title} by {Author} | Subject: {Subject} | {PageCount} pages | Status: {Status}";
        }

        public override string GetTypeLabel()
        {
            return "Non-Fiction";
        }
    }
}
