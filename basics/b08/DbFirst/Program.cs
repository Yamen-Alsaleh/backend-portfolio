using DbFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

string connectionString = configuration.GetConnectionString("MiniMyThings")
    ?? throw new InvalidOperationException("The connection string MiniMyThings is missing from appsettings.json.");
decimal cheapPriceLimit = configuration.GetValue<decimal>("Menu:CheapPriceLimit");


DbContextOptions<MiniMyThingsContext> options = new DbContextOptionsBuilder<MiniMyThingsContext>()
    .UseSqlServer(connectionString)
    .Options;

using MiniMyThingsContext context = new MiniMyThingsContext(options);

int productCount = await context.Products.CountAsync();
Console.WriteLine($"Products: {productCount}");

int cheapCount = await context.Products.CountAsync(product => product.Price < cheapPriceLimit);
Console.WriteLine($"Products under {cheapPriceLimit}: {cheapCount}");

List<Product> productsByName = await context.Products
    .OrderBy(product => product.Name)
    .ToListAsync();
foreach (Product productByName in productsByName)
{
    Console.WriteLine($"{productByName.Name} is cheap: {productByName.IsCheap}");
}
