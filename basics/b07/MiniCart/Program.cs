using System.Diagnostics;
using MiniCart;

Store grillHouse = new Store("Grill House", StoreType.Restaurant, 1.000m, new TimeOnly(10, 0), new TimeOnly(23, 0));

Product classicBurger = new Product(grillHouse, "Classic Burger", 4.500m);
Product chickenSandwich = new Product(grillHouse, "Chicken Sandwich", 3.750m);
Product fries = new Product(grillHouse, "Fries", 1.250m);
Product cola = new Product(grillHouse, "Cola", 0.750m);
List<Product> products = new List<Product> { classicBurger, chickenSandwich, fries, cola };

ProductOption regular = new ProductOption("Regular", 0.000m);
ProductOption large = new ProductOption("Large", 1.500m);
ProductOption cheese = new ProductOption("Cheese", 0.500m);
ProductOption pickles = new ProductOption("Pickles", 0.000m);
ProductOption jalapenos = new ProductOption("Jalapeños", 0.350m);
ProductOption garlic = new ProductOption("Garlic", 0.000m);
ProductOption ketchup = new ProductOption("Ketchup", 0.000m);
ProductOption spicyMayo = new ProductOption("Spicy mayo", 0.000m);
List<ProductOption> options = new List<ProductOption> { regular, large, cheese, pickles, jalapenos, garlic, ketchup, spicyMayo };

Cart cart = new Cart(grillHouse);

CartLine firstBurger = new CartLine(classicBurger, 1, "MORE PICKLES");
firstBurger.Options.Add(large);
firstBurger.Options.Add(cheese);
firstBurger.Options.Add(pickles);
firstBurger.Options.Add(garlic);
cart.AddLine(firstBurger);

CartLine secondBurger = new CartLine(classicBurger, 1, null);
secondBurger.Options.Add(regular);
cart.AddLine(secondBurger);

cart.AddLine(new CartLine(fries, 2, null));

List<IReceiptLine> receiptLines = new List<IReceiptLine>();
foreach (CartLine cartLine in cart.Lines)
{
    receiptLines.Add(cartLine);
}
receiptLines.Add(new DeliveryFeeLine(grillHouse));
Receipt.Print(receiptLines);


Console.WriteLine($"Subtotal from the cart: {cart.Subtotal}");

decimal subtotalInOneLine = cart.Lines.Sum(line => line.Amount);
Console.WriteLine($"Subtotal in one line: {subtotalInOneLine}");


Func<Product, bool> isCheap = product => product.Price < 2.000m;
Console.WriteLine(isCheap(fries));
Console.WriteLine(isCheap(classicBurger));


//Part 1
foreach (Product p in products) Console.WriteLine($"{p.Name}: {isCheap(p)}");

Func<Product, string> label = product => $"{product.Name} costs {product.Price}";
Console.WriteLine(label(cola));

Func<CartLine, bool> hasOptions = cartline => cartline.Options.Count > 0;
foreach (CartLine line in cart.Lines) Console.WriteLine(hasOptions(line));

Func<Product, bool> isCheapWithBlock = product =>
{
    return product.Price < 2.000m;
};
Console.WriteLine(isCheapWithBlock(cola));
Console.WriteLine(isCheapWithBlock(classicBurger));

Console.WriteLine(products.Count(IsCheap));
Console.WriteLine(products.Count(isCheap));
Console.WriteLine(products.Count(product => product.Price < 2.000m));

int itemCount = cart.Lines.Sum(line => line.Quantity);
Console.WriteLine($"Items in the cart: {itemCount}");

int linesWithOptions = cart.Lines.Count(line => line.Options.Count > 0);
Console.WriteLine($"Lines with options: {linesWithOptions}");

bool IsCheap(Product product)
{
    return product.Price < 2.000m;
}

// Part 2
List<string> cheapestFirst = products.OrderBy(product => product.Price).Select(product => product.Describe()).ToList();
foreach (string d in cheapestFirst) Console.WriteLine(d);

Console.WriteLine("-----");

List<string> expinsiveFirst = products.OrderByDescending(product => product.Price).Select(product => product.Describe()).ToList();
foreach (string d in expinsiveFirst) Console.WriteLine(d);

Console.WriteLine("-----");

List<string> alpha = products.Where(product => product.Price >= 1.000m).OrderBy(product => product.Name).Select(product => product.Name).ToList();
foreach (string d in alpha) Console.WriteLine(d);

Console.WriteLine("-----");

List<string> freeOptions = options.Where(option => option.ExtraPrice == 0.000m).OrderBy(option => option.Name).Select(option => option.Name).ToList();
foreach (string d in freeOptions) Console.WriteLine(d);

// Part 3
int optionsWithExtraPrice = options.Count(option => option.ExtraPrice > 0.000m);
decimal sumOfExtraPrices = options.Sum(option => option.ExtraPrice);

Console.WriteLine(optionsWithExtraPrice);
Console.WriteLine(sumOfExtraPrices);

Console.WriteLine("-----");

Console.WriteLine(cart.HasSoldOutProduct);
fries.IsSoldOut = true;
Console.WriteLine(cart.HasSoldOutProduct);
fries.IsSoldOut = false;

// Part 4

List<IGrouping<string, CartLine>> productGroups = cart.Lines
    .GroupBy(line => line.product.Name)
    .ToList();

foreach (IGrouping<string, CartLine> productGroup in productGroups)
{
    Console.WriteLine($"{productGroup.Key}: {productGroup.Sum(line => line.Quantity)} for {productGroup.Sum(line => line.Amount)}");
}

List<IGrouping<char, Product>> menu = products.OrderBy(product => product.Name)
    .GroupBy(product => product.Name[0])
    .ToList();

foreach (IGrouping<char, Product> linegroup in menu)
    Console.WriteLine($"{linegroup.Key}: {string.Join(", ", linegroup.Select(l => l.Name))}");

// Part 5

Store pizzaHub = new Store("Pizza Hub", StoreType.Restaurant, 1.500m, new TimeOnly(11, 0), new TimeOnly(23, 30));
Store morningCup = new Store("Morning Cup", StoreType.Cafe, 0.750m, new TimeOnly(7, 0), new TimeOnly(15, 0));
Store sweetCorner = new Store("Sweet Corner", StoreType.Cafe, 1.000m, new TimeOnly(9, 0), new TimeOnly(22, 0));
Store dailyMarket = new Store("Daily Market", StoreType.Grocery, 1.000m, new TimeOnly(8, 0), new TimeOnly(22, 0));
Store falafelStop = new Store("Falafel Stop", StoreType.Restaurant, 0.500m, new TimeOnly(9, 0), new TimeOnly(23, 0));
dailyMarket.IsPaused = true;

List<Store> stores = new List<Store> { grillHouse, pizzaHub, morningCup, sweetCorner, dailyMarket, falafelStop };

Product falafelSandwich = new Product(falafelStop, "Falafel Sandwich", 0.750m);
falafelSandwich.IsSoldOut = true;

List<Product> allProducts = new List<Product>
{
    classicBurger,
    chickenSandwich,
    fries,
    cola,
    new Product(pizzaHub, "Margherita", 6.000m),
    new Product(pizzaHub, "Garlic Bread", 2.000m),
    new Product(morningCup, "Latte", 2.250m),
    new Product(sweetCorner, "Cheesecake", 2.750m),
    new Product(dailyMarket, "Milk", 1.100m),
    falafelSandwich
};

Dictionary<string, int> metersFromHome = new Dictionary<string, int>();
metersFromHome.Add("Grill House", 508);
metersFromHome.Add("Pizza Hub", 2400);
metersFromHome.Add("Morning Cup", 300);
metersFromHome.Add("Sweet Corner", 1750);
metersFromHome.Add("Daily Market", 1200);
metersFromHome.Add("Falafel Stop", 850);

List<Store> StoresToShow(TimeOnly time) => stores.OrderBy(store => metersFromHome[store.Name]).Where(store => store.IsOpen(time))
    .Where(store => !store.IsPaused).Where(store =>
    { 
        return allProducts.Any(product => product.Store == store && !product.IsSoldOut); 
    }).ToList();

TimeOnly orderTime = new TimeOnly(19, 30);

foreach (Store shownStore in StoresToShow(orderTime))
{
    Console.WriteLine($"{shownStore.Name}: {metersFromHome[shownStore.Name]} m");
}

Console.WriteLine("-----");

Console.WriteLine($"08:30: {string.Join(", ", StoresToShow(new TimeOnly(8, 30)).Select(store => store.Name))}");
Console.WriteLine($"22:30: {string.Join(", ", StoresToShow(new TimeOnly(22, 30)).Select(store => store.Name))}");
Console.WriteLine($"19:30: {string.Join(", ", StoresToShow(new TimeOnly(19, 30)).Where(store => store.Type == StoreType.Cafe).Select(store => store.Name))}");

List<IGrouping<StoreType, Store>> storesByType = stores.GroupBy(store => store.Type).ToList();
foreach (IGrouping<StoreType, Store> type in storesByType)
    Console.WriteLine($"{type.Key}: {string.Join(", ", type.Select(s => s.Name))}");

// Part 6

MenuReader menuReader = new MenuReader(allProducts);

Console.WriteLine($"Before the await: thread {Environment.CurrentManagedThreadId}");
List<Product> grillHouseMenu = await menuReader.ReadMenu(grillHouse);
Console.WriteLine($"After the await: thread {Environment.CurrentManagedThreadId}");
Console.WriteLine($"Grill House has {grillHouseMenu.Count} products.");

Task<List<Product>> pizzaHubTask = menuReader.ReadMenu(pizzaHub);
Console.WriteLine("The menu of Pizza Hub is on its way.");
List<Product> pizzaHubMenu = await pizzaHubTask;
Console.WriteLine($"Pizza Hub has {pizzaHubMenu.Count} products.");


try
{
    List<Product> dailyMarketMenu = await menuReader.ReadMenu(dailyMarket);
    Console.WriteLine($"Daily Market has {dailyMarketMenu.Count} products.");
}
catch (InvalidOperationException exception)
{
    Console.WriteLine($"Refused: {exception.Message}");
}

Stopwatch watch = Stopwatch.StartNew();
List<Product> firstMenu = await menuReader.ReadMenu(grillHouse);
List<Product> secondMenu = await menuReader.ReadMenu(sweetCorner);
Console.WriteLine($"One after the other: {watch.Elapsed.TotalSeconds:0.0} seconds, {firstMenu.Count + secondMenu.Count} products");

watch.Restart();
Task<List<Product>> grillHouseTask = menuReader.ReadMenu(grillHouse);
Task<List<Product>> sweetCornerTask = menuReader.ReadMenu(sweetCorner);
firstMenu = await grillHouseTask;
secondMenu = await sweetCornerTask;
Console.WriteLine($"Both at once: {watch.Elapsed.TotalSeconds:0.0} seconds, {firstMenu.Count + secondMenu.Count} products");

Console.WriteLine($"Before .Result: thread {Environment.CurrentManagedThreadId}");
List<Product> blockedMenu = menuReader.ReadMenu(grillHouse).Result;
Console.WriteLine($"After .Result: thread {Environment.CurrentManagedThreadId}");

// Part 7
