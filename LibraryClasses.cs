using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.IO;

namespace WpfApp3
{
    public class Account
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class User : Account
    {
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class Department
    {
        public string Title { get; set; } = string.Empty;
    }

    public class Client : User
    {
        public string CardNumber { get; set; } = string.Empty;
        public Client() { Role = "Client"; }
    }

    public class Employee : User
    {
        public Department WorkDepartment { get; set; } = new Department();
        public string Position { get; set; } = string.Empty;
        public Employee() { Role = "Employee"; }
    }

    public class Book
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Year { get; set; }
        public string ISBN { get; set; } = string.Empty;
    }

    public class FileService
    {
        private readonly string _filePath;

        public FileService(string filePath = "books_data.txt")
        {
            _filePath = filePath;
        }

        public void SaveBooks(IEnumerable<Book> books)
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false, Encoding.UTF8))
            {
                foreach (var book in books)
                {
                    writer.WriteLine($"{book.Title}|{book.Author}|{book.Year}|{book.ISBN}");
                }
            }
        }

        public List<Book> LoadBooks()
        {
            var loadedBooks = new List<Book>();

            if (!File.Exists(_filePath))
                return loadedBooks;

            using (StreamReader reader = new StreamReader(_filePath, Encoding.UTF8))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split('|');
                    if (parts.Length == 4 && int.TryParse(parts[2], out int year))
                    {
                        loadedBooks.Add(new Book
                        {
                            Title = parts[0],
                            Author = parts[1],
                            Year = year,
                            ISBN = parts[3]
                        });
                    }
                }
            }

            return loadedBooks;
        }
    }

    public static class BookStorage
    {
        private static readonly FileService _fileService = new FileService();
        public static ObservableCollection<Book> Books { get; } = new ObservableCollection<Book>();

        static BookStorage()
        {
            LoadFromFile();
        }

        public static void LoadFromFile()
        {
            var booksFromFile = _fileService.LoadBooks();
            Books.Clear();

            if (booksFromFile.Count > 0)
            {
                foreach (var book in booksFromFile)
                {
                    Books.Add(book);
                }
            }
            else
            {
                Books.Add(new Book { Title = "Преступление и наказание", Author = "Ф. Достоевский", Year = 1866, ISBN = "978-5-389-04921-5" });
                Books.Add(new Book { Title = "Мастер и Маргарита", Author = "М. Булгаков", Year = 1967, ISBN = "978-5-17-083049-7" });
                Books.Add(new Book { Title = "1984", Author = "Дж. Оруэлл", Year = 1949, ISBN = "978-5-17-080115-2" });
                SaveToFile();
            }
        }

        public static void SaveToFile()
        {
            _fileService.SaveBooks(Books);
        }

        public static void AddBook(Book book)
        {
            Books.Add(book);
            SaveToFile();
        }

        public static void UpdateBook(Book targetBook, string title, string author, int year, string isbn)
        {
            targetBook.Title = title;
            targetBook.Author = author;
            targetBook.Year = year;
            targetBook.ISBN = isbn;
            SaveToFile();
        }
    }
}
