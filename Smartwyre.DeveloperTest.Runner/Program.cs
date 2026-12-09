using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using System;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();
        services.AddScoped<IRebateService, RebateService>();
        services.AddScoped<IRebateDataStore, RebateDataStore>();
        services.AddScoped<IProductDataStore, ProductDataStore>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var rebateService = scope.ServiceProvider.GetService<IRebateService>();
    }
}
