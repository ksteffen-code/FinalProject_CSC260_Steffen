using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Steffen.Classes
{
    public abstract class Book
    {
        //Only changed through Rating property
        private double _rating;

        //Information shared by every book
        public string Title { get; set;  }
        public string Author { get; set; }
        public int PageCount { get; set; }
        public DateTime DateAdded { get; set; }
        public ReadingStatus Status { get; set; }

        //Throw error if rating is not between 0 and 5
        public double Rating
        {
            get { return _rating; }
            set
            {
                if (value < 0 || value > 5) 
                    throw new ArgumentOutOfRangeException();
                _rating = value;
            }
        }

        //Constructor - set information shared
        protected Book(string title, string author, int pageCount, ReadingStatus status, double rating)
        {
            Title = title;
            Author = author;
            PageCount = pageCount;
            Status = status;
            Rating = rating;
            DateAdded = DateTime.Now; //Set when book is created
        }

        //Polymorphism - subclass write own version
        public abstract string GetDetails();
        public abstract string GetTypeLabel();

    }
}
