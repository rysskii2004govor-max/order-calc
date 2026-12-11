namespace OrderCalc.Core.Models;

/// <summary>Уровень клиента в программе лояльности.</summary>
public enum CustomerLevel
{
    Regular,
    Silver,
    Gold
}

/// <summary>Заказ клиента.</summary>
public sealed class Order
{
    private readonly List<OrderItem> _items = new();

    public Order(CustomerLevel level = CustomerLevel.Regular)
    {
        Level = level;
    }

    public CustomerLevel Level { get; }
    public IReadOnlyList<OrderItem> Items => _items;
    public bool IsEmpty => _items.Count == 0;

    /// <summary>Добавляет товар; повторное добавление того же товара увеличивает количество.</summary>
    public void AddItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);

        var existing = _items.Find(i => i.Product.Name == product.Name && i.Product.Price == product.Price);
        if (existing is null)
            _items.Add(new OrderItem(product, quantity));
        else
            existing.Increase(quantity);
    }

    /// <summary>Сумма заказа без скидок.</summary>
    public decimal Subtotal()
    {
        decimal sum = 0;
        foreach (var item in _items)
            sum += item.Amount;
        return sum;
    }
}
