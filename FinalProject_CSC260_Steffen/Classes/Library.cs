using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Steffen.Classes
{
    public class Library : IStatistics
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            books.Add(book);
        }

        public bool RemoveBook(Book book)
        {
            return books.Remove(book);
        }

        public IReadOnlyList<Book> GetAllBooks()
        {
            return books.AsReadOnly();
        }

        public List<Book> FindBooks(string book)
        {
            
        }

        public List<Book> FindBooks(string ReadingStatus)
        {

        }

        public int GetTotalCount()
        {

        }

        public double GetAverageRating()
        {

        }

        public int GetCountByStatus(int ReadingStatus)
        {

        }
    }
}
