## Part 0

Subtotal from the cart: 13.500
Subtotal in one line: 13.500

decimal subtotal = 0;
foreach (CartLine line in Lines)
{
    subtotal += line.Amount;
}
return subtotal;
this loop will go over every lines amount and add it to the subtotal 

the linq line calls teh sum function and tells it to give us the sum of each line amount 

## Part 1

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

bool IsCheap(Product product)
{
    return product.Price < 2.000m;
}

## Part 2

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

CartLineEdit:
List<string> options = Options.Select(option => option.Name).ToList();
description += string.Join(", ", options);

## Part 3

int optionsWithExtraPrice = options.Count(option => option.ExtraPrice > 0.000m);
decimal sumOfExtraPrices = options.Sum(option => option.ExtraPrice);

Console.WriteLine(optionsWithExtraPrice);
Console.WriteLine(sumOfExtraPrices);

Console.WriteLine("-----");

Console.WriteLine(cart.HasSoldOutProduct);
fries.IsSoldOut = true;
Console.WriteLine(cart.HasSoldOutProduct);
fries.IsSoldOut = false;

Console.WriteLine("-----");

Product missingProduct = products.First(product => product.Name == "Shawarma"); ---> System.InvalidOperationException: 'Sequence contains no matching element'

Product notChecked = products.FirstOrDefault(product => product.Name == "Shawarma"); ---> warning CS8600: Converting null literal or possible null value to non-nullable type

## Part 4

List<IGrouping<string, CartLine>> productGroups = cart.Lines
    .GroupBy(line => line.product.Name)
    .ToList();

foreach (IGrouping<string, CartLine> productGroup in productGroups)
{
    Console.WriteLine($"{productGroup.Key}: {productGroup.Sum(line => line.Quantity)} for {productGroup.Sum(line => line.Amount)}");
}

List<IGrouping<char, CartLine>> menu = cart.Lines.OrderBy(line => line.product.Name)
    .GroupBy(line => line.product.Name[0])
    .ToList();

foreach (IGrouping<char, CartLine> linegroup in menu)
    Console.WriteLine($"{linegroup.Key}: {string.Join(", ", linegroup.Select(l => l.product.Name))}");

## Part 5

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

it stopped at the breakpoint 4 times cuz the other 2 stores didn't reach the third rule as they already defy a previous rule

## Part 6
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

the first test took 2 seconds while the second took 1 thats because in the first we called the first function and used await at the declaration so the second function didn't get to start until the first was finished but in the second test we called both so each one got executed seperately so we only waited 1 second 

Console.WriteLine($"Before .Result: thread {Environment.CurrentManagedThreadId}");
List<Product> blockedMenu = menuReader.ReadMenu(grillHouse).Result;
Console.WriteLine($"After .Result: thread {Environment.CurrentManagedThreadId}");

both printed the thread 11
because Result blocked the calling thread until the task is completed while await used in the dirst task suspended the method and released the thread to do other jobs and after the task is completed the method continues with another thread or maybe the same one 

## Part 7

This computer has 20 processors.
100 requests that block: 5.1 seconds
100 requests that await: 1.0 seconds

This computer has 20 processors.
200 requests that block: 10.1 seconds
200 requests that await: 1.0 seconds

warning CS4014: Because this call is not awaited, execution of the current method continues before the call is completed. Consider applying the 'await' operator to the result of the call.

This computer has 20 processors.
200 requests that block: 10.1 seconds
200 requests that await: 0.0 seconds

the blocked threads need to wait for the task to end to continue thats why it takes a lot of time and since there are 20 processors that means there is nearly 20 threads and 200 devided by 20 is 10 seconds for the total run  