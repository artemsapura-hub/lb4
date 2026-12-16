using System;
using System.Collections.Generic;

namespace LibraryApp
{
    class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; } = true;

        public Book(int id, string title, string author)
        {
            Id = id;
            Title = title;
            Author = author;
        }
    }

    class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();

        public User(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    class Library
    {
        public List<Book> Books { get; set; } = new List<Book>();
        public List<User> Users { get; set; } = new List<User>();

        public void AddBook(Book book)
        {
            Books.Add(book);
        }

        public void AddUser(User user)
        {
            Users.Add(user);
        }

        public void BorrowBook(int bookId, int userId)
        {
            Book book = Books.Find(b => b.Id == bookId);
            User user = Users.Find(u => u.Id == userId);

            if (book == null || user == null)
            {
                Console.WriteLine("Книгу або користувача не знайдено.");
                return;
            }

            if (!book.IsAvailable)
            {
                Console.WriteLine($"Книга \"{book.Title}\" вже зайнята.");
                return;
            }

            book.IsAvailable = false;
            user.BorrowedBooks.Add(book);
            Console.WriteLine($"Книгу \"{book.Title}\" видано користувачу {user.Name}.");
        }

        public void ReturnBook(int bookId, int userId)
        {
            Book book = Books.Find(b => b.Id == bookId);
            User user = Users.Find(u => u.Id == userId);

            if (book == null || user == null || !user.BorrowedBooks.Contains(book))
            {
                Console.WriteLine("Неможливо повернути книгу.");
                return;
            }

            book.IsAvailable = true;
            user.BorrowedBooks.Remove(book);
            Console.WriteLine($"Користувач {user.Name} повернув книгу \"{book.Title}\".");
        }

        public void ShowAvailableBooks()
        {
            Console.WriteLine("\nДоступні книги:");
            foreach (Book book in Books)
            {
                if (book.IsAvailable)
                {
                    Console.WriteLine($"- [{book.Id}] {book.Title} ({book.Author})");
                }
            }
        }

        public void ShowBorrowedBooks()
        {
            Console.WriteLine("\nКниги в оренді:");
            foreach (Book book in Books)
            {
                if (!book.IsAvailable)
                {
                    Console.WriteLine($"- [{book.Id}] {book.Title} ({book.Author})");
                }
            }
        }

        public void ShowAllBooks()
        {
            Console.WriteLine("\nУсі книги:");
            foreach (Book book in Books)
            {
                string status = book.IsAvailable ? "Доступна" : "В оренді";
                Console.WriteLine($"- [{book.Id}] {book.Title} ({book.Author}) — {status}");
            }
        }

        public void ShowUsers()
        {
            Console.WriteLine("\nКористувачі:");
            foreach (User user in Users)
            {
                Console.WriteLine($"- [{user.Id}] {user.Name}, книг в оренді: {user.BorrowedBooks.Count}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Library library = new Library();

            library.AddBook(new Book(1, "1984", "Джордж Орвелл"));
            library.AddBook(new Book(2, "Майстер і Маргарита", "Михайло Булгаков"));
            library.AddBook(new Book(3, "Гаррі Поттер", "Джоан Роулінг"));

            library.AddUser(new User(1, "Андрій"));
            library.AddUser(new User(2, "Олена"));

            library.ShowAvailableBooks();
            library.BorrowBook(1, 1);
            library.BorrowBook(1, 2);
            library.ReturnBook(1, 1);
            library.ShowAvailableBooks();
            library.ShowBorrowedBooks();
            library.ShowUsers();
            library.ShowAllBooks();
        }
    }
}