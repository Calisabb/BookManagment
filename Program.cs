using BookStoreManagment.BookDb.entities;
using BookStoreManagment.DataContext;
using BookStoreManagment.DataContext.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStoreManagment
{
    internal class Program
    {
        private static BookDbContext db = new();
        static void Main(string[] args)
        {
            do
            {
                Start:
                PrintMenu();
                var choose = Console.ReadLine()!;
                if (choose == "0")
                { 
                    break;
                }
                while (true)
                {
                    PrintEntityMenu(choose);
                    var chooseOp = Console.ReadLine()!;
                    if (chooseOp == "0")
                    {
                        goto Start;
                    }
                    else 
                    {
                        Operations(choose, chooseOp);
 
                    }
                }       
            } while (true);
        }

        static void PrintMenu()
        {
            Console.WriteLine("*** BOOKSTORE SYSTEM ***" +
                "\r\n\r\n1. Books\r\n" +
                "2. Authors\r\n" +
                "3. Genres\r\n" +
                "4. Customers and Orders\r\n" +
                "0. Exit\r\n");
        }

        static void PrintEntityMenu(string choose)
        {
            if (choose == "1")
            {
                Console.WriteLine("1 Yeni Kitab Əlavə Et\r\n" +
                    "2 Kitab Siyahısı\r\n" +
                    "3 Kitab Axtar\r\n" +
                    "4 Kitabı Redaktə Et\r\n" +
                    "5 Kitabı Sil\r\n" +
                    "0 Return to main menu");
            }
            else if (choose == "2")
            {
                Console.WriteLine("1 Yeni Müəllif Əlavə Et\r\n" +
                    "2 Müəllif Siyahısı\r\n" +
                    "3 Müəllifin Kitabları\r\n" +
                    "0 Return to main menu");
            }
            else if (choose == "3")
            {
                Console.WriteLine("1 Yeni Janr Əlavə Et\r\n" +
                    "2 Janr Siyahısı\r\n" +
                    "3 Janra görə kitabları göstər\r\n"+
                    "0 Return to main menu");
            }
            else if (choose == "4")
            {
                Console.WriteLine("1 Müştəri Qeydiyyatı\r\n" +
                    "2 Yeni Sifariş\r\n" +
                    "3 Sifarişlərə Baxış\r\n" +
                    "0 Return to main menu");
            }

        }

        static void Operations(string choose, string chooseOp)
        {
            switch (choose)
            {
                case "1":
                    if (chooseOp == "1")
                    {
                        AddBook();
                    }
                    else if (chooseOp == "2")
                    {
                        ShowAllBooks();

                    }
                    else if (chooseOp == "3")
                    {
                        FindBookById();
                    }
                    else if (chooseOp == "4")
                    {
                        UpdateBook();

                    }
                    else
                    { 
                        RemoveBook();
                    }
                    break;
                case "2":
                    // Author operations: Add, List, Show author's books
                    if (chooseOp == "1")
                    {
                        AddAuthor();
                    }
                    else if (chooseOp == "2")
                    {
                        ShowAllAuthors();
                    }
                    else if (chooseOp == "3")
                    {
                        ShowAuthorBooks();
                    }
                    break;
                case "3":
                    if (chooseOp == "1")
                    {
                        AddGenre();

                    }
                    else if (chooseOp == "2")
                    {
                        ShowAllGenres();

                    }
                    else if (chooseOp == "3")
                    {
                        FilterBooksByGenre();
                    }
                    break;
                case "4":
                    break;
            }

        }
        static void AddBook()
        {
            Console.WriteLine("Enter book name");
            var name = Console.ReadLine()!;
        id:
            Console.WriteLine("Enter Genre's id");
            var genres = db.Genres.ToList();
            foreach (var g in genres)
            {
                Console.WriteLine($"ID:{g.Id}, Genre:{g.Name}");
            }
            var id = int.Parse(Console.ReadLine()!);
            var genre = genres.SingleOrDefault(g => g.Id == id);
            if (genre == null)
            {
                Console.WriteLine("Not found");
                goto id;
            }

            Console.WriteLine("Choose Author id");
            var authors = db.Authors.ToList();
            foreach (var auth in authors)
            {
                Console.WriteLine($"ID:{auth.Id}, Name:{auth.Name}");
            
            }
            var authorId = int.Parse(Console.ReadLine()!);


            Book book = new Book()
            {
                Name = name,
                Genre = genre,
                
            };

           db.Books.Add(book);
            

           db.SaveChanges();

        }

        static void ShowAllBooks()
        { 
            var data = db.Books.Include(x=>x.AuthorBooks).ThenInclude(x=> x.Author).Include(x=>x.Genre).ToList();
            foreach (var book in data)
            {
                Console.WriteLine($"Book name:{book.Name}  Genre:{book.Genre?.Name}");
                foreach (var item in book.AuthorBooks)
                {
                    Console.WriteLine(item.Author?.Name);
                }
            }
            
        
        }

        static void FindBookById()
        {
            Console.WriteLine("Enter id");
            var id = int.Parse(Console.ReadLine()!);
            var book = db.Books.Include(x=>x.AuthorBooks).ThenInclude(x=>x.Author).Include(x=>x.Genre).ToList().SingleOrDefault(x=> x.Id == id);
            if (book == null)
            {
                Console.WriteLine("Not found");
                return;
            }
            Console.WriteLine($"Book name:{book.Name}, Genre:{book.Genre?.Name}, {string.Join(',',book.AuthorBooks.Select(x=>x.Author.Name))}");
            
            
        
        }

        static void UpdateBook()
        {
            ShowAllBooks();
            Console.WriteLine("Enter book's id to update");
        ID:
            int id_book = int.Parse(Console.ReadLine()!);
            var book = db.Books.ToList().SingleOrDefault(x=>x.Id == id_book);
            if (book == null)
            {
                Console.WriteLine("Not found");
                goto ID;
            }
            Console.WriteLine("Enter new name");
            var name = Console.ReadLine()!;
            Console.WriteLine("choose new genre");
            var genres = db.Genres.ToList();
            foreach (var g in genres)
            {
                Console.WriteLine($"ID:{g.Id}, Genre:{g.Name}");
            }
            var id_genre = int.Parse(Console.ReadLine()!);
            var genre = genres.SingleOrDefault(g => g.Id == id_genre);
            name = string.IsNullOrEmpty(name) ? book.Name : name;
            genre = genre == null ? book.Genre : genre;

            book.Name = name;
            book.Genre = genre;

        }

        static void RemoveBook()
        { 
            ShowAllBooks();
            Console.WriteLine("Enter book's id to remove");
            int id_book = int.Parse( Console.ReadLine()!);
            var book = db.Books.SingleOrDefault(x => x.Id == id_book);
            if (book == null)
            {
                Console.WriteLine("Not found");
                return;
            }
            db.Books.Remove(book);
            Console.WriteLine("Book was deleted");

        }


        static void AddGenre()
        {
            Console.WriteLine("Enter name");
            var name = Console.ReadLine()!;
            Genre genre = new()
            {
                Name = name

            };
            db.Genres.Add(genre);
            db.SaveChanges();
 
        }

        static void ShowAllGenres()
        {
            var data = db.Genres.ToList();
            foreach (var genre in data)
            {
                Console.WriteLine(genre.Name);
            }
 
        }

        static void FilterBooksByGenre()
        {
            Console.WriteLine("Enter genre to filter");
            var genre = Console.ReadLine()!;
            var data = db.Books.AsQueryable()
                .Include(x=>x.Genre)
                .Where(x => x.Genre.Name == genre)
                .ToList();
            foreach (var book in data)
            {
                Console.WriteLine(book.Name);
            }
        }

        // Author methods: Add, List, Show author's books
        static void AddAuthor()
        {
            Console.WriteLine("Enter author name");
            var name = Console.ReadLine()!;
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty");
                return;
            }

            Author author = new()
            {
                Name = name
            };

            db.Authors.Add(author);
            db.SaveChanges();
            Console.WriteLine("Author added");
        }

        static void ShowAllAuthors()
        {
            var authors = db.Authors
                .Include(a => a.AuthorBooks).ThenInclude(ab => ab.Book)
                .ToList();

            foreach (var a in authors)
            {
                Console.WriteLine($"Author: {a.Name}");
                if (a.AuthorBooks != null && a.AuthorBooks.Any())
                {
                    Console.WriteLine(" Books:");
                    foreach (var ab in a.AuthorBooks)
                    {
                        Console.WriteLine($" - {ab.Book?.Name}");
                    }
                }
            }
        }

        static void ShowAuthorBooks()
        {
            var authors = db.Authors.ToList();
            foreach (var a in authors)
            {
                Console.WriteLine($"ID:{a.Id}, Name:{a.Name}");
            }

            Console.WriteLine("Enter author's id to view books");
            var id = int.Parse(Console.ReadLine()!);
            var author = db.Authors
                .Include(a => a.AuthorBooks).ThenInclude(ab => ab.Book)
                .SingleOrDefault(a => a.Id == id);

            if (author == null)
            {
                Console.WriteLine("Not found");
                return;
            }

            Console.WriteLine($"Author: {author.Name}");
            if (author.AuthorBooks == null || !author.AuthorBooks.Any())
            {
                Console.WriteLine(" No books found for this author");
                return;
            }
            foreach (var ab in author.AuthorBooks)
            {
                Console.WriteLine(ab.Book?.Name);
            }
        }

    }
}
