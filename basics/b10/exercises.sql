-- SQL 1.a
with orders as (
	Select CustomerId, [Order].Id,OrderDate,StoreId, ROW_Number() Over(Partition By CustomerId Order By OrderDate) as OrderNumber 
	from [Order]
)

Select FirstName, LastName, o.OrderDate, s.Name from Customer as c
join orders as o on o.CustomerId = c.Id
join Store as s on o.StoreId = s.Id
where OrderNumber = 1
Order By o.OrderDate

-- SQL 1.b
with orders as (
	select o.Id, o.Price, o.StoreId, ROW_NUMBER() over (Partition by StoreId Order By Price Desc, Id)  as OrderNumber
	from [Order] as o where o.Status = 2
)

Select s.Name, o.Id , o.Price from Store as s
join orders as o on o.StoreId = s.Id
Where OrderNumber <= 2
Order By s.Name, OrderNumber