/*
  BookstoreDB: дополняет УЖЕ СУЩЕСТВУЮЩУЮ базу тестовыми данными.
  Не создаёт и не удаляет базу данных или таблицы.
  Повторный запуск не добавляет дубликаты.
*/
USE [BookstoreDB];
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
    (N'Собачье сердце', N'Михаил', N'Булгаков', N'9785170000001', 540.00, 9),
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
