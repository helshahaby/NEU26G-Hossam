using Microsoft.EntityFrameworkCore;

namespace BookstoreApp;

public static class CatalogActions
{
    public static async Task AddBookAsync()
    {
        await using var db = new BookstoreContext();
        var isbn = Input.Isbn();
        if (await db.Books.AnyAsync(b => b.Isbn13 == isbn))
        {
            Console.WriteLine("That ISBN already exists.");
            return;
        }
        var book = new Book { Isbn13 = isbn };
        if (!await FillBookAsync(db, book, isNew: true)) return;
        db.Books.Add(book);
        await db.SaveChangesAsync();
        Console.WriteLine("Title added.");
    }

    public static async Task EditBookAsync()
    {
        await using var db = new BookstoreContext();
        var books = await db.Books.Include(b => b.Authors).OrderBy(b => b.Title).ToListAsync();
        if (Input.Pick("Edit which title?", books) is not { } book) return;
        Console.WriteLine("Press Enter to keep a value.");
        if (!await FillBookAsync(db, book, isNew: false)) return;
        await db.SaveChangesAsync();
        Console.WriteLine("Title saved.");
    }

    private static async Task<bool> FillBookAsync(BookstoreContext db, Book book, bool isNew)
    {
        book.Title = Input.Text("Title", 200, isNew ? null : book.Title);
        book.Language = Input.Text("Language", 30, isNew ? null : book.Language);
        book.Price = Input.Price(isNew ? null : book.Price);
        book.ReleaseDate = Input.Date("Release date", isNew ? null : book.ReleaseDate);
        book.PageCount = Input.Number("Pages", 1, 100_000, isNew ? null : book.PageCount);

        if (Input.Pick("Publisher", await db.Publishers.ToListAsync()) is { } publisher)
            book.PublisherId = publisher.Id;
        if (Input.Pick("Category", await db.Categories.ToListAsync()) is { } category)
            book.CategoryId = category.Id;

        var authors = await db.Authors.OrderBy(a => a.LastName).ToListAsync();
        var chosen = new List<Author>();
        do
        {
            var remaining = authors.Except(chosen).ToList();
            if (remaining.Count == 0) break;
            var title = chosen.Count > 0 ? "Another author" : isNew ? "Author" : "Author (0 = keep current)";
            if (Input.Pick(title, remaining) is not { } author) break;
            chosen.Add(author);
        } while (Input.Text("Add another author? (y/n)", 1, "n").ToLower() == "y");
        if (chosen.Count > 0)
        {
            book.Authors.Clear();
            book.Authors.AddRange(chosen);
        }

        // 0 = back: keeps the old value when editing, cancels a new title if something is missing
        var complete = book.PublisherId > 0 && book.CategoryId > 0 && book.Authors.Count > 0;
        if (!complete) Console.WriteLine("Publisher, category and author are required. Nothing saved.");
        return complete;
    }

    public static async Task DeleteBookAsync()
    {
        await using var db = new BookstoreContext();
        var books = await db.Books.Include(b => b.Authors).OrderBy(b => b.Title).ToListAsync();
        if (Input.Pick("Delete which title?", books) is not { } book) return;
        if (Input.Text("Type yes to confirm", 3, "no") != "yes") return;

        // Stock and author links go too. A sold title is protected by the OrderRows foreign key,
        // and then SaveChanges rolls everything back.
        db.Stock.RemoveRange(await db.Stock.Where(s => s.Isbn == book.Isbn13).ToListAsync());
        db.Books.Remove(book);
        await db.SaveChangesAsync();
        Console.WriteLine("Title deleted.");
    }

    public static async Task AddAuthorAsync()
    {
        await using var db = new BookstoreContext();
        db.Authors.Add(new Author
        {
            FirstName = Input.Text("First name", 50),
            LastName = Input.Text("Last name", 50),
            BirthDate = Input.Date("Birth date"),
        });
        await db.SaveChangesAsync();
        Console.WriteLine("Author added.");
    }

    private static async Task<Author?> PickAuthorAsync(BookstoreContext db) =>
        Input.Pick("Authors", await db.Authors.OrderBy(a => a.LastName).ToListAsync());

    public static async Task EditAuthorAsync()
    {
        await using var db = new BookstoreContext();
        if (await PickAuthorAsync(db) is not { } author) return;
        author.FirstName = Input.Text("First name", 50, author.FirstName);
        author.LastName = Input.Text("Last name", 50, author.LastName);
        author.BirthDate = Input.Date("Birth date", author.BirthDate);
        await db.SaveChangesAsync();
        Console.WriteLine("Author saved.");
    }

    public static async Task DeleteAuthorAsync()
    {
        await using var db = new BookstoreContext();
        if (await PickAuthorAsync(db) is not { } author) return;
        if (await db.Books.AnyAsync(b => b.Authors.Any(a => a.Id == author.Id)))
        {
            Console.WriteLine("This author has titles. Delete them or change their author first.");
            return;
        }
        if (Input.Text("Type yes to confirm", 3, "no") != "yes") return;
        db.Authors.Remove(author);
        await db.SaveChangesAsync();
        Console.WriteLine("Author deleted.");
    }
}
