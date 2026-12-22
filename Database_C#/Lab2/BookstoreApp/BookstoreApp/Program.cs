using BookstoreApp;
using Microsoft.EntityFrameworkCore;

var menu = new (string Name, Func<Task> Run)[]
{
    ("List stock per store", StockActions.ListAsync),
    ("Add books to a store", StockActions.AddAsync),
    ("Remove books from a store", StockActions.RemoveAsync),
    ("Add a title", CatalogActions.AddBookAsync),
    ("Edit a title", CatalogActions.EditBookAsync),
    ("Delete a title", CatalogActions.DeleteBookAsync),
    ("Add an author", CatalogActions.AddAuthorAsync),
    ("Edit an author", CatalogActions.EditAuthorAsync),
    ("Delete an author", CatalogActions.DeleteAuthorAsync),
};

while (true)
{
    Console.WriteLine("\n=== Bookstore administration ===");
    for (var i = 0; i < menu.Length; i++) Console.WriteLine($" {i + 1}. {menu[i].Name}");
    Console.WriteLine(" 0. Exit");
    var choice = Input.Number("Choose", 0, menu.Length);
    if (choice == 0) break;

    try
    {
        await menu[choice - 1].Run();
    }
    catch (DbUpdateException ex)
    {
        Console.WriteLine($"Could not save: {ex.InnerException?.Message ?? ex.Message}");
    }
    catch (Microsoft.Data.SqlClient.SqlException ex)
    {
        Console.WriteLine($"Database error: {ex.Message}");
    }
}
