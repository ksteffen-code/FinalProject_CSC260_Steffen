using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Steffen.Classes
{
    public class LibraryStorage
    {
        private string filePath;

        public LibraryStorage(string filePath) 
        { 
            this.filePath = filePath; 
        }

        public void SaveToFile(Library library) 
        { 
            List<string> lines = new List<string>();

            foreach (Book b in library.GetAllBooks())
            {
                string extra = "";
                if (b is FictionBook fb) extra = fb.Genre;
                else if (b is NonFictionBook nb) extra = nb.Subject;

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

        public Library LoadFromFile() 
        { 

        }

    }
}
