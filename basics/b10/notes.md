## Part 0

1- * b10-code-first
  main
the star means it is the active branch that we are usng rn 

2- b10-code-first, main

3-  <ProjectReference Include="..\Things.Service\Things.Service.csproj" />
    <ProjectReference Include="..\Things.Data\Things.Data.csproj" />

4- because the Data layer should be independent of the API layer, preventing circular dependencies and ensuring that changes in the API do not affect the Data project.

## Part 1

1- Enums: 4
      CustomerGender, CustomerOrderPM, CustomerOrderStatus, StoreKind
   Entities: 14
      Customer, Address, Store, Product, OptionGroup, ProductOptionGroup, OptionItem, Cart, CartLine, CartLineOption, Driver, CustomerOrder, OrderLine, OrderLineOption

2- the class uses partial, navigational properties are virtual and it has using System ans System.Collection.Generic

## Part 2

1. CustomerOrder columns and their configuration

| SQL column | Configuration line |
|---|---|
| `Id int IDENTITY(1,1) PRIMARY KEY` | convention |
| `CustomerId int NOT NULL` | `builder.HasOne(order => order.Customer).WithMany().HasForeignKey(order => order.CustomerId);` |
| `StoreId int NOT NULL` | `builder.HasOne(order => order.Store).WithMany().HasForeignKey(order => order.StoreId);` |
| `DeliveryAddressId int NOT NULL` | `builder.HasOne(order => order.DeliveryAddress).WithMany().HasForeignKey(order => order.DeliveryAddressId);` |
| `DriverId int NULL` | `builder.HasOne(order => order.Driver).WithMany().HasForeignKey(order => order.DriverId).IsRequired(false);` |
| `OrderNote nvarchar(200) NULL` | `builder.Property(order => order.OrderNote).HasMaxLength(200);` |
| `PaymentMethod tinyint NOT NULL` | convention |
| `Status tinyint NOT NULL` | convention |
| `DeliveryFee decimal(18,3) NOT NULL` | `builder.Property(order => order.DeliveryFee).HasPrecision(18, 3);` |
| `PlacedAtUtc datetime2(0) NOT NULL` | `builder.Property(order => order.PlacedAtUtc).HasPrecision(0);` |
| `AcceptedAtUtc datetime2(0) NULL` | `builder.Property(order => order.AcceptedAtUtc).HasPrecision(0);` |
| `PickedUpAtUtc datetime2(0) NULL` | `builder.Property(order => order.PickedUpAtUtc).HasPrecision(0);` |
| `DeliveredAtUtc datetime2(0) NULL` | `builder.Property(order => order.DeliveredAtUtc).HasPrecision(0);` |
| `ClosedAtUtc datetime2(0) NULL` | `builder.Property(order => order.ClosedAtUtc).HasPrecision(0);` |
| `CloseReason nvarchar(200) NULL` | `builder.Property(order => order.CloseReason).HasMaxLength(200);` |

2. Configuration lines for unique rules (excluding Cart)

Customer — unique Phone:
```csharp
builder.HasIndex(customer => customer.Phone).IsUnique();
```

ProductOptionGroup — unique ProductId and OptionGroupId combination:
```csharp
builder.HasIndex(productOptionGroup =>
    new { productOptionGroup.ProductId, productOptionGroup.OptionGroupId })
    .IsUnique();
```

CartLineOption — unique CartLineId and OptionItemId combination:
```csharp
builder.HasIndex(cartLineOption =>
    new { cartLineOption.CartLineId, cartLineOption.OptionItemId })
    .IsUnique();
```

## Part 3

1- 20261226153333_InitialCreate
   20261226153333_InitialCreate.Designer
   AppDbContextModelSnapshot

2- 14

3- Status = table.Column<byte>(type: "tinyint", nullable: false),

## Part 4

1- CREATE TABLE [CustomerOrder] (
    [Id] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [StoreId] int NOT NULL,
    [DeliveryAddressId] int NOT NULL,
    [DriverId] int NULL,
    [OrderNote] nvarchar(200) NULL,
    [PaymentMethod] tinyint NOT NULL,
    [Status] tinyint NOT NULL,
    [DeliveryFee] decimal(18,3) NOT NULL,
    [PlacedAtUtc] datetime2(0) NOT NULL,
    [AcceptedAtUtc] datetime2(0) NULL,
    [PickedUpAtUtc] datetime2(0) NULL,
    [DeliveredAtUtc] datetime2(0) NULL,
    [ClosedAtUtc] datetime2(0) NULL,
    [CloseReason] nvarchar(200) NULL,
    [AddressId] int NULL,
    CONSTRAINT [PK_CustomerOrder] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CustomerOrder_Address_AddressId] FOREIGN KEY ([AddressId]) REFERENCES [Address] ([Id]),
    CONSTRAINT [FK_CustomerOrder_Address_DeliveryAddressId] FOREIGN KEY ([DeliveryAddressId]) REFERENCES [Address] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CustomerOrder_Customer_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CustomerOrder_Driver_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Driver] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CustomerOrder_Store_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE CustomerOrder (
    Id int IDENTITY(1,1) PRIMARY KEY,
    CustomerId int NOT NULL,
    StoreId int NOT NULL,
    DeliveryAddressId int NOT NULL,
    DriverId int NULL,
    OrderNote nvarchar(200) NULL,
    PaymentMethod tinyint NOT NULL,
    Status tinyint NOT NULL,
    DeliveryFee decimal(18,3) NOT NULL,
    PlacedAtUtc datetime2(0) NOT NULL,
    AcceptedAtUtc datetime2(0) NULL,
    PickedUpAtUtc datetime2(0) NULL,
    DeliveredAtUtc datetime2(0) NULL,
    ClosedAtUtc datetime2(0) NULL,
    CloseReason nvarchar(200) NULL
);

AddressId is the the migration database but not in the create_database we did in b05

2- Introducing FOREIGN KEY constraint 'FK_CustomerOrder_Customer_CustomerId' on table 'CustomerOrder' may cause cycles or multiple cascade paths. Specify ON DELETE NO ACTION or ON UPDATE NO ACTION, or modify other FOREIGN KEY constraints.
Could not create constraint or index. See previous errors.

Customer → CustomerOrder     Customer → Address → CustomerOrder.

3- 16 CREATE INDEX,  4 CREATE UNIQE INDEX

4- 20261227215210_InitialCreate     10.0.16

## Part 5

1- NULL	NULL	NULL	__EFMigrationsHistory	MigrationId	nvarchar 150    NO
NULL	NULL	NULL	__EFMigrationsHistory	ProductVersion	nvarchar 32    NO

2- for the differences I got these rows:
NULL	NULL	NULL	__EFMigrationsHistory	MigrationId	nvarchar 150    NO
NULL	NULL	NULL	__EFMigrationsHistory	ProductVersion	nvarchar 32    NO
NULL	NULL	NULL	Address	Area	nvarchar 50    NO
NULL	NULL	NULL	Address	BuildingNo	varchar 10    NO
NULL	NULL	NULL	Address	City	nvarchar 50    NO
NULL	NULL	NULL	Address	CustomerId	int  10 0  NO
NULL	NULL	NULL	Address	DriverNote	nvarchar 200    YES
NULL	NULL	NULL	Address	Floor	varchar 10    YES
NULL	NULL	NULL	Address	Id	int  10 0  NO
NULL	NULL	NULL	Address	Latitude	decimal  9 6  NO
NULL	NULL	NULL	Address	Longitude	decimal  9 6  NO
NULL	NULL	NULL	Address	Name	nvarchar 50    NO
NULL	NULL	NULL	Address	Street	nvarchar 100    NO
CustomerAddress	Area	nvarchar 50    NO	NULL	NULL	NULL
CustomerAddress	BuildingNo	nvarchar 10    NO	NULL	NULL	NULL
CustomerAddress	City	nvarchar 50    NO	NULL	NULL	NULL
CustomerAddress	CustomerId	int  10 0  NO	NULL	NULL	NULL
CustomerAddress	DriverNote	nvarchar 200    YES	NULL	NULL	NULL
CustomerAddress	FloorNo	nvarchar 10    YES	NULL	NULL	NULL
CustomerAddress	Id	int  10 0  NO	NULL	NULL	NULL
CustomerAddress	Latitude	decimal  9 6  NO	NULL	NULL	NULL
CustomerAddress	Longitude	decimal  9 6  NO	NULL	NULL	NULL
CustomerAddress	Name	nvarchar 50    NO	NULL	NULL	NULL
CustomerAddress	Street	nvarchar 100    NO	NULL	NULL	NULL
NULL	NULL	NULL	CustomerOrder	AddressId	int  10 0  YES

I had a few mistakes the first one is that the address Table had a different name than my table in MiniMyThings so I changed it in the configuration from builder.ToTable("Address"); to builder.ToTable("CustomerAddress");

the second mistake was the type of BuildingNO and FloorNo in the database they were nvarchar so I removed IsUnicode from the configuration

the third problem was a navigational problem between address and customerOrder I forgot the WithMany empty so I changed it into
builder.HasOne(order => order.DeliveryAddress)
    .WithMany(address => address.CustomerOrders)
    .HasForeignKey(order => order.DeliveryAddressId)
    .OnDelete(DeleteBehavior.Restrict);

3- 

Grill House

11.500

2.000

0

Classic Burger	1
Classic Burger	1
Fries	2

1	11.500
2	4.500

1	2.000
2	0.000

1	1.000
2	1.000

1	6.500
2	4.500

Classic Burger	5.000
Fries	1.250
Cola	0.750

Chicken Sandwich	3.750	1	Ketchup
Cola	0.750	1	

## Part 6

1- pull request number 1 https://github.com/Yamen-Alsaleh/backend-portfolio/pull/1

2- 1 commit and 50 files changed

4- cuz it was ignored by .gitignore

## migration
dotnet ef migrations script --project Things.Data --startup-project Things.Api --output basics/b10/initial-create.sql