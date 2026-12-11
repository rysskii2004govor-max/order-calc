using OrderCalc.Core.Models;
using OrderCalc.Core.Pricing;

namespace OrderCalc.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calc = new();

    [Theory]
    [InlineData(CustomerLevel.Regular, 0.00)]
    [InlineData(CustomerLevel.Silver, 0.05)]
    [InlineData(CustomerLevel.Gold, 0.10)]
    public void Level_GivesBaseDiscount(CustomerLevel level, decimal expected)
    {
        Assert.Equal(expected, _calc.GetDiscountRate(level, 1000m, null));
    }

    [Theory]
    [InlineData("SALE5", 0.05)]
    [InlineData(" sale10 ", 0.10)]
    [InlineData("", 0.00)]
    [InlineData("   ", 0.00)]
    public void PromoCode_AddsDiscount(string promo, decimal expected)
    {
        Assert.Equal(expected, _calc.GetDiscountRate(CustomerLevel.Regular, 1000m, promo));
    }

    [Fact]
    public void UnknownPromoCode_Throws()
    {
        var ex = Assert.Throws<ArgumentException>(
            () => _calc.GetDiscountRate(CustomerLevel.Regular, 1000m, "FREE100"));
        Assert.Equal("promoCode", ex.ParamName);
    }

    [Theory]
    [InlineData(10_000, 0.00)]   // граница: ровно порог — без надбавки
    [InlineData(10_000.01, 0.03)]
    public void LargeOrder_AddsThreePercent(decimal subtotal, decimal expected)
    {
        Assert.Equal(expected, _calc.GetDiscountRate(CustomerLevel.Regular, subtotal, null));
    }

    [Fact]
    public void Discount_IsCappedAtMaximum()
    {
        // 10% (Gold) + 10% (SALE10) + 3% (крупный заказ) = 23% → ограничено 15%
        Assert.Equal(DiscountCalculator.MaxDiscount,
            _calc.GetDiscountRate(CustomerLevel.Gold, 20_000m, "SALE10"));
    }

    [Fact]
    public void NegativeSubtotal_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calc.GetDiscountRate(CustomerLevel.Regular, -1m, null));
    }
}
