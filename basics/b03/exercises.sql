-- 7.a
Select c.FirstName, c.LastName, s.name
From [Order] as o Join Customer as c on o.CustomerId = c.Id
join Store as s on o.StoreId = s.Id where o.Price > 30;

-- 7.b
Select s.Name, Sum(o.Price) as Total
from [Order] as o join Store as s on o.StoreId = s.Id
Group by s.Id, s.name Order by Total DESC;

-- 7.c
Select c.FirstName, c.LastName, Count(o.id) from [Order] as o
join Customer as c on c.Id = o.CustomerId
Group by c.Id, c.FirstName, c.LastName;

-- 7.d
Select d.FirstName, d.LastName, Count(o.Id) from Driver as d
Left Join [Order] as o on d.Id = o.DriverId
group by d.Id, d.FirstName, d.LastName;

-- 7.e
Select c.FirstName, c.LastName, c.Phone from [Order] as o
join Customer as c on o.CustomerId = c.Id
where o.Status = 0;

-- 7.f
Select s.Name from Store as s
Left Join [Order] as o on o.StoreId = s.Id
Group By s.Id, s.Name Having Count(o.Id) = 0;

-- 7.g
Select c.FirstName, c.LastName from Customer as c
Left Join [Order] as o on o.CustomerId = c.Id
Group by c.Id, c.FirstName, c.LastName Having Count(o.id) = 0;