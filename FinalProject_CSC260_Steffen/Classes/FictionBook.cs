using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Steffen.Classes
{
    public class FictionBook : Book
    {
        public string Genre { get; set; }

        //Pass shared information to Book, then add genre
        public FictionBook(string title, string author, int pageCount, ReadingStatus status, double rating, string genre) : base(title, author, pageCount, status, rating)
        {
            Genre = genre;
        }

        //Fiction version of the details text
        public override string GetDetails()
        {
            return $"{Title} by {Author} | Genre: {Genre} | {PageCount} pages | Status: {Status}";
        }

        //Display and save book type
        public override string GetTypeLabel()
        {
            return "Fiction";
        }
    }
}
