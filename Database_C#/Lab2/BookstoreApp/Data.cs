using Microsoft.EntityFrameworkCore;

namespace BookstoreApp;

public class Author
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public DateOnly BirthDate { get; set; }
    public List<Book> Books { get; set; } = [];
    public override string ToString() => $"{FirstName} {LastName} ({BirthDate:yyyy-MM-dd})";
}

public class Book
{
    public string Isbn13 { get; set; } = "";
    public string Title { get; set; } = "";
    public string Language { get; set; } = "";
    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public int PublisherId { get; set; }
    public int CategoryId { get; set; }
    public int PageCount { get; set; }
    public List<Author> Authors { get; set; } = [];
    public override string ToString() => $"{Title} ({Isbn13}), {Price:0.00} SEK";
}

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public override string ToString() => Name;
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public override string ToString() => Name;
}

public class Store
{
    public int Id { get; set; }
    public string StoreName { get; set; } = "";
    public string City { get; set; } = "";
    public override string ToString() => $"{StoreName}, {City}";
}

public class Stock
{
    public int StoreId { get; set; }
    public string Isbn { get; set; } = "";
    public int Quantity { get; set; }
    public Book Book { get; set; } = null!;
    public override string ToString() => $"{Book.Title}: {Quantity} copies";
}

public class BookstoreContext : DbContext
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Stock> Stock => Set<Stock>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlServer(Environment.GetEnvironmentVariable("BOOKSTORE_DB")
            ?? "Server=localhost;Database=Bookstore;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Book>(e =>
        {
            e.HasKey(b => b.Isbn13);
            e.Property(b => b.Isbn13).HasColumnName("ISBN13").HasColumnType("char(13)");
            e.Property(b => b.Price).HasPrecision(8, 2);
            e.Property(b => b.PublisherId).HasColumnName("PublisherID");
            e.Property(b => b.CategoryId).HasColumnName("CategoryID");
            e.HasMany(b => b.Authors).WithMany(a => a.Books).UsingEntity<Dictionary<string, object>>(
                "BookAuthors",
                r => r.HasOne<Author>().WithMany().HasForeignKey("AuthorID"),
                l => l.HasOne<Book>().WithMany().HasForeignKey("ISBN13"));
        });
        model.Entity<Stock>(e =>
        {
            e.ToTable("Stock");
            e.HasKey(s => new { s.StoreId, s.Isbn });
            e.Property(s => s.StoreId).HasColumnName("StoreID");
            e.Property(s => s.Isbn).HasColumnName("ISBN").HasColumnType("char(13)");
            e.HasOne(s => s.Book).WithMany().HasForeignKey(s => s.Isbn);
        });
    }
}
