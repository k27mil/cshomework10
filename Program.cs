using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cshomework10
{
    class Book
    {
        public string Title;
        public string Author;
        public string Publisher;

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }

        public override string ToString()
        {
            return Title + " | " + Author + " | " + Publisher;
        }
    }

    delegate int BookComparison(Book a, Book b);

    class BookCollection
    {
        private Book[] books;

        public BookCollection(Book[] books)
        {
            this.books = books;
        }

        public void Sort(BookComparison compare)
        {
            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - 1 - i; j++)
                {
                    if (compare(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }

        public void Print()
        {
            foreach (Book book in books)
            {
                Console.WriteLine(book);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Book[] books =
            {
            new Book("Мастер и Маргарита", "Булгаков", "Эксмо"),
            new Book("Война и мир", "Толстой", "АСТ"),
            new Book("Преступление и наказание", "Достоевский", "Азбука")
        };
            BookCollection collection = new BookCollection(books);

            Console.WriteLine("Сортировка по названию:");
            collection.Sort(new BookComparison(CompareByTitle));
            collection.Print();

            Console.WriteLine("Сортировка по автору:");
            collection.Sort(new BookComparison(CompareByAuthor));
            collection.Print();

            Console.WriteLine("Сортировка по издательству:");
            collection.Sort(new BookComparison(CompareByPublisher));
            collection.Print();
        }

        static int CompareByTitle(Book a, Book b)
        {
            return string.Compare(a.Title, b.Title);
        }

        static int CompareByAuthor(Book a, Book b)
        {
            return string.Compare(a.Author, b.Author);
        }

        static int CompareByPublisher(Book a, Book b)
        {
            return string.Compare(a.Publisher, b.Publisher);
        }
    }

}
