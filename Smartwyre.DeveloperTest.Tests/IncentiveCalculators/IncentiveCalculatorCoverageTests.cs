using System;
using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.IncentiveCalculators;
public class IncentiveCalculatorCoverageTests
{
    // Finds every concrete IIncentiveCalculator in the main assembly, so new calculators are picked up automatically
    private readonly IReadOnlyList<IIncentiveCalculator> _calculators = typeof(IIncentiveCalculator).Assembly.GetTypes()
        .Where(t => typeof(IIncentiveCalculator).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
        .Select(t => (IIncentiveCalculator)Activator.CreateInstance(t)!)
        .ToList();

    [Fact]
    public void IncentiveTypes_EveryTypeHasCalculator_NoMissingTypes()
    {
        var missing = Enum.GetValues<IncentiveType>()
            .Where(type => _calculators.All(c => c.Type != type));

        Assert.Empty(missing);
    }

    [Fact]
    public void IncentiveCalculators_EachTypeHandledOnce_NoDuplicateTypes()
    {
        // RebateService builds a dictionary keyed by Type, which throws on duplicates
        var duplicates = _calculators
            .GroupBy(c => c.Type)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key);

        Assert.Empty(duplicates);
    }
}