using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace LibraryDbFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LibreryEntities db = new LibreryEntities();
            Author author = new Author
            {
                FirstName = "Isaac",
                LastName = "Azimov"
            };
            AddAuthor(author);
            GetAllAuthors();

            Console.WriteLine("\n=== Работа с таблицами ===");
            Console.WriteLine("1 - Авторы");
            Console.WriteLine("2 - Книги");
            Console.WriteLine("3 - Издатели");
            Console.WriteLine("Выберите вкладку (1-3):");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ManageAuthors();
                    break;
                case "2":
                    ManageBooks();
                    break;
                case "3":
                    ManagePublishers();
                    break;
                default:
                    Console.WriteLine("Некорректный выбор");
                    break;
            }
        }

        static void ManageAuthors()
        {
            Console.WriteLine("\n-- Работа с авторами --");
            GetAllAuthors();

            Console.WriteLine("Добавить нового автора? (да/нет):");
            if (Console.ReadLine().ToLower() == "да")
            {
                Console.WriteLine("Введите имя:");
                string firstName = Console.ReadLine();
                Console.WriteLine("Введите фамилию:");
                string lastName = Console.ReadLine();

                Author newAuthor = new Author { FirstName = firstName, LastName = lastName };
                AddAuthor(newAuthor);
            }

            Console.WriteLine("Удалить автора по фамилии? (введите фамилию или пропустите):");
            string lastNameToDelete = Console.ReadLine();
            if (!string.IsNullOrEmpty(lastNameToDelete))
            {
                DeleteAuthorByLastName(lastNameToDelete);
            }
        }

        static void ManageBooks()
        {
            Console.WriteLine("\n-- Работа с книгами --");
            GetAllBooks();

            Console.WriteLine("Добавить новую книгу? (да/нет):");
            if (Console.ReadLine().ToLower() == "да")
            {
                Console.WriteLine("Введите название книги:");
                string title = Console.ReadLine();

                Book newBook = new Book { Title = title };
                AddBook(newBook);
            }

            Console.WriteLine("Удалить книгу по названию? (введите название или пропустите):");
            string titleToDelete = Console.ReadLine();
            if (!string.IsNullOrEmpty(titleToDelete))
            {
                DeleteBookByTitle(titleToDelete);
            }
        }

        static void ManagePublishers()
        {
            Console.WriteLine("\n-- Работа с издателями --");
            GetAllPublishers();

            Console.WriteLine("Добавить нового издателя? (да/нет):");
            if (Console.ReadLine().ToLower() == "да")
            {
                Console.WriteLine("Введите название издателя:");
                string publisherName = Console.ReadLine();

                Publisher newPublisher = new Publisher { PublisherName = publisherName };
                AddPublisher(newPublisher);
            }

            Console.WriteLine("Удалить издателя по названию? (введите название или пропустите):");
            string publisherToDelete = Console.ReadLine();
            if (!string.IsNullOrEmpty(publisherToDelete))
            {
                DeletePublisherByName(publisherToDelete);
            }
        }

        public class LibreryEntities : DbContext
        {
            public LibreryEntities() : base("name=LibreryEntities") { }

            protected override void OnModelCreating(DbModelBuilder modelBuilder)
            {
                throw new UnintentionalCodeFirstException();
            }

            public DbSet<Author> Author { get; set; }
            public DbSet<Book> Book { get; set; }
            public DbSet<Publisher> Publisher { get; set; }
        }

        static void AddAuthor(Author author)
        {
            using (var db = new LibreryEntities())
            {
                db.Author.Add(author);
                db.SaveChanges();
                Console.WriteLine("Автор добавлен: " + author.LastName);
            }
        }

        static void GetAllAuthors()
        {
            using (var db = new LibreryEntities())
            {
                var authors = db.Author.ToList();
                Console.WriteLine("Список авторов:");
                foreach (var a in authors)
                {
                    Console.WriteLine($"{a.FirstName} {a.LastName}");
                }
            }
        }

        static void DeleteAuthorByLastName(string lastName)
        {
            using (var db = new LibreryEntities())
            {
                var author = db.Author.FirstOrDefault(a => a.LastName == lastName);
                if (author != null)
                {
                    db.Author.Remove(author);
                    db.SaveChanges();
                    Console.WriteLine($"Автор {lastName} удален.");
                }
                else
                {
                    Console.WriteLine($"Автор с фамилией {lastName} не найден.");
                }
            }
        }

        static void AddBook(Book book)
        {
            using (var db = new LibreryEntities())
            {
                db.Book.Add(book);
                db.SaveChanges();
                Console.WriteLine($"Книга '{book.Title}' добавлена.");
            }
        }

        static void GetAllBooks()
        {
            using (var db = new LibreryEntities())
            {
                var books = db.Book.ToList();
                Console.WriteLine("Список книг:");
                foreach (var b in books)
                {
                    Console.WriteLine($"{b.Title}");
                }
            }
        }

        static void DeleteBookByTitle(string title)
        {
            using (var db = new LibreryEntities())
            {
                var book = db.Book.FirstOrDefault(b => b.Title == title);
                if (book != null)
                {
                    db.Book.Remove(book);
                    db.SaveChanges();
                    Console.WriteLine($"Книга '{title}' удалена.");
                }
                else
                {
                    Console.WriteLine($"Книга с названием '{title}' не найдена.");
                }
            }
        }

        static void AddPublisher(Publisher publisher)
        {
            using (var db = new LibreryEntities())
            {
                db.Publisher.Add(publisher);
                db.SaveChanges();
                Console.WriteLine($"Издатель '{publisher.PublisherName}' добавлен.");
            }
        }

        static void GetAllPublishers()
        {
            using (var db = new LibreryEntities())
            {
                var publishers = db.Publisher.ToList();
                Console.WriteLine("Список издателей:");
                foreach (var p in publishers)
                {
                    Console.WriteLine($"{p.PublisherName}");
                }
            }
        }

        static void DeletePublisherByName(string publisherName)
        {
            using (var db = new LibreryEntities())
            {
                var publisher = db.Publisher.FirstOrDefault(p => p.PublisherName == publisherName);
                if (publisher != null)
                {
                    db.Publisher.Remove(publisher);
                    db.SaveChanges();
                    Console.WriteLine($"Издатель '{publisherName}' удален.");
                }
                else
                {
                    Console.WriteLine($"Издатель '{publisherName}' не найден.");
                }
            }
        }
    }

}