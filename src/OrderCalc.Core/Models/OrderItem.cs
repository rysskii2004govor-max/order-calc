namespace OrderCalc.Core.Models;

/// <summary>Строка заказа: товар и количество.</summary>
public sealed class OrderItem
{
    public OrderItem(Product product, int quantity)
    {
        Product = product ?? throw new ArgumentNullException(nameof(product));
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Количество должно быть больше нуля.");
        Quantity = quantity;
    }

    public Product Product { get; }
    public int Quantity { get; private set; }
    public decimal Amount => Product.Price * Quantity;

    internal void Increase(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Количество должно быть больше нуля.");
        Quantity += quantity;
    }
}
