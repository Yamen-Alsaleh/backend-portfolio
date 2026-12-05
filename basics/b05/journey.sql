USE MiniMyThings;


-- 1. I sign up
INSERT INTO Customer (Phone, FirstName, LastName, Gender)
VALUES ('0795551234', N'John', N'Doe', 0); -- Id 1, Male

-- 2. I save my addresses
INSERT INTO CustomerAddress (CustomerId, Name, Latitude, Longitude, City, Area, Street, BuildingNo, FloorNo, DriverNote)
VALUES
    (1, N'Home', 31.995012, 35.836104, N'Amman', N'Khalda', N'Wasfi Al-Tal Street', N'14', N'3', N'The blue door, next to the pharmacy.'), -- Id 1
    (1, N'Work', 31.972055, 35.898971, N'Amman', N'Shmeisani', N'Al-Shareef Naser Street', N'18', N'5', NULL); -- Id 2

-- 3. I find a store
INSERT INTO Store (Name, Kind, Latitude, Longitude, OpensAt, ClosesAt, IsAcceptingOrders, DeliveryFee)
VALUES (N'Grill House', 0, 31.993120, 35.841006, '10:00:00', '23:00:00', 1, 1.000); -- Id 1, Restaurant

-- 4. I look at the menu
INSERT INTO Product (StoreId, SectionName, Name, Price, IsSoldOut, IsActive)
VALUES
    (1, N'Burgers', N'Classic Burger', 4.500, 0, 1), -- Id 1
    (1, N'Sandwiches', N'Chicken Sandwich', 3.750, 0, 1), -- Id 2
    (1, N'Sides', N'Fries', 1.250, 0, 1), -- Id 3
    (1, N'Drinks', N'Cola', 0.750, 0, 1); -- Id 4

INSERT INTO OptionGroup (StoreId, Name, MinSelectCount, MaxSelectCount)
VALUES
    (1, N'Size', 1, 1), -- Id 1
    (1, N'Extras', 0, 3), -- Id 2
    (1, N'Sauce', 0, 2); -- Id 3

INSERT INTO ProductOptionGroup (ProductId, OptionGroupId)
VALUES
    (1, 1), -- Classic Burger -> Size
    (1, 2), -- Classic Burger -> Extras
    (1, 3), -- Classic Burger -> Sauce
    (2, 3); -- Chicken Sandwich -> Sauce

INSERT INTO OptionItem (OptionGroupId, Name, PriceDelta)
VALUES
    (1, N'Regular', 0.000), -- Id 1
    (1, N'Large', 1.500), -- Id 2
    (2, N'Cheese', 0.500), -- Id 3
    (2, N'Pickles', 0.000), -- Id 4
    (2, N'Jalapenos', 0.350), -- Id 5
    (3, N'Garlic', 0.000), -- Id 6
    (3, N'Ketchup', 0.000), -- Id 7
    (3, N'Spicy mayo', 0.000); -- Id 8

-- Check: stores John can order from on 2026-11-05 19:30 Amman time
SELECT s.Name
FROM Store AS s
WHERE s.IsAcceptingOrders = 1
  AND CAST('19:30:00' AS time(0)) >= s.OpensAt
  AND CAST('19:30:00' AS time(0)) < s.ClosesAt
  AND EXISTS (
      SELECT 1
      FROM Product AS p
      WHERE p.StoreId = s.Id
        AND p.IsActive = 1
        AND p.IsSoldOut = 0
  );

-- 5. I fill my cart
INSERT INTO Cart (CustomerId, StoreId)
VALUES (1, 1); -- Id 1

INSERT INTO CartLine (CartId, ProductId, Quantity, Note)
VALUES
    (1, 1, 1, N'MORE PICKLES'), -- Id 1: Classic Burger, Large, cheese, pickles, garlic
    (1, 1, 1, NULL),            -- Id 2: Classic Burger, Regular
    (1, 3, 2, NULL);            -- Id 3: 2 Fries

INSERT INTO CartLineOption (CartLineId, OptionItemId)
VALUES
    (1, 2), -- Large
    (1, 3), -- Cheese
    (1, 4), -- Pickles
    (1, 6), -- Garlic
    (2, 1); -- Regular

-- Check: cart product total (price * quantity)
SELECT CAST(SUM(p.Price * cl.Quantity) AS decimal(18,3)) AS CartProductTotal
FROM CartLine AS cl
JOIN Product AS p ON p.Id = cl.ProductId
WHERE cl.CartId = 1;

-- Check: cart option total (option delta * line quantity)
SELECT CAST(SUM(oi.PriceDelta * cl.Quantity) AS decimal(18,3)) AS CartOptionTotal
FROM CartLineOption AS clo
JOIN CartLine AS cl ON cl.Id = clo.CartLineId
JOIN OptionItem AS oi ON oi.Id = clo.OptionItemId
WHERE cl.CartId = 1;

-- 6. I place my order
-- 19:30 Amman = 16:30 UTC
INSERT INTO CustomerOrder (
    CustomerId, StoreId, DeliveryAddressId, DriverId, OrderNote,
    PaymentMethod, Status, DeliveryFee, PlacedAtUtc,
    AcceptedAtUtc, PickedUpAtUtc, DeliveredAtUtc, ClosedAtUtc, CloseReason
)
VALUES (
    1, 1, 1, NULL, N'Please ring the bell twice.',
    0, 0, 1.000, '2026-11-05T16:30:00',
    NULL, NULL, NULL, NULL, NULL
); -- Id 1, Cash, Placed

INSERT INTO OrderLine (CustomerOrderId, ProductName, UnitPrice, Quantity, Note)
SELECT 1, p.Name, p.Price, cl.Quantity, cl.Note
FROM CartLine AS cl
JOIN Product AS p ON p.Id = cl.ProductId
WHERE cl.CartId = 1
ORDER BY cl.Id;

INSERT INTO OrderLineOption (OrderLineId, OptionName, PriceDelta)
SELECT
    CASE cl.Id
        WHEN 1 THEN 1
        WHEN 2 THEN 2
        WHEN 3 THEN 3
    END,
    oi.Name,
    oi.PriceDelta
FROM CartLineOption AS clo
JOIN CartLine AS cl ON cl.Id = clo.CartLineId
JOIN OptionItem AS oi ON oi.Id = clo.OptionItemId
WHERE cl.CartId = 1
ORDER BY cl.Id, clo.Id;

DELETE FROM CartLineOption
WHERE CartLineId IN (SELECT Id FROM CartLine WHERE CartId = 1);

DELETE FROM CartLine
WHERE CartId = 1;

UPDATE Cart SET StoreId = NULL WHERE Id = 1;

-- Check: John's cart lines after checkout
SELECT COUNT(*) AS CartLineCount
FROM CartLine
WHERE CartId = 1;

-- Check: first order lines
SELECT ol.ProductName, ol.Quantity
FROM OrderLine AS ol
WHERE ol.CustomerOrderId = 1
ORDER BY ol.Id;

-- 7. I follow my order
UPDATE CustomerOrder
SET Status = 1, AcceptedAtUtc = '2026-11-05T16:32:00'
WHERE Id = 1; -- Accepted 19:32 Amman

UPDATE CustomerOrder
SET Status = 2, PickedUpAtUtc = '2026-11-05T16:50:00'
WHERE Id = 1; -- On the way 19:50 Amman

-- 8. The driver brings my food
INSERT INTO Driver (FirstName, LastName, Phone)
VALUES (N'Ryan', N'Cooper', '0786660001'); -- Id 1

UPDATE CustomerOrder
SET DriverId = 1,
    Status = 3,
    DeliveredAtUtc = '2026-11-05T17:05:00',
    ClosedAtUtc = '2026-11-05T17:05:00'
WHERE Id = 1; -- Delivered 20:05 Amman

-- 9. A week later
INSERT INTO CartLine (CartId, ProductId, Quantity, Note)
VALUES
    (1, 2, 1, NULL), -- Id 4: Chicken Sandwich
    (1, 4, 1, NULL); -- Id 5: Cola

INSERT INTO CartLineOption (CartLineId, OptionItemId)
VALUES (4, 7); -- Ketchup

-- 13:15 Amman = 10:15 UTC
INSERT INTO CustomerOrder (
    CustomerId, StoreId, DeliveryAddressId, DriverId, OrderNote,
    PaymentMethod, Status, DeliveryFee, PlacedAtUtc,
    AcceptedAtUtc, PickedUpAtUtc, DeliveredAtUtc, ClosedAtUtc, CloseReason
)
VALUES (
    1, 1, 2, NULL, NULL,
    1, 0, 1.000, '2026-11-12T10:15:00',
    NULL, NULL, NULL, NULL, NULL
); -- Id 2, Card, Placed

INSERT INTO OrderLine (CustomerOrderId, ProductName, UnitPrice, Quantity, Note)
SELECT 2, p.Name, p.Price, cl.Quantity, cl.Note
FROM CartLine AS cl
JOIN Product AS p ON p.Id = cl.ProductId
WHERE cl.CartId = 1
ORDER BY cl.Id;

INSERT INTO OrderLineOption (OrderLineId, OptionName, PriceDelta)
SELECT 4, oi.Name, oi.PriceDelta
FROM CartLineOption AS clo
JOIN CartLine AS cl ON cl.Id = clo.CartLineId
JOIN OptionItem AS oi ON oi.Id = clo.OptionItemId
WHERE cl.CartId = 1
ORDER BY clo.Id;

DELETE FROM CartLineOption
WHERE CartLineId IN (SELECT Id FROM CartLine WHERE CartId = 1);

DELETE FROM CartLine
WHERE CartId = 1;

UPDATE Cart SET StoreId = NULL WHERE Id = 1;

UPDATE CustomerOrder
SET Status = 1, AcceptedAtUtc = '2026-11-12T10:16:00'
WHERE Id = 2;

UPDATE CustomerOrder
SET DriverId = 1,
    Status = 2,
    PickedUpAtUtc = '2026-11-12T10:30:00'
WHERE Id = 2;

UPDATE CustomerOrder
SET Status = 3,
    DeliveredAtUtc = '2026-11-12T10:45:00',
    ClosedAtUtc = '2026-11-12T10:45:00'
WHERE Id = 2;

-- 10. A month later
UPDATE Product
SET Price = 5.000
WHERE Id = 1 AND Name = N'Classic Burger';

UPDATE Product
SET IsActive = 0, IsSoldOut = 0
WHERE Id = 2 AND Name = N'Chicken Sandwich';

-- Check: products total per order
SELECT ol.CustomerOrderId,
       CAST(SUM(ol.UnitPrice * ol.Quantity) AS decimal(18,3)) AS ProductTotal
FROM OrderLine AS ol
GROUP BY ol.CustomerOrderId
ORDER BY ol.CustomerOrderId;

-- Check: options total per order
SELECT ol.CustomerOrderId,
       CAST(SUM(ISNULL(olo.PriceDelta, 0) * ol.Quantity) AS decimal(18,3)) AS OptionTotal
FROM OrderLine AS ol
LEFT JOIN OrderLineOption AS olo ON olo.OrderLineId = ol.Id
GROUP BY ol.CustomerOrderId
ORDER BY ol.CustomerOrderId;

-- Check: delivery fee per order
SELECT Id AS OrderId, DeliveryFee
FROM CustomerOrder
ORDER BY Id;

-- Check: two burgers of first order, each with its options added
SELECT ol.Id AS OrderLineId,
       CAST((ol.UnitPrice * ol.Quantity) + SUM(ISNULL(olo.PriceDelta, 0) * ol.Quantity) AS decimal(18,3)) AS LineTotal
FROM OrderLine AS ol
LEFT JOIN OrderLineOption AS olo ON olo.OrderLineId = ol.Id
WHERE ol.CustomerOrderId = 1
  AND ol.ProductName = N'Classic Burger'
GROUP BY ol.Id, ol.UnitPrice, ol.Quantity
ORDER BY ol.Id;

-- Check: menu of Grill House now
SELECT Name, Price
FROM Product
WHERE StoreId = 1
  AND IsActive = 1
ORDER BY Id;

-- Check: lines of second order
SELECT ol.ProductName,
       ol.UnitPrice,
       ol.Quantity,
       ISNULL(STRING_AGG(olo.OptionName, ', '), '') AS Options
FROM OrderLine AS ol
LEFT JOIN OrderLineOption AS olo ON olo.OrderLineId = ol.Id
WHERE ol.CustomerOrderId = 2
GROUP BY ol.Id, ol.ProductName, ol.UnitPrice, ol.Quantity
ORDER BY ol.Id;