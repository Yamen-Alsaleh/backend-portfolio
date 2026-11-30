-- Part 1
CREATE DATABASE PracticeDelivery COLLATE SQL_Latin1_General_CP1_CI_AS;

use PracticeDelivery;

create table TypeTest (
	Phone int,
	Price float,
	Name varchar(20)
);

INSERT INTO TypeTest (Phone, Price, Name) VALUES ('0791112233', 0.1, N'سارة');


SELECT * FROM TypeTest;


SELECT * FROM TypeTest WHERE Price * 3 = 0.3;

-- Part 2
CREATE TABLE TypeTest2(
	Phone varchar(15),
	Price decimal(18,3),
	Name nvarchar(20)
);

Insert into TypeTest2 (Phone, Price, Name)
Values ('0791112233', 0.1, N'سارة');


Select * from TypeTest2;
Select * From TypeTest2 where Price * 3 = 0.3;

INSERT INTO TypeTest2 (Phone, Price, Name) VALUES ('0790000000', 1, 'سارة');
SELECT * FROM TypeTest2;

Drop Table TypeTest;
Drop Table TypeTest2;

-- Part 3
Create Table Customer (
	Id int identity(1,1) Primary key,
	FirstName nvarchar(50) not null,
	LastName nvarchar(50) not null,
	Phone varchar(15) not null,
	Email varchar(100) Null,
	Gender tinyint not null
);

Insert into Customer (FirstName, LastName, Phone, Email, Gender)
Values (N'Jack', N'Morgen', '0791112233', 'jack@example.com', 0);

INSERT INTO Customer (FirstName, LastName, Phone, Email, Gender) VALUES
    (N'Emma', N'Hughes', '0772223344', 'emma.hughes@example.com', 1),
    (N'Michael', N'Brown', '0783334455', NULL, 0),
    (N'Sarah', N'Connor', '0794445566', 'sarah.connor@example.com', 1);

Select * from Customer;

INSERT INTO Customer (FirstName, Phone, Gender) VALUES (N'Daniel', '0775556677', 0);

INSERT INTO Customer (FirstName, LastName, Phone, Email, Gender)
VALUES (N'Daniel', N'Stone', '0775556677', 'daniel@example.com', 0);

SELECT * FROM Customer;

-- Part 4

-- 4.a
select FirstName, Phone from Customer;

-- 4.b
select * from Customer where Gender = 1;

-- 4.c
select * from Customer where LastName LIKE N'H%';

-- 4.d
select * from Customer where Id in (2,3);

-- 4.e
select * from Customer order by LastName DESC;

-- 4.f
select Top 2 * from Customer order by Id DESC;

-- 4.g
select Distinct Gender from Customer;

-- Part 5
create table Store(
	Id int Identity(1,1) Primary Key,
	Name nvarchar(100) not null,
	Type varchar(1) not null,
	AddressId int not null
);

create table [Order](
	Id int Identity(1,1) Primary Key,
	OrderDate datetime2(0) not null,
	PickupTime datetime2(0) null,
	DeliveryTime datetime2(0) null,
	Status tinyint not null,
	Price decimal(18,3) not null,
	CustomerId int not null,
	StoreId int not null,
	DriverId int null,
	DeliveryAddressId int not null
);

insert into Store (Name, Type, AddressId)
values (N'Burger Spot', 'R', 1),
	(N'Shawarma Corner', 'R', 2),
	(N'Fresh Market', 'G', 3);

insert into [Order] (OrderDate, PickupTime, DeliveryTime, Status, Price, CustomerId, StoreId, DriverId, DeliveryAddressId)
values ('2026-04-28 12:10', '2026-04-28 12:30', '2026-04-28 12:55', 2, 8.750, 1, 1, 1, 7),
	('2026-04-29 19:05', '2026-04-29 19:20', '2026-04-29 19:48', 2, 23.400, 2, 3, 2, 9),
	('2026-04-30 13:40', NULL, NULL, 3, 5.250, 3, 2, NULL, 10),
	('2026-04-30 20:15', NULL, NULL, 0, 12.500, 4, 1, NULL, 11),
	('2026-04-30 20:40', NULL, NULL, 0, 6.000, 1, 2, NULL, 7);

select * from Store;
Select * from [Order];


-- Part 6
Select * from Customer where Id = 1;

Begin TRANSACTION;

Update Customer SET LastName = N'Morgan' where Id = 1;

Select * from Customer Where Id = 1;


Select * from Customer Where Id = 1;

Begin Transaction;
Update Customer Set Phone = '0781112233' where id=1;

INSERT INTO Customer (FirstName, LastName, Phone, Email, Gender)
VALUES (N'Jack', N'Morgen', '0791112233', 'jack@example.com', 0);

SELECT * FROM Customer WHERE FirstName = N'Jack';

Delete from Customer where Id = 7;


BEGIN TRANSACTION;

UPDATE Customer SET LastName = N'Oops';

SELECT * FROM Customer;

ROLLBACK;

SELECT * FROM Customer;

Select * From [Order] where Status = 0;

Begin transaction;
Update [Order] set Status = 3 where Status = 0;

commit;
select * from [Order];