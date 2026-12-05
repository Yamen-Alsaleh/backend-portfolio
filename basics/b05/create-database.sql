USE master;
GO

IF DB_ID(N'MiniMyThings') IS NOT NULL
BEGIN
    ALTER DATABASE MiniMyThings SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MiniMyThings;
END;
GO

CREATE DATABASE MiniMyThings COLLATE SQL_Latin1_General_CP1_CI_AS;
GO

USE MiniMyThings;
GO

CREATE TABLE Customer (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Phone varchar(15) NOT NULL,
    FirstName nvarchar(50) NOT NULL,
    LastName nvarchar(50) NOT NULL,
    Gender tinyint NOT NULL
);

CREATE TABLE CustomerAddress (
    Id int IDENTITY(1,1) PRIMARY KEY,
    CustomerId int NOT NULL,
    Name nvarchar(50) NOT NULL,
    Latitude decimal(9,6) NOT NULL,
    Longitude decimal(9,6) NOT NULL,
    City nvarchar(50) NOT NULL,
    Area nvarchar(50) NOT NULL,
    Street nvarchar(100) NOT NULL,
    BuildingNo nvarchar(10) NOT NULL,
    FloorNo nvarchar(10) NULL,
    DriverNote nvarchar(200) NULL
);

CREATE TABLE Store (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(100) NOT NULL,
    Kind tinyint NOT NULL,
    Latitude decimal(9,6) NOT NULL,
    Longitude decimal(9,6) NOT NULL,
    OpensAt time(0) NOT NULL,
    ClosesAt time(0) NOT NULL,
    IsAcceptingOrders bit NOT NULL,
    DeliveryFee decimal(18,3) NOT NULL
);

CREATE TABLE Product (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StoreId int NOT NULL,
    SectionName nvarchar(50) NOT NULL,
    Name nvarchar(100) NOT NULL,
    Price decimal(18,3) NOT NULL,
    IsSoldOut bit NOT NULL,
    IsActive bit NOT NULL
);

CREATE TABLE OptionGroup (
    Id int IDENTITY(1,1) PRIMARY KEY,
    StoreId int NOT NULL,
    Name nvarchar(50) NOT NULL,
    MinSelectCount tinyint NOT NULL,
    MaxSelectCount tinyint NOT NULL
);

CREATE TABLE ProductOptionGroup (
    Id int IDENTITY(1,1) PRIMARY KEY,
    ProductId int NOT NULL,
    OptionGroupId int NOT NULL
);

CREATE TABLE OptionItem (
    Id int IDENTITY(1,1) PRIMARY KEY,
    OptionGroupId int NOT NULL,
    Name nvarchar(50) NOT NULL,
    PriceDelta decimal(18,3) NOT NULL
);

CREATE TABLE Cart (
    Id int IDENTITY(1,1) PRIMARY KEY,
    CustomerId int NOT NULL,
    StoreId int NULL
);

CREATE TABLE CartLine (
    Id int IDENTITY(1,1) PRIMARY KEY,
    CartId int NOT NULL,
    ProductId int NOT NULL,
    Quantity int NOT NULL,
    Note nvarchar(200) NULL
);

CREATE TABLE CartLineOption (
    Id int IDENTITY(1,1) PRIMARY KEY,
    CartLineId int NOT NULL,
    OptionItemId int NOT NULL
);

CREATE TABLE Driver (
    Id int IDENTITY(1,1) PRIMARY KEY,
    FirstName nvarchar(50) NOT NULL,
    LastName nvarchar(50) NOT NULL,
    Phone varchar(15) NOT NULL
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

CREATE TABLE OrderLine (
    Id int IDENTITY(1,1) PRIMARY KEY,
    CustomerOrderId int NOT NULL,
    ProductName nvarchar(100) NOT NULL,
    UnitPrice decimal(18,3) NOT NULL,
    Quantity int NOT NULL,
    Note nvarchar(200) NULL
);

CREATE TABLE OrderLineOption (
    Id int IDENTITY(1,1) PRIMARY KEY,
    OrderLineId int NOT NULL,
    OptionName nvarchar(50) NOT NULL,
    PriceDelta decimal(18,3) NOT NULL
);

ALTER TABLE CustomerAddress ADD CONSTRAINT FK_CustomerAddress_Customer
    FOREIGN KEY (CustomerId) REFERENCES Customer(Id);

ALTER TABLE Product ADD CONSTRAINT FK_Product_Store
    FOREIGN KEY (StoreId) REFERENCES Store(Id);

ALTER TABLE OptionGroup ADD CONSTRAINT FK_OptionGroup_Store
    FOREIGN KEY (StoreId) REFERENCES Store(Id);

ALTER TABLE ProductOptionGroup ADD CONSTRAINT FK_ProductOptionGroup_Product
    FOREIGN KEY (ProductId) REFERENCES Product(Id);

ALTER TABLE ProductOptionGroup ADD CONSTRAINT FK_ProductOptionGroup_OptionGroup
    FOREIGN KEY (OptionGroupId) REFERENCES OptionGroup(Id);

ALTER TABLE OptionItem ADD CONSTRAINT FK_OptionItem_OptionGroup
    FOREIGN KEY (OptionGroupId) REFERENCES OptionGroup(Id);

ALTER TABLE Cart ADD CONSTRAINT FK_Cart_Customer
    FOREIGN KEY (CustomerId) REFERENCES Customer(Id);

ALTER TABLE Cart ADD CONSTRAINT FK_Cart_Store
    FOREIGN KEY (StoreId) REFERENCES Store(Id);

ALTER TABLE CartLine ADD CONSTRAINT FK_CartLine_Cart
    FOREIGN KEY (CartId) REFERENCES Cart(Id);

ALTER TABLE CartLine ADD CONSTRAINT FK_CartLine_Product
    FOREIGN KEY (ProductId) REFERENCES Product(Id);

ALTER TABLE CartLineOption ADD CONSTRAINT FK_CartLineOption_CartLine
    FOREIGN KEY (CartLineId) REFERENCES CartLine(Id);

ALTER TABLE CartLineOption ADD CONSTRAINT FK_CartLineOption_OptionItem
    FOREIGN KEY (OptionItemId) REFERENCES OptionItem(Id);

ALTER TABLE CustomerOrder ADD CONSTRAINT FK_CustomerOrder_Customer
    FOREIGN KEY (CustomerId) REFERENCES Customer(Id);

ALTER TABLE CustomerOrder ADD CONSTRAINT FK_CustomerOrder_Store
    FOREIGN KEY (StoreId) REFERENCES Store(Id);

ALTER TABLE CustomerOrder ADD CONSTRAINT FK_CustomerOrder_CustomerAddress
    FOREIGN KEY (DeliveryAddressId) REFERENCES CustomerAddress(Id);

ALTER TABLE CustomerOrder ADD CONSTRAINT FK_CustomerOrder_Driver
    FOREIGN KEY (DriverId) REFERENCES Driver(Id);

ALTER TABLE OrderLine ADD CONSTRAINT FK_OrderLine_CustomerOrder
    FOREIGN KEY (CustomerOrderId) REFERENCES CustomerOrder(Id);

ALTER TABLE OrderLineOption ADD CONSTRAINT FK_OrderLineOption_OrderLine
    FOREIGN KEY (OrderLineId) REFERENCES OrderLine(Id);

ALTER TABLE Customer ADD CONSTRAINT UQ_Customer_Phone UNIQUE (Phone);
ALTER TABLE Cart ADD CONSTRAINT UQ_Cart_Customer UNIQUE (CustomerId);
ALTER TABLE ProductOptionGroup ADD CONSTRAINT UQ_ProductOptionGroup_Product_OptionGroup UNIQUE (ProductId, OptionGroupId);
ALTER TABLE CartLineOption ADD CONSTRAINT UQ_CartLineOption_CartLine_OptionItem UNIQUE (CartLineId, OptionItemId);