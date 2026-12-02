-- Part 1
Alter Table [Order] Add constraint FK_Order_Customer Foreign Key (CustomerId) References Customer(Id);

INSERT INTO [Order] (OrderDate, Status, Price, CustomerId, StoreId, DeliveryAddressId)
VALUES ('2026-04-30 20:55', 0, 5.000, 999, 1, 7);


DELETE FROM Customer WHERE Id = 7;


-- Part 2
Select Distinct DriverId from [Order];
Select Id from Driver;

Select * from [Order] where DriverId = 99;

Begin transaction;
Update [Order] set DriverId = 3 Where Id = 21;
Select * from [Order] where Id =21;
commit;

SELECT name FROM sys.foreign_keys;


-- Part 3
SELECT COUNT(*) AS Orders, SUM(Price) AS Money, AVG(Price) AS AveragePrice,
       MIN(Price) AS Cheapest, MAX(Price) AS MostExpensive
FROM [Order];


SELECT COUNT(*) AS Delivered FROM [Order] WHERE Status = 2;

SELECT COUNT(*) AS AllOrders, COUNT(DriverId) AS WithDriver FROM [Order];

SELECT COUNT(DISTINCT CustomerId) AS Customers FROM [Order];


-- 3.a
Select Count(*) AS Cancelled from [Order] where Status = 3;

-- 3.b
Select Sum(Price) As TotalFromDelivered from [Order] where Status =2;

-- 3.c
Select AVG(Price) As AVG_Price from [Order] where Status = 2;

-- 3.d
Select Count(Email) as #_of_Emails from Customer;

-- Part 4
SELECT Status, COUNT(*) AS Orders
FROM [Order]
GROUP BY Status;

SELECT CustomerId, OrderDate, COUNT(*) FROM [Order] GROUP BY CustomerId;

Select StoreId, Sum(Price) As Money from [Order]
Where Status =2 Group By StoreId Order by Money DESC;

Select CustomerId, COUNT(*) AS Orders from [Order]
Group by CustomerId Having Count(*) > 5;

Select DriverId, Count(*) As Orders from [Order]
Group by DriverId;

-- 4.a
Select StoreId , Count(*) As Orders from [Order]
Group by StoreId;

-- 4.b
Select StoreId , Count(*) As Orders from [Order]
Group by StoreId Having Count(*) > 12;

-- 4.c
Select CustomerId, Count(*) as Orders from [Order]
Group by CustomerId Order by Orders DESC; -- 11

-- Part 5
Select o.id, c.FirstName, c.LastName, o.Price from [Order] as o
Join Customer as c on o.CustomerId = c.Id 
where o.Price > 30 Order by o.Price DESC;

SELECT COUNT(*) FROM [Order];

SELECT COUNT(*)
FROM [Order] AS o
JOIN Driver AS d ON d.Id = o.DriverId;


SELECT o.Id, c.FirstName AS Customer, s.Name AS Store, d.FirstName AS Driver
FROM [Order] AS o
JOIN Customer AS c ON c.Id = o.CustomerId
JOIN Store AS s ON s.Id = o.StoreId
JOIN Driver AS d ON d.Id = o.DriverId
WHERE o.Id = 7;

-- Part 6
SELECT COUNT(*)
FROM [Order] AS o
LEFT JOIN Driver AS d ON d.Id = o.DriverId;


SELECT c.FirstName, c.LastName, COUNT(o.Id) AS Orders
FROM Customer AS c
LEFT JOIN [Order] AS o ON o.CustomerId = c.Id
GROUP BY c.Id, c.FirstName, c.LastName
ORDER BY Orders DESC;

SELECT s.Name, COUNT(o.Id) AS Orders
FROM [Order] AS o
RIGHT JOIN Store AS s ON s.Id = o.StoreId
GROUP BY s.Id, s.Name;

SELECT COUNT(*)
FROM Driver AS d
FULL JOIN [Order] AS o ON o.DriverId = d.Id;

-- Part 7
SELECT COUNT(*) FROM [Order] WHERE DriverId = 2;

SELECT COUNT(*)
FROM [Order] AS o
JOIN Vehicle AS v ON v.DriverId = o.DriverId
WHERE o.DriverId = 2;

SELECT SUM(Price) FROM [Order] WHERE DriverId = 2 AND Status = 2;

SELECT SUM(o.Price)
FROM [Order] AS o
JOIN Vehicle AS v ON v.DriverId = o.DriverId
WHERE o.DriverId = 2 AND o.Status = 2;
