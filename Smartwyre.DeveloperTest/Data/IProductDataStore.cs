using Smartwyre.DeveloperTest.Types;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Data;

public interface IProductDataStore
{
    Task<Product?> GetProductAsync(Guid productId, CancellationToken cancellationToken);
}