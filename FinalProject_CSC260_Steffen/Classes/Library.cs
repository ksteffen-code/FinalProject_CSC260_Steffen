using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FinalProject_CSC260_Steffen.Classes
{
    public class Library : IStatistics
    {
        //Encapsulation
        private List<Book> books = new List<Book>();

        //Add book to library
        public void AddBook(Book book)
        {
            books.Add(book);
        }

        //Remove book, returns true if found and removed
        public bool RemoveBook(Book book)
        {
            return books.Remove(book);
        }

        //Returns books as read-only
        public IReadOnlyList<Book> GetAllBooks()
        {
            return books;
        }

        //Search by title or author
        public List<Book> FindBooks(string searchText)
        {
            List<Book> bookResult = new List<Book>();

            searchText = searchText.ToLower(); //not case sensitive

            foreach (Book b in books)
            {
               if (b.Title.ToLower().Contains(searchText.ToLower()) || b.Author.ToLower().Contains(searchText.ToLower()))
                    bookResult.Add(b); //contains part of text
            }

            return bookResult;
        }

        //Search by reading status
        public List<Book> FindBooks(ReadingStatus status)
        {
            List<Book> bookResult = new List<Book>();

            foreach (Book b in books)
            {
                if(b.Status == status)
                    bookResult.Add(b);
            }

            return bookResult;
        }

        //Total number of books in library
        public int GetTotalCount()
        {
            return books.Count;
        }

        //Average rating, only count finished books
        public double GetAverageRating()
        {
            double total = 0;
            int count = 0;

            foreach (Book b in books)
            {
                if (b.Status == ReadingStatus.Finished && b.Rating > 0)
                { 
                    total += b.Rating;
                    count++;
                }
            }

            //No dividing by zero
            if (count == 0)
                return 0;
            else
                return total / count;
        }

        //Number of TBR books
        public int GetCountByStatus(ReadingStatus status)
        {
            int count = 0;

            foreach (Book b in books)
            {
                if (b.Status == status)
                    count++;
            }

            return count;
        }
    }
}
