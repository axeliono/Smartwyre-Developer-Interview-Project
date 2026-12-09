using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;

public static class IncentiveCalculatorServiceCollectionExtensions
{
    //this is an option for scanning incentives. This, paired with the coverage tests make it possible to simply create a new class IIncentiveCalculator class to extend incentives
    public static IServiceCollection AddIncentiveCalculators(this IServiceCollection services)
    {
        var calculatorTypes = typeof(IIncentiveCalculator).Assembly.GetTypes()
            .Where(t => typeof(IIncentiveCalculator).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false });

        foreach (var type in calculatorTypes)
            services.AddSingleton(typeof(IIncentiveCalculator), type);

        return services;
    }
}