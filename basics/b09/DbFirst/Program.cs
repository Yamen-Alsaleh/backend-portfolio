using DbFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

string connectionString = configuration.GetConnectionString("MiniMyThings")
    ?? throw new InvalidOperationException("The connection string MiniMyThings is missing from appsettings.json.");
decimal cheapPriceLimit = configuration.GetValue<decimal>("Menu:CheapPriceLimit");

DbContextOptions<MiniMyThingsContext> options = new DbContextOptionsBuilder<MiniMyThingsContext>()
    .UseSqlServer(connectionString)
    .LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information)
    .Options;

using MiniMyThingsContext context = new MiniMyThingsContext(options);

int productCount = await context.Products.CountAsync();
Console.WriteLine($"Products: {productCount}");

int cheapCount = await context.Products.CountAsync(product => product.Price < cheapPriceLimit);
Console.WriteLine($"Products under {cheapPriceLimit}: {cheapCount}");


// Part 1

List<Product> cheapProducts = await context.Products
    .Where(product => product.Price < cheapPriceLimit)
    .OrderBy(product => product.Price)
    .ToListAsync();

foreach (Product cheapProduct in cheapProducts)
{
    Console.WriteLine($"{cheapProduct.Name}: {cheapProduct.Price}");
}

List<Product> productMenu = await context.Products
    .Where(p => p.IsActive)
    .OrderBy(p => p.Name)
    .ToListAsync();

Console.WriteLine(string.Join(", ", productMenu.Select(p => p.Name)));


int optionGroupsCount = await context.OptionGroups.CountAsync();
Console.WriteLine($"Option Groups: {optionGroupsCount}");

Console.WriteLine( await context.Products.AnyAsync(p => p.IsSoldOut));

Product mostExpensive = await context.Products.OrderByDescending(p => p.Price).FirstOrDefaultAsync();

Console.WriteLine(mostExpensive.Name);

Console.WriteLine(await context.CustomerOrders.SumAsync(o => o.DeliveryFee));

// Part 2

List<Product> products = await context.Products.ToListAsync();

List<Driver> drivers = await context.Drivers.ToListAsync();

Console.WriteLine($"Products: {products.Count}, drivers: {drivers.Count}");

// Part 3

IQueryable<Product> menuQuery = context.Products.Where(product => product.IsActive);
Console.WriteLine("The menu query is ready.");

List<Product> menu = await menuQuery.ToListAsync();
Console.WriteLine($"Products on the menu: {menu.Count}");

int menuCount = await menuQuery.CountAsync();
Console.WriteLine($"Products on the menu, counted by the database: {menuCount}");

List<Product> allProducts = await context.Products.ToListAsync();
List<Product> cheapAfterLoading = allProducts
    .Where(product => product.Price < cheapPriceLimit)
    .ToList();
Console.WriteLine($"Cheap products, filtered after loading: {cheapAfterLoading.Count}");


IQueryable<Product> soldOutQuery = context.Products.Where( p => p.IsSoldOut);
Console.WriteLine($"Sold out: {await soldOutQuery.AnyAsync()}, {await soldOutQuery.CountAsync()} products");

// Part 4

List<Product> cheapWithNumber = await context.Products
    .Where(product => product.Price < 2.000m)
    .ToListAsync();
Console.WriteLine($"Cheap products, with the number in the code: {cheapWithNumber.Count}");


string search = "x' OR 1 = 1 --";
List<Product> found = await context.Products
    .Where(product => product.Name == search)
    .ToListAsync();
Console.WriteLine($"Products named {search}: {found.Count}");


// part 5

CustomerOrder? firstOrder = await context.CustomerOrders
    .OrderBy(order => order.PlacedAtUtc)
    .FirstOrDefaultAsync();
if (firstOrder != null)
{
    Console.WriteLine($"First order: {firstOrder.OrderLines.Count} lines");
}


CustomerOrder? firstOrderWithLines = await context.CustomerOrders
    .Include(order => order.OrderLines)
    .OrderBy(order => order.PlacedAtUtc)
    .FirstOrDefaultAsync();
if (firstOrderWithLines != null)
{
    Console.WriteLine($"First order, with Include: {firstOrderWithLines.OrderLines.Count} lines");
}


List<string> orderTexts = await context.CustomerOrders
    .OrderBy(order => order.PlacedAtUtc)
    .Select(order => order.Customer.FirstName + " to " + order.DeliveryAddress.Name)
    .ToListAsync();
Console.WriteLine(string.Join(", ", orderTexts));

List<string> orderLines = firstOrderWithLines.OrderLines.OrderBy(line => line.Id).Select(line => $"{line.Quantity} x {line.ProductName}: {line.UnitPrice * line.Quantity}").ToList();
Console.WriteLine(string.Join(", ", orderLines));

List<string> oo = await context.OrderLines.Select(line => $"{line.ProductName} to {line.CustomerOrder.DeliveryAddress.Name}").ToListAsync();
Console.WriteLine(string.Join(", ", oo));
