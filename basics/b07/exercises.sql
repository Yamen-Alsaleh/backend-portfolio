-- SQL 1.a
Begin Transaction;

Update o set o.Status = 3 from [Order] as o
join Store as s on o.StoreId = s.Id
where o.Status = 0 And s.Type = 'G';

RollBack;

-- SQL 1.b
SELECT DeliveryAddressId, COUNT(DISTINCT CustomerId) AS Customers
FROM [Order]
GROUP BY DeliveryAddressId
HAVING COUNT(DISTINCT CustomerId) > 1;

BEGIN TRANSACTION;

ALTER TABLE Address ADD CustomerId int NULL;

UPDATE A
SET A.CustomerId = O.CustomerId
FROM Address AS A
INNER JOIN [Order] AS O
ON A.Id = O.DeliveryAddressId;

SELECT *
FROM Address
WHERE CustomerId IS NULL;

ROLLBACK;

-- SQL 2.a

Set XACT_ABORT on;

begin transaction;

Update Driver set Status = 2 from Driver where FirstName = N'Tom';

Update [Order] set DriverId = (Select Id from Driver where FirstName = N'Tom')
where Id In (Select Top 2 Id from [Order] where Status = 0 order by OrderDate);

Update [Order] set Status =1 where Id In (Select Top 2 Id from [Order] where Status = 0 order by OrderDate);

RollBack;

-- SQL 2.b

use MiniMyThings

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

Set XACT_ABORT on;
Begin Transaction;

INSERT INTO OrderLine (CustomerOrderId, ProductName, UnitPrice, Quantity, Note)
SELECT 1, p.Name, p.Price, cl.Quantity, cl.Note
FROM CartLine AS cl
JOIN Product AS p ON p.Id = cl.ProductId
WHERE cl.CartId = 1
ORDER BY cl.Id;

COMMIT;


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