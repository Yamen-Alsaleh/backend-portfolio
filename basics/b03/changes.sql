Use PracticeDelivery;

Update [Order] set DriverId = 3 Where Id = 21;

Alter Table [Order] Add constraint FK_Order_Customer Foreign Key (CustomerId) References Customer(Id);
Alter Table [Order] Add Constraint FK_Order_Store foreign key (StoreId) references Store(Id);
Alter Table [Order] Add Constraint FK_Order_Driver foreign key (DriverId) references Driver(Id);
Alter Table [Order] Add Constraint FK_Order_Address foreign key (DeliveryAddressId) references Address(Id);
Alter Table Store Add Constraint FK_Store_Address foreign key (AddressId) references Address(Id);
Alter Table License Add Constraint FK_License_Driver foreign key (DriverId) references Driver(Id);
Alter Table Vehicle Add Constraint FK_Vehicle_Driver foreign key (DriverId) references Driver(Id);
