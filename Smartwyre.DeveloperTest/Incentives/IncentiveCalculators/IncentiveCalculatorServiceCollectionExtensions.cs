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
    /*
     * I used singleton on for service collection extension (for incentive calculator implementations) because all currenty have no dependencies and only take input and return output. 
     * If there are future implementations that depend on a datastore or any other DI service then that will need to be refactored to use ServiceProviderOptions or make them all scoped 
     * to prevent a captive dependency.
 - Cons - May miscommunicate that all have state when only some do 
     */
}