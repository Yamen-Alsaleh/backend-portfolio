# B05 Cheat Sheet

- **One-to-one in SQL**: use a foreign key plus a `UNIQUE` constraint (for example `Cart.CustomerId`).
- **Snapshot/copy data**: copy values into order tables at checkout so history stays correct when menu data changes later.
- **Soft delete / inactive flag**: use `IsActive = 0` instead of deleting a row when other history still depends on it.
- **`INSERT ... SELECT`**: copies rows from a query into another table in one statement.
- **`CASE`**: turns code values into readable names in query results (but names are duplicated in queries unless stored in a lookup table).