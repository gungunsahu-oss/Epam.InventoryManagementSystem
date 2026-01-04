using Inventory.Application.Interfaces;
using Inventory.Application.Services;
using Inventory.ConsoleUI.Controller;
using Inventory.Domain.Interfaces;
using Inventory.Domain.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        IConfiguration config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        Log.Logger = new LoggerConfiguration()
            .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        var services = new ServiceCollection();
        services.AddSingleton<IProductRepository>(
            new ProductRepository(config.GetConnectionString("DefaultConnection")));
        services.AddSingleton<IProductService, ProductService>();
        services.AddSingleton<ProductController>();

        var provider = services.BuildServiceProvider();
        var controller = provider.GetRequiredService<ProductController>();

        while (true)
        {
            Console.WriteLine("1 Add  2 View  3 Exit");
            var ch = Console.ReadLine();
            if (ch == "1") await controller.Add();
            else if (ch == "2") await controller.ViewAll();
            else break;
        }
    }
}
