using OrderCalc.Core.Models;
using OrderCalc.Core.Pricing;

namespace OrderCalc.Tests;

/// <summary>
/// ДЕМОНСТРАЦИЯ: тест специально написан с ошибкой (не учтён предел скидки 15 %),
/// чтобы показать, что CI падает и GitHub блокирует слияние pull request.
/// Эту ветку сливать нельзя.
/// </summary>
public class DemoFailingTests
{
    [Fact]
    public void GoldWithSale10OnLargeOrder_Gets23Percent()
    {
        var rate = new DiscountCalculator().GetDiscountRate(CustomerLevel.Gold, 20_000m, "SALE10");

        // 10 % (Gold) + 10 % (SALE10) + 3 % (крупный заказ) = 23 % — но правило ограничивает скидку 15 %.
        Assert.Equal(0.23m, rate);
    }
}
