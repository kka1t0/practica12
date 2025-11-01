using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica12
{
    internal class Book
    {
        private readonly string isbn;
        private string title;
        private string author;
        public string Author
        {
            get { return author; }
            set { author = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public Book(string isbn, string title, string author)
        {
            this.isbn = isbn;
            Title = title;
            Author = author;
        }

        public void BookInfo()
        {
            Console.WriteLine($"ISBN: {isbn}\nНазвание: {Title}\nАвтор: {Author}");
        }
    }
}
