-- SQL 1
Select o.*, c.FirstName as Customer_First_name, s.Name as Store, d.FirstName as Drever_First_Name from [Order] as o
join Customer as c on c.Id = o.CustomerId
join Store as s on s.Id = o.StoreId
join Driver as d on o.DriverId = d.Id
Where o.Status = 2 and o.OrderDate >= '2026-04-01 00:00:00'
Order by o.OrderDate;

-- SQL 2
--a
Select c.FirstName, c.LastName from Customer as c
where c.Id In (Select o.CustomerId from [Order] as o
where o.Status = 3);
--b
Select s.Name from Store as s
where Exists (Select 1 From [Order] as o
where o.StoreId = s.Id and o.Status = 0);