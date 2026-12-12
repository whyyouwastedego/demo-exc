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

/* Seed data: authors. The checks make the script safe to run repeatedly. */
INSERT dbo.Authors (FirstName, LastName)
SELECT v.FirstName, v.LastName
FROM (VALUES
    (N'Михаил', N'Булгаков'),
    (N'Дж. Р. Р.', N'Толкин'),
    (N'Фёдор', N'Достоевский'),
    (N'Лев', N'Толстой'),
    (N'Александр', N'Пушкин'),
    (N'Антон', N'Чехов'),
    (N'Джордж', N'Оруэлл'),
    (N'Рэй', N'Брэдбери'),
    (N'Артур', N'Конан Дойл'),
    (N'Агата', N'Кристи'),
    (N'Стивен', N'Кинг'),
    (N'Джек', N'Лондон')
) AS v(FirstName, LastName)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Authors a
    WHERE a.FirstName = v.FirstName AND a.LastName = v.LastName
);
GO

/* Books from different genres, linked to their authors by name. */
INSERT dbo.Books (Title, AuthorID, ISBN, Price, StockQuantity)
SELECT v.Title, a.AuthorID, v.ISBN, v.Price, v.StockQuantity
FROM (VALUES
    (N'Мастер и Маргарита', N'Михаил', N'Булгаков', N'9785170907100', 690.00, 12),
    (N'Собачье сердце', N'Михаил', N'Булгаков', N'978517 આધાર000001', 540.00, 9),
    (N'Хоббит, или Туда и обратно', N'Дж. Р. Р.', N'Толкин', N'9785170733366', 820.00, 8),
    (N'Властелин колец', N'Дж. Р. Р.', N'Толкин', N'9785170987654', 1490.00, 6),
    (N'Преступление и наказание', N'Фёдор', N'Достоевский', N'9785171122334', 760.00, 14),
    (N'Идиот', N'Фёдор', N'Достоевский', N'9785171122335', 710.00, 7),
    (N'Война и мир', N'Лев', N'Толстой', N'9785171122336', 1290.00, 5),
    (N'Анна Каренина', N'Лев', N'Толстой', N'9785171122337', 890.00, 10),
    (N'Евгений Онегин', N'Александр', N'Пушкин', N'9785171122338', 430.00, 18),
    (N'Капитанская дочка', N'Александр', N'Пушкин', N'9785171122339', 390.00, 11),
    (N'Рассказы', N'Антон', N'Чехов', N'9785171122340', 520.00, 13),
    (N'1984', N'Джордж', N'Оруэлл', N'9785171122341', 650.00, 16),
    (N'Скотный двор', N'Джордж', N'Оруэлл', N'9785171122342', 470.00, 20),
    (N'451 градус по Фаренгейту', N'Рэй', N'Брэдбери', N'9785171122343', 590.00, 12),
    (N'Марсианские хроники', N'Рэй', N'Брэдбери', N'9785171122344', 720.00, 4),
    (N'Приключения Шерлока Холмса', N'Артур', N'Конан Дойл', N'9785171122345', 680.00, 15),
    (N'Убийство в Восточном экспрессе', N'Агата', N'Кристи', N'9785171122346', 560.00, 8),
    (N'Сияние', N'Стивен', N'Кинг', N'9785171122347', 990.00, 6),
    (N'Оно', N'Стивен', N'Кинг', N'9785171122348', 1190.00, 3),
    (N'Зов предков', N'Джек', N'Лондон', N'9785171122349', 450.00, 9)
) AS v(Title, FirstName, LastName, ISBN, Price, StockQuantity)
INNER JOIN dbo.Authors a ON a.FirstName = v.FirstName AND a.LastName = v.LastName
WHERE NOT EXISTS (SELECT 1 FROM dbo.Books b WHERE b.ISBN = v.ISBN);
GO

/* Customers for order, join and aggregation practice. */
INSERT dbo.Customers (FullName, Phone)
SELECT v.FullName, v.Phone
FROM (VALUES
    (N'Иван Петров', N'+79990000001'),
    (N'Анна Смирнова', N'+79990000002'),
    (N'Максим Соколов', N'+79990000003'),
    (N'Мария Кузнецова', N'+79990000004'),
    (N'Артём Попов', N'+79990000005'),
    (N'Екатерина Васильева', N'+79990000006'),
    (N'Дмитрий Новиков', N'+79990000007'),
    (N'Алина Морозова', N'+79990000008'),
    (N'Кирилл Волков', N'+79990000009'),
    (N'София Павлова', N'+79990000010'),
    (N'Никита Семёнов', N'+79990000011'),
    (N'Полина Фёдорова', N'+79990000012')
) AS v(FullName, Phone)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Customers c WHERE c.Phone = v.Phone);
GO

/* Several orders per customer, with different dates and statuses. */
INSERT dbo.Orders (CustomerID, OrderDate, OrderStatus)
SELECT c.CustomerID, v.OrderDate, v.OrderStatus
FROM (VALUES
    (N'+79990000001', CONVERT(DATETIME2(0), '2025-01-15T12:00:00', 126), N'Выдан'),
    (N'+79990000002', CONVERT(DATETIME2(0), '2025-02-03T10:30:00', 126), N'Оплачен'),
    (N'+79990000003', CONVERT(DATETIME2(0), '2025-02-11T14:15:00', 126), N'Новый'),
    (N'+79990000004', CONVERT(DATETIME2(0), '2025-03-01T09:00:00', 126), N'Выдан'),
    (N'+79990000005', CONVERT(DATETIME2(0), '2025-03-12T16:45:00', 126), N'Отменён'),
    (N'+79990000006', CONVERT(DATETIME2(0), '2025-04-05T11:20:00', 126), N'Оплачен'),
    (N'+79990000007', CONVERT(DATETIME2(0), '2025-04-19T13:10:00', 126), N'Выдан'),
    (N'+79990000008', CONVERT(DATETIME2(0), '2025-05-02T15:00:00', 126), N'Новый'),
    (N'+79990000009', CONVERT(DATETIME2(0), '2025-05-17T12:40:00', 126), N'Выдан'),
    (N'+79990000010', CONVERT(DATETIME2(0), '2025-06-08T17:25:00', 126), N'Оплачен'),
    (N'+79990000011', CONVERT(DATETIME2(0), '2025-06-21T10:00:00', 126), N'Выдан'),
    (N'+79990000012', CONVERT(DATETIME2(0), '2025-07-04T18:30:00', 126), N'Новый'),
    (N'+79990000001', CONVERT(DATETIME2(0), '2025-07-15T12:00:00', 126), N'Оплачен'),
    (N'+79990000003', CONVERT(DATETIME2(0), '2025-08-02T09:45:00', 126), N'Выдан'),
    (N'+79990000006', CONVERT(DATETIME2(0), '2025-08-19T14:00:00', 126), N'Новый')
) AS v(Phone, OrderDate, OrderStatus)
INNER JOIN dbo.Customers c ON c.Phone = v.Phone
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Orders o
    WHERE o.CustomerID = c.CustomerID AND o.OrderDate = v.OrderDate
);
GO

/* Order lines: multiple books in many orders for JOIN and GROUP BY exercises. */
INSERT dbo.OrderItems (OrderID, BookID, Quantity, UnitPrice)
SELECT o.OrderID, b.BookID, v.Quantity, b.Price
FROM (VALUES
    (N'+79990000001', CONVERT(DATETIME2(0), '2025-01-15T12:00:00', 126), N'9785170907100', 1),
    (N'+79990000001', CONVERT(DATETIME2(0), '2025-01-15T12:00:00', 126), N'9785170733366', 1),
    (N'+79990000002', CONVERT(DATETIME2(0), '2025-02-03T10:30:00', 126), N'9785171122334', 2),
    (N'+79990000002', CONVERT(DATETIME2(0), '2025-02-03T10:30:00', 126), N'9785171122338', 1),
    (N'+79990000003', CONVERT(DATETIME2(0), '2025-02-11T14:15:00', 126), N'9785171122336', 1),
    (N'+79990000004', CONVERT(DATETIME2(0), '2025-03-01T09:00:00', 126), N'9785171122337', 1),
    (N'+79990000004', CONVERT(DATETIME2(0), '2025-03-01T09:00:00', 126), N'9785171122341', 1),
    (N'+79990000005', CONVERT(DATETIME2(0), '2025-03-12T16:45:00', 126), N'9785171122343', 1),
    (N'+79990000006', CONVERT(DATETIME2(0), '2025-04-05T11:20:00', 126), N'9785171122345', 1),
    (N'+79990000007', CONVERT(DATETIME2(0), '2025-04-19T13:10:00', 126), N'9785171122346', 2),
    (N'+79990000008', CONVERT(DATETIME2(0), '2025-05-02T15:00:00', 126), N'9785171122347', 1),
    (N'+79990000009', CONVERT(DATETIME2(0), '2025-05-17T12:40:00', 126), N'9785171122348', 1),
    (N'+79990000010', CONVERT(DATETIME2(0), '2025-06-08T17:25:00', 126), N'9785171122349', 2),
    (N'+79990000011', CONVERT(DATETIME2(0), '2025-06-21T10:00:00', 126), N'9785171122335', 1),
    (N'+79990000012', CONVERT(DATETIME2(0), '2025-07-04T18:30:00', 126), N'9785171122340', 1),
    (N'+79990000001', CONVERT(DATETIME2(0), '2025-07-15T12:00:00', 126), N'9785171122342', 2),
    (N'+79990000003', CONVERT(DATETIME2(0), '2025-08-02T09:45:00', 126), N'9785171122344', 1),
    (N'+79990000006', CONVERT(DATETIME2(0), '2025-08-19T14:00:00', 126), N'9785171122339', 1)
) AS v(Phone, OrderDate, ISBN, Quantity)
INNER JOIN dbo.Customers c ON c.Phone = v.Phone
INNER JOIN dbo.Orders o ON o.CustomerID = c.CustomerID AND o.OrderDate = v.OrderDate
INNER JOIN dbo.Books b ON b.ISBN = v.ISBN
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.OrderItems oi
    WHERE oi.OrderID = o.OrderID AND oi.BookID = b.BookID
);
GO

/* Notes used by the demo application. */
INSERT dbo.Notes (Title, Content, UserLogin)
SELECT v.Title, v.Content, N'admin'
FROM (VALUES
    (N'Проверить остатки', N'Сверить количество книг на складе.'),
    (N'Новые поступления', N'Подготовить список книг для следующей поставки.'),
    (N'Заказы недели', N'Проверить неоплаченные и новые заказы.'),
    (N'Популярные авторы', N'Посмотреть продажи книг Толкина и Достоевского.'),
    (N'Инвентаризация', N'Сравнить фактические остатки с данными базы.')
) AS v(Title, Content)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Notes n WHERE n.Title = v.Title AND n.UserLogin = N'admin'
);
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
