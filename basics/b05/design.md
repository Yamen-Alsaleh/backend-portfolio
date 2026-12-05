# Design

## Tables

```mermaid
erDiagram
    Customer {
        int Id PK
        varchar(15) Phone UK
        nvarchar(50) FirstName
        nvarchar(50) LastName
        tinyint Gender
    }

    CustomerAddress {
        int Id PK
        int CustomerId FK
        nvarchar(50) Name
        decimal Latitude
        decimal Longitude
        nvarchar(50) City
        nvarchar(50) Area
        nvarchar(100) Street
        nvarchar(10) BuildingNo
        nvarchar(10) FloorNo
        nvarchar(200) DriverNote
    }

    Store {
        int Id PK
        nvarchar(100) Name
        tinyint Kind
        decimal Latitude
        decimal Longitude
        time OpensAt
        time ClosesAt
        bit IsAcceptingOrders
        decimal DeliveryFee
    }

    Product {
        int Id PK
        int StoreId FK
        nvarchar(50) SectionName
        nvarchar(100) Name
        decimal Price
        bit IsSoldOut
        bit IsActive
    }

    OptionGroup {
        int Id PK
        int StoreId FK
        nvarchar(50) Name
        tinyint MinSelectCount
        tinyint MaxSelectCount
    }

    ProductOptionGroup {
        int Id PK
        int ProductId FK
        int OptionGroupId FK
    }

    OptionItem {
        int Id PK
        int OptionGroupId FK
        nvarchar(50) Name
        decimal PriceDelta
    }

    Cart {
        int Id PK
        int CustomerId FK,UK
        int StoreId FK
    }

    CartLine {
        int Id PK
        int CartId FK
        int ProductId FK
        int Quantity
        nvarchar(200) Note
    }

    CartLineOption {
        int Id PK
        int CartLineId FK
        int OptionItemId FK
    }

    Driver {
        int Id PK
        nvarchar(50) FirstName
        nvarchar(50) LastName
        varchar(15) Phone
    }

    CustomerOrder {
        int Id PK
        int CustomerId FK
        int StoreId FK
        int DeliveryAddressId FK
        int DriverId FK
        nvarchar(200) OrderNote
        tinyint PaymentMethod
        tinyint Status
        decimal DeliveryFee
        datetime2 PlacedAtUtc
        datetime2 AcceptedAtUtc
        datetime2 PickedUpAtUtc
        datetime2 DeliveredAtUtc
        datetime2 ClosedAtUtc
        nvarchar(200) CloseReason
    }

    OrderLine {
        int Id PK
        int CustomerOrderId FK
        nvarchar(100) ProductName
        decimal UnitPrice
        int Quantity
        nvarchar(200) Note
    }

    OrderLineOption {
        int Id PK
        int OrderLineId FK
        nvarchar(50) OptionName
        decimal PriceDelta
    }

    Customer ||--o{ CustomerAddress : saves
    Customer ||--o| Cart : owns
    Store ||--o{ Cart : contains
    Cart ||--o{ CartLine : has
    Product ||--o{ CartLine : appears_in
    CartLine ||--o{ CartLineOption : selects
    OptionItem ||--o{ CartLineOption : chosen
    Store ||--o{ Product : sells
    Store ||--o{ OptionGroup : defines
    Product ||--o{ ProductOptionGroup : offers
    OptionGroup ||--o{ ProductOptionGroup : applies_to
    OptionGroup ||--o{ OptionItem : has
    Customer ||--o{ CustomerOrder : places
    Store ||--o{ CustomerOrder : receives
    CustomerAddress ||--o{ CustomerOrder : delivers_to
    Driver |o--o{ CustomerOrder : delivers
    CustomerOrder ||--o{ OrderLine : contains
    OrderLine ||--o{ OrderLineOption : has
```

## Paths

- John to the options he chose for the burgers of his first order: `Customer -> CustomerOrder -> OrderLine -> OrderLineOption`
- Grill House to every product that shows the Sauce option group: `Store -> OptionGroup -> ProductOptionGroup -> Product`
- John's first order to the phone number that the driver calls: `CustomerOrder -> Customer` (the driver's app uses `Customer.Phone`)

## Decisions

### Decision 1: How codes are stored

- The question: Where do the names of codes live (gender, store kind, payment method, order status)?
- The ways I considered: Way A - store the number in the database and define an enum in C# code. Way B - store the number in a lookup table (Id + Name) and point to it with a foreign key.
- My choice: Way A for all codes in this design (`Customer.Gender`, `Store.Kind`, `CustomerOrder.PaymentMethod`, `CustomerOrder.Status`). The columns store small numbers (`tinyint`) and the names will be defined as C# enums in B06.
- Why: The code lists are short and stable (gender, payment method, store kind, order status). Keeping them as enums avoids extra lookup tables and extra joins for every query.
- What it costs: The database alone shows only numbers (like B04 Q8). A wrong number like 9 is not blocked by a foreign key. The meaning of each number must be documented in code and kept in sync with the data.

### Decision 2: Where the cart lives, and what happens at checkout

- The question: Where is the cart stored, which tables hold it, and what happens when the customer places an order?
- The ways I considered: Keep the cart only on the phone (local storage), or keep it in the database. For checkout, either copy cart data into order tables or point the order at cart rows.
- My choice: Keep the cart in the database. The cart is stored in `Cart`, `CartLine`, and `CartLineOption`.
- Why: The story says: "I close the app. An hour later, I open the app on my other phone. My cart is still there, with the same three lines." Local phone storage cannot satisfy this.
- What it costs: The database has extra cart tables and checkout must copy data into order tables and then delete cart rows. This is more work than local-only cart, but it keeps the cart across devices.

Checkout steps (John taps Place order):
1. Insert one row into `CustomerOrder` with `CustomerId`, `StoreId`, `DeliveryAddressId`, `OrderNote`, `PaymentMethod`, `Status` = Placed (0), `DeliveryFee` copied from store checkout value (1.000), and `PlacedAtUtc`.
2. Copy each `CartLine` into `OrderLine` with `INSERT ... SELECT`, copying `ProductName` and `UnitPrice` from `Product` at that moment, plus `Quantity` and `Note` from the cart line.
3. Copy each `CartLineOption` into `OrderLineOption`, copying `OptionName` and `PriceDelta` from `OptionItem` at that moment.
4. Delete the cart's `CartLineOption` rows, then `CartLine` rows (the cart becomes empty; the `Cart` row can remain).

### Decision 3: What the order keeps

- The question: Which values must the order keep as its own copy so history stays correct after menu changes?
- The ways I considered: Store only IDs to `Product`/`OptionItem` and read current values, or snapshot the important values into order tables at checkout.
- My choice: Snapshot order values at checkout.
- Why: Section 10 shows the Classic Burger price changed from 4.500 to 5.000, but the first order still shows 4.500/6.500; and Chicken Sandwich was removed but the second order still shows it.
- What it costs: Order rows store copied values, so they use more space and checkout logic is more complex. But it preserves history.

Values the order keeps its own copy of:
- `CustomerOrder.DeliveryFee` (delivery fee at checkout)
- `CustomerOrder.OrderNote`, `CustomerOrder.PaymentMethod`, `CustomerOrder.PlacedAtUtc` and status times (facts of that order)
- `OrderLine.ProductName` (copy of `Product.Name`)
- `OrderLine.UnitPrice` (copy of `Product.Price`)
- `OrderLine.Quantity`
- `OrderLine.Note`
- `OrderLineOption.OptionName` (copy of `OptionItem.Name`)
- `OrderLineOption.PriceDelta` (copy of `OptionItem.PriceDelta`)

Why this is not one fact stored twice: the product's current price/name is a fact about the menu now. The order line's price/name is a fact about what the customer bought and paid at checkout time. They are different facts that can legitimately have different values.

### Decision 4: When a store removes a product

- The question: What happens when Grill House takes Chicken Sandwich off the menu, and how is "sold out" different from "taken off the menu"?
- The ways I considered: Delete the product row, or keep the row and mark it inactive.
- My choice: Keep the product row and set `Product.IsActive = 0` (soft remove). Do not delete the row.
- Why: Old cart/order references and history need the product row to exist, and the story says the old order still shows Chicken Sandwich after it was removed from the menu.
- What it costs: The `Product` table keeps old inactive rows, and menu queries must filter on `IsActive = 1`.

Answers:
1. I set `Product.IsActive = 0` (and it can also be marked not sold out; the important part is it is no longer active on the menu).
2. John's old order is unchanged because `OrderLine` already stores its own copy (`ProductName`, `UnitPrice`, options). It does not depend on the current `Product` row.
3. `Product.IsSoldOut` means temporarily unavailable but still on the menu ("I can still see it, but I cannot add it to my cart"). `Product.IsActive` means whether the product is on the menu at all. Sold out: `IsActive = 1, IsSoldOut = 1`. Taken off menu: `IsActive = 0`.
Real DELETE attempt (in `my-work.sql`, after `USE MiniMyThings;`):
`sql
BEGIN TRANSACTION;
DELETE FROM Product WHERE Id = 2;
ROLLBACK;
`
SQL Server said:
`text
Msg 547, Level 16, State 1, Line 1
The DELETE statement conflicted with the REFERENCE constraint "FK_ProductOptionGroup_Product". The conflict occurred in database "MiniMyThings", table "dbo.ProductOptionGroup", column 'ProductId'.
The statement has been terminated.
`
This confirms deleting the product row breaks foreign key references, so the safe choice is to soft-remove it with `IsActive = 0`.

## Questions I expect

1. **Why is `CartLineOption` needed instead of storing option IDs in `CartLine`?**
   Because one cart line can have many selected options (for example cheese, pickles, garlic). A single column cannot hold many values, so each selected option is its own row.

2. **Why did you copy product/option values into order tables instead of using foreign keys only?**
   Because menu prices and names can change and products can be removed. The order history must keep what the customer actually bought and paid at the time of the order.

3. **Why does `CustomerOrder` keep `DeliveryAddressId` and also order-time facts?**
   The order needs to know which saved address was chosen. The delivery spot/note are captured as part of the order context; the key history needed by the story is preserved in order/order-line snapshots and the selected address reference.

## Fixed after the defense