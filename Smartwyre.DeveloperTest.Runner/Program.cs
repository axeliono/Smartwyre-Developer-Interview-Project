using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;
using Smartwyre.DeveloperTest.Runner.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static async Task Main(string[] args)
    {
        // the same store instances are registered for DI and filled in by the prompts,
        // so RebateService looks up exactly what was entered
        var rebateStore = new PromptedRebateDataStore();
        var productStore = new PromptedProductDataStore();

        var services = new ServiceCollection();
        services.AddScoped<IRebateService, RebateService>();
        services.AddSingleton<IRebateDataStore>(rebateStore); // probably shouldn't have done singleton as a normal store or dbcontext would be scoped. This case is no issue because
        // it's not a real database
        services.AddSingleton<IProductDataStore>(productStore);
        //I decided to go with scanning over explict registration because the issues with explicit reg. seem to be to be less likely to be caught than issues with scanning.
        //scanning -> someone creates a new class that implements IIncentiveCalculators but for some reason doesn't use it, that's unlikely to be missed in review
        //explicit -> someone forgets to add the registration, which is one line to be missed in review compared to a whole new class
        services.AddIncentiveCalculators();

        using var provider = services.BuildServiceProvider();

        do
        {
            rebateStore.Rebate = PromptRebate();
            productStore.Product = PromptProduct();
            var volume = PromptDecimal("Volume: ");

            using var scope = provider.CreateScope();
            var rebateService = scope.ServiceProvider.GetRequiredService<IRebateService>();
            var request = new CalculateRebateRequest(rebateStore.Rebate.Identifier, productStore.Product.Identifier, volume);
            var result = await rebateService.CalculateAsync(request, CancellationToken.None);

            Console.WriteLine(result.IsSuccess
                ? $"Success. Rebate amount: {result.RebateAmount}"
                : $"Failed: {result.Error}");
            Console.WriteLine();
        }
        while (PromptYesNo("Calculate another? (y/n): "));
    }

    static Rebate PromptRebate()
    {
        var incentive = PromptEnum<IncentiveType>("Incentive type (FixedRateRebate, AmountPerUom, FixedCashAmount): ");
        var amount = PromptDecimal("Rebate amount: ");
        var percentage = PromptDecimal("Rebate percentage (e.g. 0.1 for 10%): ");

        return new Rebate(Guid.NewGuid().ToString(), incentive, amount, percentage);
    }

    static Product PromptProduct()
    {
        var price = PromptDecimal("Product price: ");
        var supported = PromptEnum<SupportedIncentiveType>("Supported incentives, comma-separated (FixedRateRebate, AmountPerUom, FixedCashAmount): ");

        return new Product(Guid.NewGuid().ToString(), price, "units", supported);
    }

    static decimal PromptDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (decimal.TryParse(Console.ReadLine(), out var value))
                return value;

            Console.WriteLine("Please enter a number.");
        }
    }

    static TEnum PromptEnum<TEnum>(string message) where TEnum : struct, Enum
    {
        while (true)
        {
            Console.Write(message);
            var input = Console.ReadLine();

            // rejects plain numbers like "7" so only named values are accepted
            if (!int.TryParse(input, out _) && Enum.TryParse<TEnum>(input, ignoreCase: true, out var value))
                return value;

            Console.WriteLine($"Please enter one of: {string.Join(", ", Enum.GetNames<TEnum>())}");
        }
    }

    static bool PromptYesNo(string message)
    {
        Console.Write(message);
        return Console.ReadLine()?.Trim().ToLowerInvariant() is "y" or "yes";
    }
}
