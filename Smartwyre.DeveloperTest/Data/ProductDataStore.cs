using Smartwyre.DeveloperTest.Types;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore: IProductDataStore
{
    public Task<Product?> GetProductAsync(Guid productIdentifier, CancellationToken cancellationToken)
    {
        // Access database to retrieve account, code removed for brevity 
        var product = new Product();
        return Task.FromResult<Product?>(product);
    }
}
