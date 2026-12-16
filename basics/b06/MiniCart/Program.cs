//Part 2
using MiniCart;

Store grillHouse = new Store("Grill House", 1.000m);

Product ClassicBurger = new Product(grillHouse, "Classic Burger", 4.500m);
Product ChickenSandwich = new Product(grillHouse, "Chicken Sandwich", 3.750m);
Product Fries = new Product(grillHouse, "Fries", 1.250m);
Product Cola = new Product(grillHouse, "Cola", 0.750m);

ProductOption Regular = new ProductOption("Regular", 0.000m);
ProductOption Large = new ProductOption("Large", 1.500m);
ProductOption Cheese = new ProductOption("Cheese", 0.500m);
ProductOption Pickles = new ProductOption("Pickles", 0.000m);
ProductOption Jalapenos = new ProductOption("Jalapenos", 0.350m);
ProductOption Garlic = new ProductOption("Garlic", 0.000m);
ProductOption Ketchup = new ProductOption("Ketchup", 0.000m);
ProductOption SpicyMayo = new ProductOption("Spicy mayo", 0.000m);

Console.WriteLine(ClassicBurger.Describe());
Console.WriteLine(ChickenSandwich.Describe());
Console.WriteLine(Fries.Describe());
Console.WriteLine(Cola.Describe());

//Part 3

//First Test
Product testFries = new Product(grillHouse, "Fries", 1.250m);
Product copy = testFries;
copy.Price = 2.000m;
Console.WriteLine($"testFries: {testFries.Price}, copy: {copy.Price}");

//Second Test
Product firstCola = new Product(grillHouse, "Cola", 0.750m);
Product secondCola = new Product(grillHouse, "Cola", 0.750m);
Product sameCola = firstCola;
Console.WriteLine(firstCola == secondCola);
Console.WriteLine(firstCola == sameCola);

//Third Test
int count = 3;
AddOne(count);
Console.WriteLine(count);

Product testBurger = new Product(grillHouse, "Classic Burger", 4.500m);
RaisePrice(testBurger);
Console.WriteLine(testBurger.Price);


void AddOne(int number)
{
    number = number + 1;
}

void RaisePrice(Product product)
{
    product.Price = product.Price + 0.500m;
}

//Fourth Test
string firstName = "Fries";
string secondName = firstName;
secondName = "Cola";
Console.WriteLine($"firstName: {firstName}, secondName: {secondName}");


// Part 4
Console.WriteLine("----------------------------------------------------------------------");
Console.WriteLine("Part 4");

List<Product> products = new List<Product>();
products.Add(ClassicBurger);
products.Add(ChickenSandwich);
products.Add(Fries);
products.Add(Cola);
Console.WriteLine(products.Count);

Dictionary<string, Product> menu = new Dictionary<string, Product>();
foreach(Product p in products)
{
    menu.Add(p.Name, p);
}
Product found = menu["Fries"];
Console.WriteLine(found.Describe());
if (menu.ContainsKey("Shawarma"))
{
    Console.WriteLine("Grill House has Shawarma.");
}
else
{
    Console.WriteLine("Grill House has no Shawarma.");
}

// Part 5
Console.WriteLine("----------------------------------------------------------------------");
Console.WriteLine("Part 5");

CustomerOrderStatus status = CustomerOrderStatus.Placed;
Console.WriteLine(status);
Console.WriteLine((int)status);

Console.WriteLine((CustomerOrderStatus)9);

CustomerOrderStatus notSet = default;
Console.WriteLine(notSet);

string? emptyNote = null;
Console.WriteLine(emptyNote ?? "0");

// Part 6
Console.WriteLine("----------------------------------------------------------------------");
Console.WriteLine("Part 6");

Cart JohnCart = new Cart(grillHouse);
CartLine Burger = new CartLine(ClassicBurger, 1, "MORE PICKLES");
Burger.Options.Add(Large);
Burger.Options.Add(Cheese);
Burger.Options.Add(Pickles);
Burger.Options.Add(Garlic);

CartLine regBurger = new CartLine(ClassicBurger, 1, null);
regBurger.Options.Add(Regular);

CartLine Friess = new CartLine(Fries, 2, null);

JohnCart.AddLine(Burger);
JohnCart.AddLine(regBurger);
JohnCart.AddLine(Friess);

Console.WriteLine($"{Burger.Describe()}: {Burger.Amount}");
Console.WriteLine($"{regBurger.Describe()}: {regBurger.Amount}");
Console.WriteLine($"{Friess.Describe()}: {Friess.Amount}");
Console.WriteLine($"Subtotal: {JohnCart.Subtotal}");
Console.WriteLine($"Delivery: {JohnCart.store.DeliveryFee}");
Console.WriteLine($"Total: {JohnCart.Total}");


// Part 7
Console.WriteLine("----------------------------------------------------------------------");
Console.WriteLine("Part 7");

List<IReceiptLine> receiptLines = new List<IReceiptLine>();
receiptLines.Add(Burger);
receiptLines.Add(regBurger);
receiptLines.Add(Friess);
receiptLines.Add(new DeliveryFeeLine(grillHouse));
Receipt.Print(receiptLines);