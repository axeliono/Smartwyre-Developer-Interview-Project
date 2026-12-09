using System;

namespace Smartwyre.DeveloperTest.Types;

public class Product
{
    public int Id { get; set; }
    public string Identifier { get; set; }
    public decimal Price { get; set; }
    public string Uom { get; set; }
    public SupportedIncentiveType SupportedIncentives { get; set; }

    public Product(string identifier, decimal price, string uom, SupportedIncentiveType supportedIncentives) //should be in primary constructor but this allows keeping default constructor in datastore classes
    {
        Id = Random.Shared.Next(1, 100); //represents autogeneration from database insertion
        Identifier = identifier;
        Price = price;
        Uom = uom;
        SupportedIncentives = supportedIncentives;
    }

    public Product() { } //purely to prevent the need to use parameterized constructor in datastore classes, would not normally use along with parameterized
}
