using OrderCalc.Core.Models;

namespace OrderCalc.Core.Pricing;

/// <summary>Правила скидок: уровень клиента, промокод и крупный заказ.</summary>
public sealed class DiscountCalculator
{
    public static readonly decimal LargeOrderThreshold = 10_000m;
    public static readonly decimal MaxDiscount = 0.15m;

    /// <summary>Возвращает долю скидки (0.00 … 0.15).</summary>
    public decimal GetDiscountRate(CustomerLevel level, decimal subtotal, string? promoCode)
    {
        if (subtotal < 0)
            throw new ArgumentOutOfRangeException(nameof(subtotal), "Сумма не может быть отрицательной.");

        decimal rate = level switch
        {
            CustomerLevel.Gold => 0.10m,
            CustomerLevel.Silver => 0.05m,
            _ => 0m
        };

        rate += PromoRate(promoCode);

        if (subtotal > LargeOrderThreshold)
            rate += 0.03m;

        return Math.Min(rate, MaxDiscount);
    }

    private static decimal PromoRate(string? promoCode)
    {
        if (string.IsNullOrWhiteSpace(promoCode))
            return 0m;

        return promoCode.Trim().ToUpperInvariant() switch
        {
            "SALE5" => 0.05m,
            "SALE10" => 0.10m,
            _ => throw new ArgumentException($"Неизвестный промокод «{promoCode}».", nameof(promoCode))
        };
    }
}
