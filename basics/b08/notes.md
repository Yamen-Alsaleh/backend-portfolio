## Part 0
1- Cart, CartLine, CartLineOption, Customer, CustomerAddress, CustomerOrder, Driver, OptionGroup, OptionItem, OrderLine, OrderLineOptions, Product, ProductOptionGroup, Store, MiniMyThingsContext.

2- 14 tables, 14 Classes

3- warning CS1030: #warning: 'To protect potentially sensitive information in your connection string, you should move it out of source code.

## Part 1

after changing Database=MiniMyThings
System.InvalidOperationException: 'An exception has been raised that is likely due to a transient failure. 

## Part 2

the main two reaons for making appsettings.json :
to keep information hidden outside the code (database connection string)
to change the behaviour of the program without changing the code

what made the program run with 1.250 price for the fries was the appsettings.json copy that the program uses to run the program 

## Part 3

| Column | SQL type | Property | C# type |
|---|---|---|---|
| Id | int | Id | int |
| StoreId | int | StoreId | int |
| SectionName | nvarchar(50) | SectionName | string |
| Name | nvarchar(100) | Name | string |
| Price | decimal | Price | decimal |
| IsSoldOut | bit | IsSoldOut | bool |
| IsActive | bit | IsActive | bool |

| Column | SQL type | Property | C# type |
|---|---|---|---|
| Id | int | Id | int|
| CustomerId | int | CustomerId | int |
| StoreId | int | StoreId | int |
| DeliveryAddressId | int | DeliveryAddressId | int |
| DriverId | int | DriverId | int |
| OrderNote | nvarchar(200) | OrderNote | string |
| PaymentMethod | tinyint | PaymentMethod | byte |
| Status | tinyint | Status | byte |
| DeliveryFee | decimal | DeliveryFee | decimal |
| PlacedAtUtc | datetime2(0) | PlacedAtUtc | DateTime |
| AcceptedAtUtc | datetime2(0) | AcceptedAtUtc | DateTime |
| PickedUpAtUtc | datetime2(0) | PickedUpAtUtc | DateTime |
| DeliveredAtUtc | datetime2(0) | DeliveredAtUtc | DateTime |
| ClosedAtUtc | datetime2(0) | ClosedAtUtc | DateTime |
| CloseReason | nvarchar(200) | CloseReason | string |


for CustomerOrder class reason for each property with ?:
DriverId: might not be set yet after just checking out
OrderNote: might not have any
Accepted/Picked/Delivered/ClosedAtUtc: at some point eachy one might not have happened yet
CloseReason: might not be closed yet

| Code Column | C# type | Enum |
|---|---|---|
| Customer.Gender | byte | CustomerGender |
| Store.Kind | byte | StoreKind |
| CustomerOrder.PaymentMethod | byte | CustomerOrderPM |
| CustomerOrder.Status | byte | CustomerOrderStatus |

In SQL phone has not Null and it is unique key this is the extra compared with the Phone property class

## Part 4

FK_CustomerAddress_Customer => child: CustomerAddress.Customer => parent: Customer.CustomerAdresses
FK_Product_Store => child: Product.Store => parent: Store.Products
FK_Cart_Customer => child: Cart.Customer => parent: Customer.Cart

## Part 5

14 modelBuilder for 14 classes

- the unique rule of your cart, or another unique rule => ALTER TABLE Customer ADD CONSTRAINT UQ_Customer_Phone UNIQUE (Phone); =>  entity.HasIndex(e => e.Phone, "UQ_Customer_Phone").IsUnique();
- a `varchar` column => Phone varchar(15) NOT NULL => entity.Property(e => e.Phone).HasMaxLength(15).IsUnicode(false);
- a `decimal` column => Latitude decimal(9,6) NOT NULL => entity.Property(e => e.Latitude).HasColumnType("decimal(9, 6)");
- a `datetime2(0)` column => PlacedAtUtc datetime2(0) NOT NULL => entity.Property(e => e.PlacedAtUtc).HasPrecision(0);
- the foreign key from your order table to your customer table => entity.HasOne(d => d.Customer).WithMany(p => p.CustomerOrders).HasForeignKey(d => d.CustomerId).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_CustomerOrder_Customer");

## Part 6 

1- public string? Email { get; set; }
2- error CS1061: 'Product' does not contain a definition for 'IsCheap' and no accessible extension method 'IsCheap' accepting a first argument of type 'Product' could be found (are you missing a using directive or an assembly reference?)
3- because the scaffold only rewrites its files not the files we add
4- only the second name of the key changed for each table as we have created the database again

## The scaffold command
dotnet ef dbcontext scaffold "Server=localhost;Database=MiniMyThings;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Entities --force --no-onconfiguring
