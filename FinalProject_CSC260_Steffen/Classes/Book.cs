using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Steffen.Classes
{
    public abstract class Book
    {
        private double _rating;

        public string Title { get; set;  }
        public string Author { get; set; }
        public int PageCount { get; set; }
        public DateTime DateAdded { get; private set; }
        public ReadingStatus Status { get; set; }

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

        protected Book(string title, string author, int pageCount, ReadingStatus status, double rating)
        {
            Title = title;
            Author = author;
            PageCount = pageCount;
            Status = status;
            Rating = rating;
            DateAdded = DateTime.Now;
        }

        public abstract string GetDetails();
        public abstract string GetTypeLabel();

    }
}
