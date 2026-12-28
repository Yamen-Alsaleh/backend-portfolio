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

## Part 6

## migration
dotnet ef migrations script --project Things.Data --startup-project Things.Api --output basics/b10/initial-create.sql