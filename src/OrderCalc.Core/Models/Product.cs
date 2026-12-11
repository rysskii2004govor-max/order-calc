namespace OrderCalc.Core.Models;

/// <summary>Товар каталога.</summary>
public sealed class Product
{
    public Product(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название товара не задано.", nameof(name));
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Цена должна быть больше нуля.");

        Name = name.Trim();
        Price = price;
    }

    public string Name { get; }
    public decimal Price { get; }
}
