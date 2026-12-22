using Smartwyre.DeveloperTest.Types;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Data;

public interface IProductDataStore
{
    Task<Product?> GetProductAsync(string productId, CancellationToken cancellationToken);
}