using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner.Data;

// Runner-only store: holds the product entered at the prompts and returns it for any identifier
public class PromptedProductDataStore : IProductDataStore
{
    public Product Product { get; set; }

    public Product GetProduct(string productId) => Product;
}
