namespace OrderCalc.Core.Storage;

/// <summary>Хранилище оформленных заказов.</summary>
public interface IOrderRepository
{
    /// <summary>Сохраняет чек и возвращает номер заказа.</summary>
    int Save(OrderReceipt receipt);
}
