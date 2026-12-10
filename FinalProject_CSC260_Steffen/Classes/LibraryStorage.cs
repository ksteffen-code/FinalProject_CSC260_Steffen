using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Steffen.Classes
{
    public class LibraryStorage
    {
        private string filePath;

        //File name/location when storage object is created
        public LibraryStorage(string filePath) 
        { 
            this.filePath = filePath; 
        }

        //Add every book in library to file
        public void SaveToFile(Library library) 
        { 
            List<string> lines = new List<string>();

            foreach (Book b in library.GetAllBooks())
            {
                //Genre or Subject
                string extra = "";
                if (b is FictionBook) 
                    extra = ((FictionBook)b).Genre;
                else if (b is NonFictionBook) 
                    extra = ((NonFictionBook)b).Subject;

                //Type | title | author | pages | status | rating | genre/subject | date added
                string line = string.Join("|",
                    b.GetTypeLabel(),
                    b.Title,
                    b.Author,
                    b.PageCount,
                    b.Status,
                    b.Rating.ToString(),
                    extra,
                    b.DateAdded.ToString("o"));
                lines.Add(line);
            }

            File.WriteAllLines(filePath, lines);
        }

        //Reads file and rebuilds the library
        public Library LoadFromFile() 
        {
            Library library = new Library();

            if (!File.Exists(filePath))
                return library;

            foreach (string line in File.ReadAllLines(filePath))
            {
                //Split back to separate values
                string[] p = line.Split('|');
                int pages = int.Parse(p[3]);
                ReadingStatus status = Enum.Parse<ReadingStatus>(p[4]);
                double rating = double.Parse(p[5]);

                Book book;
                if (p[0] == "Fiction")
                    book = new FictionBook(p[1], p[2], pages, status, rating, p[6]);
                else
                    book = new NonFictionBook(p[1], p[2], pages, status, rating, p[6]);
                
                //Original date instead of current date
                book.DateAdded = DateTime.Parse(p[7]);
                library.AddBook(book);
            }

            return library;
        }

    }
}
