# Facts

## 1. I sign up
- Thing: Customer.
- Fact: a customer has a phone number. -> Customer.Phone
- Rule: one phone number can have only one account. -> Customer.Phone unique
- Fact: a customer has a first name. -> Customer.FirstName
- Fact: a customer has a last name. -> Customer.LastName
- Fact: a customer has a gender. -> Customer.Gender
- Code: gender (Male, Female).

## 2. I save my addresses
- Thing: Address.
- Fact: an address belongs to a customer. -> CustomerAddress.CustomerId
- Link: a customer can save many addresses, and each address belongs to one customer.
- Fact: an address has a name/label (for example "Home" or "Work"). -> CustomerAddress.Name
- Fact: an address has a latitude (map pin). -> CustomerAddress.Latitude
- Fact: an address has a longitude (map pin). -> CustomerAddress.Longitude
- Fact: an address has a city. -> CustomerAddress.City
- Fact: an address has an area. -> CustomerAddress.Area
- Fact: an address has a street. -> CustomerAddress.Street
- Fact: an address has a building number. -> CustomerAddress.BuildingNo
- Fact: an address has a floor. -> CustomerAddress.FloorNo
- Fact: an address has a note for the driver. -> CustomerAddress.DriverNote
- Rule: a customer can save as many addresses as they want.

## 3. I find a store
- Thing: Store.
- Fact: a store has a name. -> Store.Name
- Fact: a store has a kind (restaurant, grocery, cafe). -> Store.Kind
- Code: store kind (Restaurant, Grocery, Cafe).
- Fact: a store has a latitude (map spot). -> Store.Latitude
- Fact: a store has a longitude (map spot). -> Store.Longitude
- Fact: a store has an opening time. -> Store.OpensAt
- Fact: a store has a closing time. -> Store.ClosesAt
- Fact: a store can pause new orders (accepting orders or not). -> Store.IsAcceptingOrders
- Fact: a store has a delivery fee. -> Store.DeliveryFee
- Rule: a store is shown only when it is open now, not paused, and has at least one product the customer can buy.

## 4. I look at the menu
- Thing: Product (menu item).
- Fact: a product belongs to a store. -> Product.StoreId
- Link: a store has many products, and each product belongs to one store.
- Fact: a product has a section name (for example "Burgers"). -> Product.SectionName
- Fact: a product has a name. -> Product.Name
- Fact: a product has a price in dinars. -> Product.Price
- Fact: a product can be sold out. -> Product.IsSoldOut
- Fact: a product can be taken off the menu (no longer active). -> Product.IsActive
- Thing: OptionGroup.
- Fact: an option group belongs to a store. -> OptionGroup.StoreId
- Fact: an option group has a name (for example "Size"). -> OptionGroup.Name
- Fact: an option group has a minimum number of selections. -> OptionGroup.MinSelectCount
- Fact: an option group has a maximum number of selections. -> OptionGroup.MaxSelectCount
- Link: a product can have many option groups, and an option group can show on many products.
- Thing: ProductOptionGroup (junction).
- Fact: a product-option-group link points to a product. -> ProductOptionGroup.ProductId
- Fact: a product-option-group link points to an option group. -> ProductOptionGroup.OptionGroupId
- Rule: the same option group can be attached to the same product only once.
- Thing: OptionItem.
- Fact: an option item belongs to an option group. -> OptionItem.OptionGroupId
- Link: an option group has many option items, and each option item belongs to one option group.
- Fact: an option item has a name. -> OptionItem.Name
- Fact: an option item has a price delta (amount added to price). -> OptionItem.PriceDelta

## 5. I fill my cart
- Thing: Cart.
- Fact: a cart belongs to a customer. -> Cart.CustomerId
- Rule: a customer has one cart. -> Cart.CustomerId unique
- Fact: a cart is for one store at a time. -> Cart.StoreId
- Rule: a cart holds products from one store only.
- Thing: CartLine.
- Fact: a cart line belongs to a cart. -> CartLine.CartId
- Link: a cart has many lines, and each line belongs to one cart.
- Fact: a cart line points to a product. -> CartLine.ProductId
- Fact: a cart line has a quantity. -> CartLine.Quantity
- Fact: a cart line can have a note. -> CartLine.Note
- Thing: CartLineOption.
- Fact: a cart line option belongs to a cart line. -> CartLineOption.CartLineId
- Fact: a cart line option points to an option item. -> CartLineOption.OptionItemId
- Link: a cart line can have many selected options, and an option item can be selected in many cart lines.
- Rule: the same option item cannot be selected twice on the same cart line.
- Fact: the cart is saved in the database so it is still there later / on another phone. -> Cart, CartLine, CartLineOption rows persist

## 6. I place my order
- Thing: CustomerOrder.
- Fact: an order belongs to a customer. -> CustomerOrder.CustomerId
- Fact: an order is for one store. -> CustomerOrder.StoreId
- Fact: an order is delivered to one address. -> CustomerOrder.DeliveryAddressId
- Link: a customer places many orders; an order belongs to one customer.
- Link: a store receives many orders; an order belongs to one store.
- Link: an address can be used by many orders; an order uses one delivery address.
- Fact: an order has a note for the whole order. -> CustomerOrder.OrderNote
- Fact: an order has a payment method (cash or card). -> CustomerOrder.PaymentMethod
- Code: payment method (Cash, Card).
- Fact: an order has a delivery fee. -> CustomerOrder.DeliveryFee
- Fact: an order has a placed time (UTC). -> CustomerOrder.PlacedAtUtc
- Fact: an order has a status. -> CustomerOrder.Status
- Code: order status (Placed, Accepted, OnTheWay, Delivered, Declined, Cancelled).
- Rule: placing an order turns the cart into an order and empties the cart.

## 7. I follow my order
- Fact: an order has an accepted time. -> CustomerOrder.AcceptedAtUtc
- Fact: an order has a picked-up time. -> CustomerOrder.PickedUpAtUtc
- Fact: an order has a delivered time. -> CustomerOrder.DeliveredAtUtc
- Fact: an order can have a closed/cancelled/declined time. -> CustomerOrder.ClosedAtUtc
- Fact: an order can have a close reason (why declined/cancelled). -> CustomerOrder.CloseReason
- Rule: status moves through Placed -> Accepted -> OnTheWay -> Delivered, or ends as Declined/Cancelled.

## 8. The driver brings my food
- Thing: Driver.
- Fact: a driver has a first name. -> Driver.FirstName
- Fact: a driver has a last name. -> Driver.LastName
- Fact: a driver has a phone number. -> Driver.Phone
- Link: a driver can deliver many orders, and an order can have one driver (or none yet).
- Fact: an order may have an assigned driver. -> CustomerOrder.DriverId

## 9. A week later
- Fact: another order can be placed to a different saved address and with a different payment method. -> CustomerOrder.DeliveryAddressId, CustomerOrder.PaymentMethod

## 10. A month later
- Thing: OrderLine (order item snapshot).
- Fact: an order line belongs to an order. -> OrderLine.CustomerOrderId
- Link: an order has many order lines, and each line belongs to one order.
- Fact: an order line keeps the product name at order time. -> OrderLine.ProductName
- Fact: an order line keeps the unit price at order time. -> OrderLine.UnitPrice
- Fact: an order line keeps the quantity. -> OrderLine.Quantity
- Fact: an order line keeps the line note. -> OrderLine.Note
- Thing: OrderLineOption.
- Fact: an order line option belongs to an order line. -> OrderLineOption.OrderLineId
- Link: an order line can have many options, and each order line option belongs to one order line.
- Fact: an order line option keeps the option name at order time. -> OrderLineOption.OptionName
- Fact: an order line option keeps the option price delta at order time. -> OrderLineOption.PriceDelta
- Rule: order history must keep what was bought and what was paid even if product prices or menu change later.

## Things
- Customer
- CustomerAddress
- Store
- Product
- OptionGroup
- ProductOptionGroup
- OptionItem
- Cart
- CartLine
- CartLineOption
- Driver
- CustomerOrder
- OrderLine
- OrderLineOption

