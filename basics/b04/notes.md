## Part 1
1. the license example 
the problem is we want each driver to have one license but the database allows to add many licenses to the same driver to solve this issue we added the constriant unique on the driverId on the license table this way each lisence must have a unique driverId

2. the junction table is Order since it has the Fk CustomerId and StoreId

6. question 4

## Part 2
- One order has many items (order lines). There is no table for them, so the database cannot record what was in an order or how many of each. It blocks Q5 and Q6.
- One customer has many saved addresses. The `Address` table exists, but it does not point back to a customer (no `CustomerId` column). It blocks Q4 and Q7.

## Part 3

1. One kind of thing All rows represent a physical address/location and need the same columns

2. SELECT s.Name, a.Title FROM Store AS s JOIN Address AS a ON s.AddressId = a.Id;

3. 6  the store’s name lives in two places (Store.Name and Address.Title) When the name changes, both rows must be updated 

## Part 4

Order (table name) — breaks rule 6 
ORDER is a reserved SQL keyword (ORDER BY)
every query must write it as [Order] with brackets 

Address.Location — breaks rule 7: The column holds coordinates but Location is vague a clearer name like Coordinates would avoid confusion.

## Part 5
the coordinates problem blocks question 7

2026-12-04 19:25:12.6632254

2026-12-04 16:25:12.6632254

the time problem blocks the question number 9

### A code with a meaning

Code columns (checked against the B02 Part 7 codes table):

- `Customer.Gender` — numbers (`0` = Male, `1` = Female)
- `Address.Type` — numbers (`0` = Home, `1` = Work, `2` = Store)
- `Store.Type` — letters (`R` = Restaurant, `G` = Grocery, `C` = Cafe)
- `Driver.Status` — numbers (`0` = Offline, `1` = Available, `2` = Busy)
- `Vehicle.Type` — numbers (`0` = Motorbike, `1` = Car)
- `Vehicle.Color` — letters (`B` = Black, `W` = White, `R` = Red, `S` = Silver)
- `[Order].Status` — numbers (`0` = Pending, `1` = In progress, `2` = Delivered, `3` = Cancelled)

Does the practice database use one style? No. It mixes numeric codes (`tinyint`) and letter codes (`char(1)`).

This blocks Q8 ("Show every order with the name of its status, like \"Delivered\""), because the database stores only the code and has no table that maps codes to their names.

