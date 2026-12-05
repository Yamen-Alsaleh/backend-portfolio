-- SQL 1
use PracticeDelivery;
CREATE TABLE PendingCall (
    OrderId int NOT NULL,
    FirstName nvarchar(50) NOT NULL,
    Phone varchar(15) NOT NULL
);

INSERT INTO PendingCall (OrderId, FirstName, Phone)
SELECT o.Id, c.FirstName, c.Phone
FROM [Order] AS o
JOIN Customer AS c ON c.Id = o.CustomerId
WHERE o.Status = 0;

SELECT * FROM PendingCall;

BEGIN TRANSACTION;

UPDATE Customer SET Phone = '0700000000' WHERE Id = 5;

SELECT Id, FirstName, Phone FROM Customer WHERE Id = 5;

SELECT * FROM PendingCall WHERE OrderId = 54;

Rollback;

CREATE TABLE AprilDelivery (
    OrderId int NOT NULL,
    OrderDate datetime2(0) NOT NULL,
    StoreName nvarchar(100) NOT NULL,
    Price decimal(18,3) NOT NULL
);

INSERT INTO AprilDelivery (OrderId, OrderDate, StoreName, Price)
SELECT o.Id, o.OrderDate, s.Name, o.Price
FROM [Order] AS o
JOIN Store AS s ON s.Id = o.StoreId
WHERE o.Status = 2
  AND o.OrderDate >= '2026-04-01'
  AND o.OrderDate < '2026-05-01';

SELECT OrderId, OrderDate, StoreName, Price
FROM AprilDelivery
ORDER BY OrderDate, OrderId;

DROP TABLE PendingCall;
DROP TABLE AprilDelivery;

-- SQL 2.a
SELECT
    CASE Status
        WHEN 0 THEN 'Pending'
        WHEN 1 THEN 'In progress'
        WHEN 2 THEN 'Delivered'
        WHEN 3 THEN 'Cancelled'
    END AS StatusName,
    COUNT(*) AS OrderCount
FROM [Order]
GROUP BY Status
ORDER BY Status;

-- SQL 2.b
SELECT
    CASE
        WHEN Price < 10 THEN 'Small'
        WHEN Price < 20 THEN 'Medium'
        ELSE 'Large'
    END AS OrderSize,
    COUNT(*) AS OrderCount
FROM [Order]
GROUP BY
    CASE
        WHEN Price < 10 THEN 'Small'
        WHEN Price < 20 THEN 'Medium'
        ELSE 'Large'
    END
ORDER BY
    CASE
        WHEN CASE
            WHEN Price < 10 THEN 'Small'
            WHEN Price < 20 THEN 'Medium'
            ELSE 'Large'
        END = 'Small' THEN 1
        WHEN CASE
            WHEN Price < 10 THEN 'Small'
            WHEN Price < 20 THEN 'Medium'
            ELSE 'Large'
        END = 'Medium' THEN 2
        ELSE 3
    END;