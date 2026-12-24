-- SQL 1.a
With DriverMoney As (
	Select d.Id, Sum(o.Price) as Money from Driver as d
	join [Order] as o on o.DriverId = d.Id
	where o.Status=2
	Group By D.Id
)

Select d.FirstName, d.LastName, m.Money from Driver as d
join DriverMoney as m on m.Id = d.Id
WHERE m.Money > (
    SELECT AVG(Money)
    FROM DriverMoney
);

-- SQL 1.b
With StoreMoney As (
	Select s.Id, Sum(o.Price) as Money from Store as s
	join [Order] as o on o.StoreId = s.Id
	where o.Status=2
	Group By s.Id
), MoneyTotal As (select Sum(Money) As total from StoreMoney )

Select s.Name, sm.Money, CAST( sm.Money * 100.00 /mt.total AS decimal(5,2)) as Share from Store as s
join StoreMoney as sm on sm.Id = s.Id 
CROSS JOIN MoneyTotal AS mt
Order by Share DESC;