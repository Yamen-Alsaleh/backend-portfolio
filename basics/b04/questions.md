# 1. How many orders did Jack place?
9 Orders
Select Count(*) from [Order] as o
join Customer as c on o.CustomerId = c.Id
where c.FirstName = N'Jack';

# 2. Which driver delivered order 21?
Chris Baker
Select d.FirstName, d.LastName from Driver as d
join [Order] as o on o.DriverId = d.Id
where o.Id = 21;

# 3. Which drivers have more than one vehicle?
Mark Evans
Select d.FirstName, d.LastName from Driver as d
join Vehicle as v on v.DriverId = d.Id
Group By d.FirstName, d.LastName
Having Count(d.Id) > 1;

# 4. Which addresses did Jack save in the app?
7	Home	Amman	Khalda	Al-Rihan St	12	31.9950,35.8360	0
8	Work	Amman	Abdali	Al-Abdali Blvd	3	31.9620,35.9100	1
Select Distinct a.* From [Order] as o
join Address as a on o.DeliveryAddressId = a.Id
join Customer as c on o.CustomerId = c.Id
where c.FirstName = N'Jack';

# 5. What was inside order 23? Which items, and how many of each?
Can't answer that as there is not details about what inside each order the database don't have this information

# 6. How much did each item in order 23 cost?
Can't answer that as there is no details about items inside each order 

# 7. Which store is closest to Sarah's home?
Can't answer that as there is no details of the exact distance between each store and each address the customer entered

# 8. Show every order with the name of its status, like "Delivered".
There is no way to convert a status from an int value to a string as far as I know

# 9. At what time in Amman was order 60 placed?
We don't know the OrderDate was based on what timezone

# 10. How many orders did Corner Grocery cancel?
0
Select Count(o.Id) from [Order] as o
join Store as s on o.StoreId = s.Id
where o.Status = 3 and s.Name = N'Corner Grocery';

# 11. Burger Spot changes its name. Which rows in the database must change?
the Burger Spot row in the Store Table and Address table in the title column

Update Store Set Name = N'New_Name' where Name = N'Burger Spot';
Update Address Set Title = N'New_Name' where Title = N'Burger Spot';