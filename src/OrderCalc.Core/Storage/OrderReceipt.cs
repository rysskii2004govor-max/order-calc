namespace OrderCalc.Core.Storage;

/// <summary>Итог оформления заказа.</summary>
public sealed class OrderReceipt
{
    public OrderReceipt(decimal subtotalRub, decimal discountRate, decimal total, string currency)
    {
        SubtotalRub = subtotalRub;
        DiscountRate = discountRate;
        Total = total;
        Currency = currency;
    }

    public int Id { get; internal set; }
    public decimal SubtotalRub { get; }
    public decimal DiscountRate { get; }
    public decimal Total { get; }
    public string Currency { get; }
    public bool NotificationSent { get; internal set; }

    public override string ToString() => $"Заказ №{Id}: {Total:0.00} {Currency} (скидка {DiscountRate:P0})";
}
