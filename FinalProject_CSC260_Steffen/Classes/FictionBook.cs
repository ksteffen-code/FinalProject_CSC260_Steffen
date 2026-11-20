using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Steffen.Classes
{
    public class FictionBook : Book
    {
        public string Genre { get; set; }

        public FictionBook(string title, string author, int pageCount, ReadingStatus status, double rating, string genre) : base(title, author, pageCount, status, rating)
        {
            Genre = genre;
        }

        public override string GetDetails()
        {
            return $"{Title} by {Author} | Genre: {Genre} | {PageCount} pages | Status: {Status}";
        }

        public override string GetTypeLabel()
        {
            return "Fiction";
        }
    }
}
