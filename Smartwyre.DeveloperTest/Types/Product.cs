using System;
using System.Collections.Generic;
using System.Linq;

namespace Smartwyre.DeveloperTest.Types;

public class Product(Guid identifier, decimal price, string uom)
{
    public long Id { get; set; }
    public Guid Identifier { get; set; } = identifier;
    public decimal Price { get; set; } = price;
    public string Uom { get; set; } = uom;
    public List<ProductIncentive> SupportedIncentives { get; set; } = [];

    public bool Supports(IncentiveType incentiveType)
    {
        return SupportedIncentives.Any(x => x.IncentiveType == incentiveType);
    }
}
