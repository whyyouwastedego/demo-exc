/*
  Bookstore database schema for SQL Server / SSMS.
  Creates five bookstore tables plus Accounts for the login flow described in the guide.
  Re-running this script does not duplicate the sample rows.
*/
IF DB_ID(N'BookstoreDB') IS NULL
BEGIN
    CREATE DATABASE [BookstoreDB];
END;
GO

USE [BookstoreDB];
GO

IF OBJECT_ID(N'dbo.Authors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Authors
    (
        AuthorID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Authors PRIMARY KEY,
        FirstName NVARCHAR(60) NOT NULL,
        LastName NVARCHAR(60) NOT NULL,
        CONSTRAINT UQ_Authors_Name UNIQUE (FirstName, LastName)
    );
END;
GO

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        BookID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Books PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        AuthorID INT NOT NULL,
        ISBN NVARCHAR(20) NOT NULL CONSTRAINT UQ_Books_ISBN UNIQUE,
        Price DECIMAL(10,2) NOT NULL,
        StockQuantity INT NOT NULL CONSTRAINT DF_Books_StockQuantity DEFAULT (0),
        CONSTRAINT CK_Books_Price CHECK (Price > 0),
        CONSTRAINT CK_Books_StockQuantity CHECK (StockQuantity >= 0),
        CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorID) REFERENCES dbo.Authors(AuthorID)
    );
END;
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        CustomerID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Phone NVARCHAR(20) NOT NULL CONSTRAINT UQ_Customers_Phone UNIQUE
    );
END;
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        OrderID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
        CustomerID INT NOT NULL,
        OrderDate DATETIME2(0) NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT (SYSDATETIME()),
        OrderStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Orders_OrderStatus DEFAULT (N'Новый'),
        CONSTRAINT CK_Orders_OrderStatus CHECK (OrderStatus IN (N'Новый', N'Оплачен', N'Выдан', N'Отменён')),
        CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID)
    );
END;
GO

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems
    (
        OrderItemID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
        OrderID INT NOT NULL,
        BookID INT NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL,
        CONSTRAINT UQ_OrderItems_Order_Book UNIQUE (OrderID, BookID),
        CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_OrderItems_UnitPrice CHECK (UnitPrice > 0),
        CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderID) REFERENCES dbo.Orders(OrderID),
        CONSTRAINT FK_OrderItems_Books FOREIGN KEY (BookID) REFERENCES dbo.Books(BookID)
    );
END;
GO

IF OBJECT_ID(N'dbo.Accounts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Accounts
    (
        AccountID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Accounts PRIMARY KEY,
        Login NVARCHAR(50) NOT NULL CONSTRAINT UQ_Accounts_Login UNIQUE,
        PasswordHash NVARCHAR(256) NOT NULL,
        FailedAttempts INT NOT NULL CONSTRAINT DF_Accounts_FailedAttempts DEFAULT (0),
        IsBlocked BIT NOT NULL CONSTRAINT DF_Accounts_IsBlocked DEFAULT (0),
        UserRole NVARCHAR(30) NOT NULL CONSTRAINT DF_Accounts_UserRole DEFAULT (N'Пользователь'),
        CONSTRAINT CK_Accounts_FailedAttempts CHECK (FailedAttempts >= 0)
    );
END;
GO

/* Demo account for the first login. Password: admin123 (stored as SHA-256). */
IF NOT EXISTS (SELECT 1 FROM dbo.Accounts WHERE Login = N'admin')
BEGIN
    INSERT dbo.Accounts (Login, PasswordHash, UserRole)
    VALUES (N'admin', N'240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9', N'Администратор');
END;
GO

IF OBJECT_ID(N'dbo.Notes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notes
    (
        NoteID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notes PRIMARY KEY,
        Title NVARCHAR(150) NOT NULL,
        Content NVARCHAR(2000) NOT NULL,
        UserLogin NVARCHAR(50) NOT NULL,
        CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Notes_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT CK_Notes_Title CHECK (LEN(LTRIM(RTRIM(Title))) > 0),
        CONSTRAINT CK_Notes_Content CHECK (LEN(LTRIM(RTRIM(Content))) > 0)
    );
END;
GO

CREATE OR ALTER VIEW dbo.NotesApiView
AS
    SELECT NoteID,
           CONCAT(Title, N' — ', UserLogin) AS DisplayTitle,
           Content,
           UserLogin,
           CreatedAt,
           CONVERT(NVARCHAR(10), CreatedAt, 104) AS DisplayDate
    FROM dbo.Notes;
GO

/* Sample rows for the bookstore tables. */
IF NOT EXISTS (SELECT 1 FROM dbo.Authors WHERE FirstName = N'Михаил' AND LastName = N'Булгаков')
    INSERT dbo.Authors (FirstName, LastName) VALUES (N'Михаил', N'Булгаков');
IF NOT EXISTS (SELECT 1 FROM dbo.Authors WHERE FirstName = N'Дж. Р. Р.' AND LastName = N'Толкин')
    INSERT dbo.Authors (FirstName, LastName) VALUES (N'Дж. Р. Р.', N'Толкин');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Books WHERE ISBN = N'9785170907100')
    INSERT dbo.Books (Title, AuthorID, ISBN, Price, StockQuantity)
    SELECT N'Мастер и Маргарита', AuthorID, N'9785170907100', 690.00, 12
    FROM dbo.Authors WHERE FirstName = N'Михаил' AND LastName = N'Булгаков';
IF NOT EXISTS (SELECT 1 FROM dbo.Books WHERE ISBN = N'9785170733366')
    INSERT dbo.Books (Title, AuthorID, ISBN, Price, StockQuantity)
    SELECT N'Хоббит, или Туда и обратно', AuthorID, N'9785170733366', 820.00, 8
    FROM dbo.Authors WHERE FirstName = N'Дж. Р. Р.' AND LastName = N'Толкин';
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Phone = N'+79990000001')
    INSERT dbo.Customers (FullName, Phone) VALUES (N'Иван Петров', N'+79990000001');
GO

IF NOT EXISTS
(
    SELECT 1 FROM dbo.Orders
    WHERE CustomerID = (SELECT CustomerID FROM dbo.Customers WHERE Phone = N'+79990000001')
      AND OrderDate = CONVERT(DATETIME2(0), '2025-01-15T12:00:00', 126)
)
    INSERT dbo.Orders (CustomerID, OrderDate, OrderStatus)
    SELECT CustomerID, CONVERT(DATETIME2(0), '2025-01-15T12:00:00', 126), N'Выдан'
    FROM dbo.Customers WHERE Phone = N'+79990000001';
GO

IF NOT EXISTS
(
    SELECT 1 FROM dbo.OrderItems oi
    INNER JOIN dbo.Orders o ON o.OrderID = oi.OrderID
    WHERE o.OrderDate = CONVERT(DATETIME2(0), '2025-01-15T12:00:00', 126)
)
    INSERT dbo.OrderItems (OrderID, BookID, Quantity, UnitPrice)
    SELECT o.OrderID, b.BookID, 1, b.Price
    FROM dbo.Orders o
    INNER JOIN dbo.Customers c ON c.CustomerID = o.CustomerID
    CROSS JOIN dbo.Books b
    WHERE c.Phone = N'+79990000001'
      AND o.OrderDate = CONVERT(DATETIME2(0), '2025-01-15T12:00:00', 126)
      AND b.ISBN = N'9785170907100';
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Notes WHERE Title = N'Проверить остатки' AND UserLogin = N'admin')
    INSERT dbo.Notes (Title, Content, UserLogin)
    VALUES (N'Проверить остатки', N'Сверить количество книг на складе.', N'admin');
GO

/* Simple query: list books with their authors. */
SELECT b.BookID, b.Title, a.FirstName, a.LastName, b.ISBN, b.Price, b.StockQuantity
FROM dbo.Books AS b
INNER JOIN dbo.Authors AS a ON a.AuthorID = b.AuthorID;

/* Grouped query: number of books and current stock by author. */
SELECT a.AuthorID, a.FirstName, a.LastName,
       COUNT(b.BookID) AS BookCount,
       COALESCE(SUM(b.StockQuantity), 0) AS TotalStock
FROM dbo.Authors AS a
LEFT JOIN dbo.Books AS b ON b.AuthorID = a.AuthorID
GROUP BY a.AuthorID, a.FirstName, a.LastName;
