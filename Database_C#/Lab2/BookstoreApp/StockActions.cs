using Microsoft.EntityFrameworkCore;

namespace BookstoreApp;

public static class StockActions
{
    private static async Task<Store?> PickStoreAsync(BookstoreContext db) =>
        Input.Pick("Stores", await db.Stores.OrderBy(s => s.StoreName).ToListAsync());

    private static Task<List<Stock>> StockForAsync(BookstoreContext db, int storeId) =>
        db.Stock.Include(s => s.Book).Where(s => s.StoreId == storeId)
            .OrderBy(s => s.Book.Title).ToListAsync();

    public static async Task ListAsync()
    {
        await using var db = new BookstoreContext();
        foreach (var store in await db.Stores.ToListAsync())
        {
            Console.WriteLine($"\n{store}");
            foreach (var row in await StockForAsync(db, store.Id)) Console.WriteLine($"  {row}");
        }
    }

    public static async Task AddAsync()
    {
        await using var db = new BookstoreContext();
        if (await PickStoreAsync(db) is not { } store) return;
        var books = await db.Books.OrderBy(b => b.Title).ToListAsync();
        if (Input.Pick("Books", books) is not { } book) return;

        var quantity = Input.Number("Copies to add", 1, 10_000);
        var row = await db.Stock.FindAsync(store.Id, book.Isbn13);
        if (row is null)
            db.Stock.Add(new Stock { StoreId = store.Id, Isbn = book.Isbn13, Quantity = quantity });
        else
            row.Quantity += quantity;

        await db.SaveChangesAsync();
        Console.WriteLine("Stock updated.");
    }

    public static async Task RemoveAsync()
    {
        await using var db = new BookstoreContext();
        if (await PickStoreAsync(db) is not { } store) return;
        if (Input.Pick("In stock", await StockForAsync(db, store.Id)) is not { } row) return;

        // Removing every copy also removes the title from the store
        var quantity = Input.Number($"Copies to remove (max {row.Quantity})", 0, row.Quantity);
        if (quantity == row.Quantity) db.Stock.Remove(row);
        else row.Quantity -= quantity;

        await db.SaveChangesAsync();
        Console.WriteLine("Stock updated.");
    }
}
