/* Labb 1 - Bookstore database (SQL Server)
   Run the whole script once in SSMS. Table and view names are in English. */
-- Safe to re-run: this deletes any existing Bookstore database and all its data
USE master;
GO
IF DB_ID(N'Bookstore') IS NOT NULL
BEGIN
    ALTER DATABASE Bookstore SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Bookstore;
END
GO
CREATE DATABASE Bookstore;
GO
USE Bookstore;
GO

/* ---------- Tables ---------- */
CREATE TABLE Publishers (
    ID    INT IDENTITY PRIMARY KEY,          -- publisher
    Name  NVARCHAR(100) NOT NULL UNIQUE,
    Country  NVARCHAR(60)  NOT NULL
);
CREATE TABLE Categories (
    ID    INT IDENTITY PRIMARY KEY,          -- category
    Name  NVARCHAR(50) NOT NULL UNIQUE
);
CREATE TABLE Authors (
    ID           INT IDENTITY PRIMARY KEY,   -- author
    FirstName      NVARCHAR(50) NOT NULL,
    LastName    NVARCHAR(50) NOT NULL,
    BirthDate DATE NOT NULL,
    CONSTRAINT UQ_Authors UNIQUE (FirstName, LastName, BirthDate)
);
CREATE TABLE Books (
    ISBN13          CHAR(13) NOT NULL PRIMARY KEY,
    Title           NVARCHAR(200) NOT NULL,
    Language           NVARCHAR(30)  NOT NULL,
    Price            DECIMAL(8,2)  NOT NULL CHECK (Price > 0),
    ReleaseDate DATE NOT NULL,
    PublisherID        INT NOT NULL REFERENCES Publishers(ID),
    CategoryID      INT NOT NULL REFERENCES Categories(ID),
    PageCount        INT NOT NULL CHECK (PageCount > 0),
    -- 13 digits, starting with 978 or 979
    CONSTRAINT CK_Books_ISBN_Format CHECK (
        ISBN13 NOT LIKE '%[^0-9]%' AND LEN(ISBN13) = 13 AND LEFT(ISBN13,3) IN ('978','979')),
    -- ISBN-13 check digit: weights 1,3,1,3... must sum to a multiple of 10
    CONSTRAINT CK_Books_ISBN_Checksum CHECK ((
        1*(ASCII(SUBSTRING(ISBN13,1,1))-48) + 3*(ASCII(SUBSTRING(ISBN13,2,1))-48) + 1*(ASCII(SUBSTRING(ISBN13,3,1))-48) + 3*(ASCII(SUBSTRING(ISBN13,4,1))-48) + 1*(ASCII(SUBSTRING(ISBN13,5,1))-48) + 3*(ASCII(SUBSTRING(ISBN13,6,1))-48) + 1*(ASCII(SUBSTRING(ISBN13,7,1))-48) + 3*(ASCII(SUBSTRING(ISBN13,8,1))-48) + 1*(ASCII(SUBSTRING(ISBN13,9,1))-48) + 3*(ASCII(SUBSTRING(ISBN13,10,1))-48) + 1*(ASCII(SUBSTRING(ISBN13,11,1))-48) + 3*(ASCII(SUBSTRING(ISBN13,12,1))-48) + 1*(ASCII(SUBSTRING(ISBN13,13,1))-48)
    ) % 10 = 0)
);
-- Many-to-many between books and authors (replaces Books.AuthorID, VG)
CREATE TABLE BookAuthors (
    ISBN13       CHAR(13) NOT NULL REFERENCES Books(ISBN13),
    AuthorID INT      NOT NULL REFERENCES Authors(ID),
    PRIMARY KEY (ISBN13, AuthorID)
);
CREATE TABLE Stores (
    ID         INT IDENTITY PRIMARY KEY,     -- store
    StoreName NVARCHAR(100) NOT NULL UNIQUE,
    StreetAddress NVARCHAR(100) NOT NULL,
    PostalCode CHAR(5) NOT NULL CHECK (PostalCode LIKE '[0-9][0-9][0-9][0-9][0-9]'),
    City        NVARCHAR(60) NOT NULL
);
CREATE TABLE Stock (
    StoreID INT      NOT NULL REFERENCES Stores(ID),
    ISBN    CHAR(13) NOT NULL REFERENCES Books(ISBN13),
    Quantity   INT      NOT NULL CHECK (Quantity >= 0),
    PRIMARY KEY (StoreID, ISBN)
);
CREATE TABLE Customers (
    ID        INT IDENTITY PRIMARY KEY,      -- customer
    FirstName   NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email     NVARCHAR(254) NOT NULL UNIQUE CHECK (Email LIKE '%_@_%._%'),
    City       NVARCHAR(60) NULL
);
CREATE TABLE Employees (
    ID                INT IDENTITY PRIMARY KEY,  -- employee
    StoreID           INT NOT NULL REFERENCES Stores(ID),
    FirstName           NVARCHAR(50) NOT NULL,
    LastName         NVARCHAR(50) NOT NULL,
    HireDate DATE NOT NULL
);
CREATE TABLE Orders (
    ID         INT IDENTITY PRIMARY KEY,     -- order
    CustomerID     INT NOT NULL REFERENCES Customers(ID),
    StoreID    INT NOT NULL REFERENCES Stores(ID),
    EmployeeID INT NOT NULL REFERENCES Employees(ID),
    OrderDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE)
);
CREATE TABLE OrderRows (
    OrderID  INT      NOT NULL REFERENCES Orders(ID),
    ISBN13   CHAR(13) NOT NULL REFERENCES Books(ISBN13),
    Quantity    INT      NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(8,2) NOT NULL CHECK (UnitPrice >= 0),  -- price at time of sale
    PRIMARY KEY (OrderID, ISBN13)
);
GO

/* ---------- Demo data (fictional) ---------- */
INSERT INTO Publishers (Name, Country) VALUES
(N'Lyktan Förlag', N'Sverige'), (N'Bitvis Media', N'Sverige'),
(N'Harbour Press', N'Storbritannien'), (N'Ekbacken Böcker', N'Sverige');
INSERT INTO Categories (Name) VALUES
(N'Skönlitteratur'), (N'Deckare'), (N'Fakta & IT'), (N'Barnböcker'), (N'Mat & dryck');
INSERT INTO Authors (FirstName, LastName, BirthDate) VALUES
(N'Emma', N'Askling', '1983-04-12'), (N'Johan', N'Berglund', '1975-09-30'),
(N'Sara', N'Lindqvist', '1990-01-22'), (N'Omar', N'Haddad', '1968-12-05'),
(N'Karin', N'Nyström', '1987-07-17');
INSERT INTO Books (ISBN13, Title, Language, Price, ReleaseDate, PublisherID, CategoryID, PageCount) VALUES
('9789170001000', N'Vinterljus', N'Svenska', 189, '2015-10-02', 1, 1, 312),
('9789170001017', N'Tystnaden vid sjön', N'Svenska', 229, '2018-03-14', 1, 2, 398),
('9789170001024', N'Sista färjan', N'Svenska', 199, '2022-05-20', 1, 2, 344),
('9789170001031', N'Kodens hjärta', N'Svenska', 349, '2020-09-01', 2, 3, 420),
('9789170001048', N'Data i vardagen', N'Svenska', 279, '2023-02-10', 2, 3, 256),
('9789170001055', N'The Northern Garden', N'English', 219, '2017-04-28', 3, 1, 288),
('9789170001062', N'Salt and Stone', N'English', 249, '2021-11-05', 3, 1, 366),
('9789170001079', N'Månkatten', N'Svenska', 149, '2019-08-19', 4, 4, 40),
('9789170001086', N'Draken som inte kunde sova', N'Svenska', 159, '2021-01-15', 4, 4, 36),
('9789170001093', N'Nordiska smaker', N'Svenska', 329, '2016-11-11', 4, 5, 224),
('9789170001109', N'Havets kök', N'Svenska', 299, '2024-04-03', 4, 5, 208);
INSERT INTO BookAuthors (ISBN13, AuthorID) VALUES
('9789170001000', 1),
('9789170001017', 1),
('9789170001024', 1),
('9789170001031', 2),
('9789170001048', 2),
('9789170001048', 3),
('9789170001055', 3),
('9789170001062', 3),
('9789170001079', 4),
('9789170001086', 4),
('9789170001093', 5),
('9789170001109', 5),
('9789170001109', 1);
INSERT INTO Stores (StoreName, StreetAddress, PostalCode, City) VALUES
(N'Bokhörnan Centrum', N'Storgatan 12', '25223', N'Helsingborg'),
(N'Bokhörnan Lund', N'Klostergatan 5', '22222', N'Lund'),
(N'Bokhörnan Malmö', N'Södra Förstadsgatan 20', '21143', N'Malmö');
INSERT INTO Stock (StoreID, ISBN, Quantity) VALUES
(1, '9789170001000', 7),
(1, '9789170001017', 14),
(1, '9789170001024', 8),
(1, '9789170001031', 2),
(1, '9789170001048', 9),
(1, '9789170001055', 3),
(1, '9789170001062', 10),
(1, '9789170001079', 4),
(1, '9789170001086', 11),
(1, '9789170001093', 5),
(1, '9789170001109', 12),
(2, '9789170001000', 12),
(2, '9789170001017', 6),
(2, '9789170001024', 13),
(2, '9789170001031', 7),
(2, '9789170001048', 14),
(2, '9789170001055', 8),
(2, '9789170001062', 2),
(2, '9789170001079', 9),
(2, '9789170001086', 3),
(2, '9789170001093', 10),
(2, '9789170001109', 4),
(3, '9789170001000', 4),
(3, '9789170001017', 11),
(3, '9789170001024', 5),
(3, '9789170001031', 12),
(3, '9789170001048', 6),
(3, '9789170001055', 13),
(3, '9789170001062', 7),
(3, '9789170001079', 14),
(3, '9789170001086', 8),
(3, '9789170001093', 2),
(3, '9789170001109', 9);
INSERT INTO Customers (FirstName, LastName, Email, City) VALUES
(N'Lina', N'Persson', N'lina.persson@example.com', N'Helsingborg'),
(N'Ali', N'Karimi', N'ali.karimi@example.com', N'Lund'),
(N'Maja', N'Svensson', N'maja.svensson@example.com', N'Malmö'),
(N'Erik', N'Holm', N'erik.holm@example.com', NULL);
INSERT INTO Employees (StoreID, FirstName, LastName, HireDate) VALUES
(1, N'Nora', N'Ek', '2021-03-01'), (1, N'David', N'Sund', '2023-08-15'),
(2, N'Felicia', N'Dahl', '2020-01-10'), (2, N'Yusuf', N'Demir', '2024-06-03'),
(3, N'Hanna', N'Berg', '2019-11-18'), (3, N'Leo', N'Strand', '2025-02-24');
INSERT INTO Orders (CustomerID, StoreID, EmployeeID, OrderDate) VALUES
(1, 1, 1, '2026-10-03'),
(2, 2, 3, '2026-10-17'),
(3, 3, 5, '2026-11-02'),
(1, 1, 2, '2026-11-21'),
(4, 2, 4, '2026-12-05'),
(2, 3, 6, '2026-12-14');
INSERT INTO OrderRows (OrderID, ISBN13, Quantity, UnitPrice) VALUES
(1, '9789170001000', 1, 189),
(1, '9789170001031', 1, 349),
(2, '9789170001079', 2, 149),
(2, '9789170001086', 1, 159),
(3, '9789170001055', 1, 219),
(4, '9789170001093', 1, 329),
(4, '9789170001109', 1, 299),
(5, '9789170001048', 1, 279),
(5, '9789170001024', 2, 199),
(6, '9789170001062', 1, 249);
GO

/* ---------- View 1: TitlesPerAuthor ----------
   One row per author. A co-authored book counts for each of its authors,
   so the sum of StockValue over all rows can exceed the real stock value. */
CREATE VIEW TitlesPerAuthor AS
SELECT
    CONCAT(f.FirstName, N' ', f.LastName) AS Name,
    (CONVERT(INT, CONVERT(CHAR(8), GETDATE(), 112))
     - CONVERT(INT, CONVERT(CHAR(8), f.BirthDate, 112))) / 10000 AS Age,
    COUNT(DISTINCT b.ISBN13) AS Titles,
    ISNULL(SUM(b.Price * l.Quantity), 0) AS StockValue
FROM Authors f
LEFT JOIN BookAuthors bf ON bf.AuthorID = f.ID
LEFT JOIN Books b         ON b.ISBN13 = bf.ISBN13
LEFT JOIN Stock l     ON l.ISBN = b.ISBN13
GROUP BY f.ID, f.FirstName, f.LastName, f.BirthDate;
GO

/* ---------- View 2: CustomerStatistics (VG) ----------
   Why it is useful: the bookstore can see its most loyal customers and who
   has not bought anything recently, and use that for offers and follow-ups. */
CREATE VIEW CustomerStatistics AS
SELECT
    k.ID AS CustomerID,
    CONCAT(k.FirstName, N' ', k.LastName) AS Name,
    k.Email,
    COUNT(DISTINCT o.ID) AS OrderCount,
    ISNULL(SUM(r.Quantity), 0) AS BookCount,
    ISNULL(SUM(r.Quantity * r.UnitPrice), 0) AS TotalSpent,
    MAX(o.OrderDate) AS LastPurchase
FROM Customers k
LEFT JOIN Orders o     ON o.CustomerID = k.ID
LEFT JOIN OrderRows r ON r.OrderID = o.ID
GROUP BY k.ID, k.FirstName, k.LastName, k.Email;
GO

/* ---------- View 3: SalesPerEmployee ----------
   Why it is useful: managers can follow sales per employee and store,
   and use it for staffing and coaching. */
CREATE VIEW SalesPerEmployee AS
SELECT
    CONCAT(a.FirstName, N' ', a.LastName) AS Employee,
    bu.StoreName AS Store,               -- store where the sale was made
    COUNT(DISTINCT o.ID) AS OrderCount,
    SUM(r.Quantity) AS BooksSold,
    SUM(r.Quantity * r.UnitPrice) AS Sales
FROM Employees a
JOIN Orders o     ON o.EmployeeID = a.ID
JOIN OrderRows r ON r.OrderID = o.ID
JOIN Stores bu   ON bu.ID = o.StoreID
GROUP BY a.ID, a.FirstName, a.LastName, bu.ID, bu.StoreName;
GO

/* ---------- Stored procedure: MoveBook (VG) ----------
   Integrity: valid input, all-or-nothing transaction, stock never below zero,
   and safe when several users move the same book at the same time. */
CREATE PROCEDURE MoveBook
    @FromStoreID INT,
    @ToStoreID INT,
    @ISBN        CHAR(13),
    @Quantity       INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Quantity IS NULL OR @Quantity <= 0
        THROW 50001, 'The number of copies must be greater than 0.', 1;
    IF @FromStoreID = @ToStoreID
        THROW 50002, 'Source and destination store must be different.', 1;
    IF NOT EXISTS (SELECT 1 FROM Stores WHERE ID = @ToStoreID)
        THROW 50003, 'The destination store does not exist.', 1;

    BEGIN TRANSACTION;

    -- Check and subtract in one statement, so no one can change the stock in between
    UPDATE Stock
    SET Quantity = Quantity - @Quantity
    WHERE StoreID = @FromStoreID AND ISBN = @ISBN AND Quantity >= @Quantity;

    IF @@ROWCOUNT = 0
        THROW 50004, 'Not enough copies of this book in the source store.', 1;  -- rolls back

    UPDATE Stock WITH (UPDLOCK, HOLDLOCK)
    SET Quantity = Quantity + @Quantity
    WHERE StoreID = @ToStoreID AND ISBN = @ISBN;

    IF @@ROWCOUNT = 0
        INSERT INTO Stock (StoreID, ISBN, Quantity)
        VALUES (@ToStoreID, @ISBN, @Quantity);

    COMMIT TRANSACTION;
END;
GO

/* ---------- Tests ---------- */
SELECT * FROM TitlesPerAuthor ORDER BY Name;
SELECT * FROM CustomerStatistics ORDER BY TotalSpent DESC;
SELECT * FROM SalesPerEmployee ORDER BY Sales DESC;
EXEC MoveBook 1, 2, '9789170001000';       -- move 1 copy
EXEC MoveBook 2, 1, '9789170001000', 1;    -- move it back
-- EXEC MoveBook 1, 2, '9789170001000', 999;  -- should fail: not enough stock
GO

/* ---------- Backup: change the name and path, then remove the comment ----------
BACKUP DATABASE Bookstore TO DISK = N'C:\Temp\FirstnameLastname.bak' WITH INIT;
*/
