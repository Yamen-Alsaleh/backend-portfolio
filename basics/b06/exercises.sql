-- SQL 1.a
Select FirstName, LastName from Customer where Email is NULL;

-- SQL 1.b
Select coalesce(d.FirstName, 'no driver'), Count(o.Id) from Driver as d 
right join [Order] as o on o.DriverId = d.Id
group by d.FirstName

-- SQL 2.a
Select Count(*) from Customer as c
join [Order] as o on o.CustomerId = c.Id 
where c.Email is NULL and o.Status = 0;

Begin transaction;
Update [Order] SET Status = 3
where Status = 0 and CustomerId IN (Select Id from Customer where Email is NULL)
Rollback;