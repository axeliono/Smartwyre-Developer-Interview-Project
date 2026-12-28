using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Runner.Data;

// Runner-only store: holds the product entered at the prompts and returns it for any identifier
public class PromptedProductDataStore : IProductDataStore
{
    public Product Product { get; set; }

    public Task<Product> GetProductAsync(Guid productId, CancellationToken cancellationToken) => Task.FromResult(Product);
}
