# Alter Table [Order] Add constraint FK_Order_Customer Foreign Key (CustomerId) References Customer(Id);
with this query we edited the table and added a FK to it 
a FK is a way to connect two tables with each other based on the key
in this query we connected the customer Id from both tables together so we can't add an order with a customer Id that isn't in the Customer table.

# Aggregate
| Aggregate | It gives you |
|---|---|
| `COUNT(*)` | the number of rows |
| `SUM(Price)` | the total of a column |
| `AVG(Price)` | the average of a column |
| `MIN(Price)` | the smallest value |
| `MAX(Price)` | the biggest value |

they take many rows and put them in a single row by applying the aggregate to them 

# Select StoreId, Sum(Price) As Money from [Order]Where Status =2 Group By StoreId Order by Money DESC

here we started using the Group by wich groups all the rows together based on what you give it

here we grouped all the orders based on the Store Id

if we want to select and aggregate with another normal column like in this example you need to have that column in group by because you cant take multiple rows and match it with a single row

# The Join's

## Inner Join (Join)
Select o.id, c.FirstName, c.LastName, o.Price from [Order] as o Join Customer as c on o.CustomerId = c.Id where o.Price > 30 Order by o.Price DESC;

this is the inner join it joins two tables based on a column values that are found on both tables and it only show ones with values for example in the query above a customer with no orders won't show up cuz his Id is not in the order table

also we can join multiple tables like this 

SELECT o.Id, c.FirstName AS Customer, s.Name AS Store, d.FirstName AS Driver FROM [Order] AS o JOIN Customer AS c ON c.Id = o.CustomerId JOIN Store AS s ON s.Id = o.StoreId JOIN Driver AS d ON d.Id = o.DriverId WHERE o.Id = 7;

## Left Join

SELECT c.FirstName, c.LastName, COUNT(o.Id) AS Orders
FROM Customer AS c
LEFT JOIN [Order] AS o ON o.CustomerId = c.Id
GROUP BY c.Id, c.FirstName, c.LastName
ORDER BY Orders DESC;

it does the same as inner join but it also shows anything from the table on the left of the join in the query and show them all even if they don't have any value 
for example here in the query above it will show all the customers even those who don't have any order yet 

## Right Join 
same as Left join but it does it for the table after the join in the query 

you can replace it with the left join but switch the tables and it will give you the same

