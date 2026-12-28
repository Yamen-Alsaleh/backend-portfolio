IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Customer] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [Phone] varchar(15) NOT NULL,
    [Gender] tinyint NOT NULL,
    CONSTRAINT [PK_Customer] PRIMARY KEY ([Id])
);

CREATE TABLE [Driver] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [Phone] varchar(15) NOT NULL,
    CONSTRAINT [PK_Driver] PRIMARY KEY ([Id])
);

CREATE TABLE [Store] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Kind] tinyint NOT NULL,
    [Latitude] decimal(9,6) NOT NULL,
    [Longitude] decimal(9,6) NOT NULL,
    [OpensAt] time(0) NOT NULL,
    [ClosesAt] time(0) NOT NULL,
    [IsAcceptingOrders] bit NOT NULL,
    [DeliveryFee] decimal(18,3) NOT NULL,
    CONSTRAINT [PK_Store] PRIMARY KEY ([Id])
);

CREATE TABLE [Address] (
    [Id] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [City] nvarchar(50) NOT NULL,
    [Area] nvarchar(50) NOT NULL,
    [Street] nvarchar(100) NOT NULL,
    [BuildingNo] varchar(10) NOT NULL,
    [Floor] varchar(10) NULL,
    [DriverNote] nvarchar(200) NULL,
    [Latitude] decimal(9,6) NOT NULL,
    [Longitude] decimal(9,6) NOT NULL,
    CONSTRAINT [PK_Address] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Address_Customer_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Cart] (
    [Id] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [StoreId] int NULL,
    CONSTRAINT [PK_Cart] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Cart_Customer_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Cart_Store_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [OptionGroup] (
    [Id] int NOT NULL IDENTITY,
    [StoreId] int NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [MinSelectCount] tinyint NOT NULL,
    [MaxSelectCount] tinyint NOT NULL,
    CONSTRAINT [PK_OptionGroup] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OptionGroup_Store_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Product] (
    [Id] int NOT NULL IDENTITY,
    [StoreId] int NOT NULL,
    [SectionName] nvarchar(50) NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Price] decimal(18,3) NOT NULL,
    [IsSoldOut] bit NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Product] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Product_Store_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [CustomerOrder] (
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

CREATE TABLE [OptionItem] (
    [Id] int NOT NULL IDENTITY,
    [OptionGroupId] int NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [PriceDelta] decimal(18,3) NOT NULL,
    CONSTRAINT [PK_OptionItem] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OptionItem_OptionGroup_OptionGroupId] FOREIGN KEY ([OptionGroupId]) REFERENCES [OptionGroup] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [CartLine] (
    [Id] int NOT NULL IDENTITY,
    [CartId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] int NOT NULL,
    [Note] nvarchar(200) NULL,
    CONSTRAINT [PK_CartLine] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CartLine_Cart_CartId] FOREIGN KEY ([CartId]) REFERENCES [Cart] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CartLine_Product_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Product] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ProductOptionGroup] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [OptionGroupId] int NOT NULL,
    CONSTRAINT [PK_ProductOptionGroup] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductOptionGroup_OptionGroup_OptionGroupId] FOREIGN KEY ([OptionGroupId]) REFERENCES [OptionGroup] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductOptionGroup_Product_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Product] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [OrderLine] (
    [Id] int NOT NULL IDENTITY,
    [CustomerOrderId] int NOT NULL,
    [ProductName] nvarchar(100) NOT NULL,
    [UnitPrice] decimal(18,3) NOT NULL,
    [Quantity] int NOT NULL,
    [Note] nvarchar(200) NULL,
    CONSTRAINT [PK_OrderLine] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderLine_CustomerOrder_CustomerOrderId] FOREIGN KEY ([CustomerOrderId]) REFERENCES [CustomerOrder] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [CartLineOption] (
    [Id] int NOT NULL IDENTITY,
    [CartLineId] int NOT NULL,
    [OptionItemId] int NOT NULL,
    CONSTRAINT [PK_CartLineOption] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CartLineOption_CartLine_CartLineId] FOREIGN KEY ([CartLineId]) REFERENCES [CartLine] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CartLineOption_OptionItem_OptionItemId] FOREIGN KEY ([OptionItemId]) REFERENCES [OptionItem] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [OrderLineOption] (
    [Id] int NOT NULL IDENTITY,
    [OrderLineId] int NOT NULL,
    [OptionName] nvarchar(50) NOT NULL,
    [PriceDelta] decimal(18,3) NOT NULL,
    CONSTRAINT [PK_OrderLineOption] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderLineOption_OrderLine_OrderLineId] FOREIGN KEY ([OrderLineId]) REFERENCES [OrderLine] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Address_CustomerId] ON [Address] ([CustomerId]);

CREATE UNIQUE INDEX [IX_Cart_CustomerId] ON [Cart] ([CustomerId]);

CREATE INDEX [IX_Cart_StoreId] ON [Cart] ([StoreId]);

CREATE INDEX [IX_CartLine_CartId] ON [CartLine] ([CartId]);

CREATE INDEX [IX_CartLine_ProductId] ON [CartLine] ([ProductId]);

CREATE UNIQUE INDEX [IX_CartLineOption_CartLineId_OptionItemId] ON [CartLineOption] ([CartLineId], [OptionItemId]);

CREATE INDEX [IX_CartLineOption_OptionItemId] ON [CartLineOption] ([OptionItemId]);

CREATE UNIQUE INDEX [IX_Customer_Phone] ON [Customer] ([Phone]);

CREATE INDEX [IX_CustomerOrder_AddressId] ON [CustomerOrder] ([AddressId]);

CREATE INDEX [IX_CustomerOrder_CustomerId] ON [CustomerOrder] ([CustomerId]);

CREATE INDEX [IX_CustomerOrder_DeliveryAddressId] ON [CustomerOrder] ([DeliveryAddressId]);

CREATE INDEX [IX_CustomerOrder_DriverId] ON [CustomerOrder] ([DriverId]);

CREATE INDEX [IX_CustomerOrder_StoreId] ON [CustomerOrder] ([StoreId]);

CREATE INDEX [IX_OptionGroup_StoreId] ON [OptionGroup] ([StoreId]);

CREATE INDEX [IX_OptionItem_OptionGroupId] ON [OptionItem] ([OptionGroupId]);

CREATE INDEX [IX_OrderLine_CustomerOrderId] ON [OrderLine] ([CustomerOrderId]);

CREATE INDEX [IX_OrderLineOption_OrderLineId] ON [OrderLineOption] ([OrderLineId]);

CREATE INDEX [IX_Product_StoreId] ON [Product] ([StoreId]);

CREATE INDEX [IX_ProductOptionGroup_OptionGroupId] ON [ProductOptionGroup] ([OptionGroupId]);

CREATE UNIQUE INDEX [IX_ProductOptionGroup_ProductId_OptionGroupId] ON [ProductOptionGroup] ([ProductId], [OptionGroupId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261227215210_InitialCreate', N'10.0.16');

COMMIT;
GO

