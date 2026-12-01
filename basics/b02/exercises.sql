Select * from Customer;
Select * from Address;
Select * from Store;
Select * from Driver;
Select * from License;
Select * from Vehicle;
Select * from [Order];


-- 7.a
Select FirstName, LastName, Phone from Customer where Gender = 1;

-- 7.b
Select FirstName, LastName, Phone from Driver where Status = 1;

-- 7.c
Select Id, OrderDate, Price from [Order] where Status =1 order by OrderDate;

-- 7.d
Select Id, Price, Status from [Order] where Price > 30 Order by Price DESC;

-- 7.e
Select Top 5 Id, Price from [Order] where Status = 2 Order by Price;

-- 7.f
Select * from Store where Type = 'R';

-- 7.g
Select * from Customer where LastName like N'S%';

-- 7.h
Select * from [Order] where StoreId = 1 AND OrderDate >= '2026-04-01 00:00:00' Order by OrderDate DESC;

-- 7.i
select Distinct City from Address;

-- 7.j
Select LicenseNo, ExpiryDate from License where ExpiryDate like '2026%';