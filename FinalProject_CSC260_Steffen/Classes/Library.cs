using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FinalProject_CSC260_Steffen.Classes
{
    public class Library : IStatistics
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public bool RemoveBook(Book book)
        {
            return books.Remove(book);
        }

        public IReadOnlyList<Book> GetAllBooks()
        {
            return books;
        }

        
        public List<Book> FindBooks(string searchText)
        {
            List<Book> bookResult = new List<Book>();

            searchText = searchText.ToLower();

            foreach (Book b in books)
            {
               if (b.Title.ToLower().Contains(searchText.ToLower()) || b.Author.ToLower().Contains(searchText.ToLower()))
                    bookResult.Add(b);
            }

            return bookResult;
        }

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

        public int GetTotalCount()
        {
            return books.Count;
        }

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

            if (count == 0)
                return 0;
            else
                return total / count;
        }

        public int GetCountByStatus(ReadingStatus status)
        {
            int bookStatusTotal = 0;

            foreach (Book b in books)
            {
                if (b.Status == status)
                    bookStatusTotal++;
            }

            return bookStatusTotal;
        }
    }
}
