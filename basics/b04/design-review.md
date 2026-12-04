# Design review

## Order items are missing

- What is wrong: the `[Order]` table stores order totals (`Price`) but there is no table for the items inside an order (no rows for product/item name, quantity, or item price per order).
- Which question it blocks: Q5 and Q6.
- Which rule it breaks: when one row needs many of something, the many go in their own table, and each row points back to its "one" row (Part 2).
- My idea for a fix: add an `OrderItem` table where each row has an `OrderId`, the item name (or a `ProductId`), a quantity, and a unit price.

## Saved addresses do not point back to a customer

- What is wrong: the `Address` table stores addresses (including homes and workplaces), but it has no `CustomerId` column to show which customer saved the address.
- Which question it blocks: Q4 and Q7.
- Which rule it breaks: when one row needs many of something, the many go in their own table and each one points back to its row; here the "many" table exists, but it does not point back (Part 2).
- My idea for a fix: add a `CustomerId` foreign key column to `Address` (nullable for store addresses, or split store/customer addresses) so each saved address points to its customer.

## Store name is stored in two places

- What is wrong: the store name is stored in `Store.Name` and again in `Address.Title` for store address rows (e.g., Burger Spot appears in both).
- Which question it blocks: Q11.
- Which rule it breaks: each fact lives in one place (normalization, Part 3).
- My idea for a fix: keep the store name only in `Store.Name` and use `Address.Title` for a general address label (or remove the duplicated title for store addresses).

## Order status codes have no names in the database

- What is wrong: `[Order].Status` stores numeric codes (`0`, `1`, `2`, `3`) but there is no table that maps these codes to their meanings.
- Which question it blocks: Q8.
- Which rule it breaks: a code value is not self-describing; without a codes/lookup table in the database, the meaning of the code lives outside the data (Part 5, "A code with a meaning").
- My idea for a fix: add an `OrderStatus` table with the code and its name, and make `[Order].Status` a foreign key to that table.

## Order times do not store a timezone

- What is wrong: `[Order].OrderDate`, `[Order].PickupTime`, and `[Order].DeliveryTime` are `datetime2(0)` values with no timezone or UTC offset.
- Which question it blocks: Q9.
- Which rule it breaks: a time fact must be stored with enough context to know the exact moment it represents; storing a local-looking time with no timezone leaves the meaning ambiguous (Part 5).
- My idea for a fix: store order times as `datetimeoffset` (or store UTC times consistently and document/convert to Amman time when displaying).

## Address coordinates are stored in a vague text column

- What is wrong: `Address.Location` stores coordinates as text like `31.9950,35.8360`, and the column name does not clearly say it holds coordinates.
- Which question it blocks: Q7 (it makes "closest to" hard to calculate reliably).
- Which rule it breaks: a name says exactly what the column holds (Part 4, rule 7); also the value is not stored in a precise, purpose-built format for coordinates.
- My idea for a fix: rename/split it into clear coordinate fields (for example `Latitude` and `Longitude` as `decimal` columns) or use a proper spatial/location type.

## A driver can have more than one license in the schema

- What is wrong: `License.DriverId` is a foreign key to `Driver.Id`, but it has no `UNIQUE` constraint, so the database allows multiple license rows for the same driver.
- Which question it blocks: it blocks none of Q1-Q11, but it allows wrong data (one driver recorded with more than one license).
- Which rule it breaks: a one-to-one relationship needs the pointer column to be unique (Part 1).
- My idea for a fix: add `CONSTRAINT UQ_License_Driver UNIQUE (DriverId)` to the `License` table.

## Diagram

```mermaid
erDiagram
    Customer ||--o{ Order : places
    Store ||--o{ Order : receives
    Driver |o--o{ Order : delivers
    Address ||--o{ Order : assigns
    Address ||--o{ Store : assigns
    Driver ||--o{ License : owns
    Driver ||--o{ Vehicle : drives
```