-- Part 0

-- Q1
Select Count(*) from [Order] as o
join Customer as c on o.CustomerId = c.Id
where c.FirstName = N'Jack';

-- Q2
Select d.FirstName, d.LastName from Driver as d
join [Order] as o on o.DriverId = d.Id
where o.Id = 21;

-- Q3
Select d.FirstName, d.LastName from Driver as d
join Vehicle as v on v.DriverId = d.Id
Group By d.FirstName, d.LastName
Having Count(d.Id) > 1;

-- Q4
Select Distinct a.* From [Order] as o
join Address as a on o.DeliveryAddressId = a.Id
join Customer as c on o.CustomerId = c.Id
where c.FirstName = N'Jack';

-- Q10
Select Count(o.Id) from [Order] as o
join Store as s on o.StoreId = s.Id
where o.Status = 3 and s.Name = N'Corner Grocery';

-- Q11
Update Store Set Name = N'New_Name' where Name = N'Burger Spot';

-- Part 1
BEGIN TRANSACTION;

INSERT INTO License (LicenseNo, ExpiryDate, DriverId) VALUES ('DL-999999', '2030-01-01', 1);

SELECT LicenseNo, DriverId FROM License WHERE DriverId = 1;

ROLLBACK;

BEGIN TRANSACTION;

ALTER TABLE License ADD CONSTRAINT UQ_License_Driver UNIQUE (DriverId);

INSERT INTO License (LicenseNo, ExpiryDate, DriverId) VALUES ('DL-999999', '2030-01-01', 1);

ROLLBACK;