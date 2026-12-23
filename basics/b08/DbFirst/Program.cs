using DbFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

string connectionString = configuration.GetConnectionString("MiniMyThings")
    ?? throw new InvalidOperationException("The connection string MiniMyThings is missing from appsettings.json.");

DbContextOptions<MiniMyThingsContext> options = new DbContextOptionsBuilder<MiniMyThingsContext>()
    .UseSqlServer(connectionString)
    .Options;

using MiniMyThingsContext context = new MiniMyThingsContext(options);

int productCount = await context.Products.CountAsync();
Console.WriteLine($"Products: {productCount}");
