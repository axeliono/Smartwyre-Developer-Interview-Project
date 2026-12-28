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
    }
}
