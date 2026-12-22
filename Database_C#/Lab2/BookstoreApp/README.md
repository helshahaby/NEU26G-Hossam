# Bookstore administration (Labb 2)

Console app using Entity Framework Core against the Bookstore database.

## Requirements
- .NET 10 SDK
- SQL Server (Express or Developer) and SSMS

## Get started
1. Run `database/Bookstore.sql` in SSMS (F5). It creates the database with demo data.
2. If your server is not `localhost`, set the connection string (PowerShell):
   `$env:BOOKSTORE_DB="Server=localhost\SQLEXPRESS;Database=Bookstore;Trusted_Connection=True;TrustServerCertificate=True"`
3. Run `dotnet run --project BookstoreApp`

## Test the app
- List stock, add copies to a store, list again.
- Add an author, then a title by that author, then add it to a store.
- Edit the title, then delete it and the author.
- Deleting a title that has been sold is refused.
