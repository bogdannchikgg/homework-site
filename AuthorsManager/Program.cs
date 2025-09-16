using LibraryManager.Data;
using LibraryManager.Models;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();
db.Database.EnsureCreated();

bool exit = false;
while (!exit)
{
    Console.WriteLine("\n=== МЕНЮ БІБЛІОТЕКИ ===");
    Console.WriteLine("1. Додати автора");
    Console.WriteLine("2. Показати всіх авторів");
    Console.WriteLine("3. Редагувати автора");
    Console.WriteLine("4. Видалити автора");
    Console.WriteLine("5. Додати книгу");
    Console.WriteLine("6. Показати всі книги");
    Console.WriteLine("7. Редагувати книгу");
    Console.WriteLine("8. Видалити книгу");
    Console.WriteLine("9. Вийти");
    Console.Write("Виберіть опцію: ");

    switch (Console.ReadLine())
    {
        case "1":
            Console.Write("Введіть ім'я автора: ");
            var name = Console.ReadLine();
            Console.Write("Введіть біографію: ");
            var bio = Console.ReadLine();
            db.Authors.Add(new Author { Name = name, Bio = bio });
            db.SaveChanges();
            Console.WriteLine("✅ Автор доданий!");
            break;

        case "2":
            var authors = db.Authors.Include(a => a.Books).ToList();
            Console.WriteLine("\n📖 Список авторів:");
            foreach (var author in authors)
            {
                Console.WriteLine($"{author.Id}. {author.Name} — {author.Bio}");
                if (author.Books.Any())
                {
                    Console.WriteLine("   Книги:");
                    foreach (var book in author.Books)
                        Console.WriteLine($"      - {book.Title}");
                }
                else Console.WriteLine("   (Немає книг)");
            }
            break;

        case "3":
            Console.Write("Введіть ID автора: ");
            if (int.TryParse(Console.ReadLine(), out int editAuthorId))
            {
                var author = db.Authors.Find(editAuthorId);
                if (author != null)
                {
                    Console.Write("Нове ім'я: ");
                    author.Name = Console.ReadLine();
                    Console.Write("Нова біографія: ");
                    author.Bio = Console.ReadLine();
                    db.SaveChanges();
                    Console.WriteLine("✏️ Автор оновлений!");
                }
                else Console.WriteLine("❌ Автор не знайдений!");
            }
            break;

        case "4":
            Console.Write("Введіть ID автора: ");
            if (int.TryParse(Console.ReadLine(), out int delAuthorId))
            {
                var author = db.Authors.Include(a => a.Books).FirstOrDefault(a => a.Id == delAuthorId);
                if (author != null)
                {
                    db.Authors.Remove(author);
                    db.SaveChanges();
                    Console.WriteLine("🗑️ Автор і його книги видалені!");
                }
                else Console.WriteLine("❌ Автор не знайдений!");
            }
            break;

        case "5":
            Console.Write("Введіть назву книги: ");
            var title = Console.ReadLine();
            Console.Write("Введіть ID автора: ");
            if (int.TryParse(Console.ReadLine(), out int authorId))
            {
                if (db.Authors.Find(authorId) != null)
                {
                    db.Books.Add(new Book { Title = title, AuthorId = authorId });
                    db.SaveChanges();
                    Console.WriteLine("📚 Книга додана!");
                }
                else Console.WriteLine("❌ Автор не знайдений!");
            }
            break;

        case "6":
            var books = db.Books.Include(b => b.Author).ToList();
            Console.WriteLine("\n📕 Список книг:");
            foreach (var book in books)
                Console.WriteLine($"{book.Id}. \"{book.Title}\" — Автор: {book.Author.Name}");
            break;

        case "7":
            Console.Write("Введіть ID книги: ");
            if (int.TryParse(Console.ReadLine(), out int editBookId))
            {
                var book = db.Books.Find(editBookId);
                if (book != null)
                {
                    Console.Write("Нова назва книги: ");
                    book.Title = Console.ReadLine();
                    db.SaveChanges();
                    Console.WriteLine("✏️ Книга оновлена!");
                }
                else Console.WriteLine("❌ Книга не знайдена!");
            }
            break;

        case "8":
            Console.Write("Введіть ID книги: ");
            if (int.TryParse(Console.ReadLine(), out int delBookId))
            {
                var book = db.Books.Find(delBookId);
                if (book != null)
                {
                    db.Books.Remove(book);
                    db.SaveChanges();
                    Console.WriteLine("🗑️ Книга видалена!");
                }
                else Console.WriteLine("❌ Книга не знайдена!");
            }
            break;

        case "9":
            exit = true;
            Console.WriteLine("👋 Вихід...");
            break;

        default:
            Console.WriteLine("⚠️ Невірний вибір!");
            break;
    }
}
