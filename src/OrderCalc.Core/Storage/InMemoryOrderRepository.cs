namespace OrderCalc.Core.Storage;

/// <summary>Хранение заказов в памяти (для демонстрации и тестов).</summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<int, OrderReceipt> _orders = new();

    public int Count => _orders.Count;

    public int Save(OrderReceipt receipt)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        var id = _orders.Count + 1;
        _orders[id] = receipt;
        return id;
    }

    public OrderReceipt? Find(int id) => _orders.TryGetValue(id, out var r) ? r : null;
}
