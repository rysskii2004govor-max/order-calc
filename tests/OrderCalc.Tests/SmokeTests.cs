using OrderCalc.Core.Currency;
using OrderCalc.Core.Models;
using OrderCalc.Core.Pricing;
using OrderCalc.Core.Services;
using OrderCalc.Core.Storage;
using Moq;
using OrderCalc.Core.Notifications;

namespace OrderCalc.Tests;

/// <summary>Первый (дымовой) тест: основной сценарий оформления заказа.</summary>
public class SmokeTests
{
    [Fact]
    public void PlaceOrder_RegularCustomerInRub_ReturnsSubtotal()
    {
        var service = new OrderService(new DiscountCalculator(),
            new FixedRateCurrencyConverter(new Dictionary<string, decimal>()),
            new InMemoryOrderRepository(), Mock.Of<INotificationSender>());
        var order = new Order();
        order.AddItem(new Product("Мышь", 1200m), 2);

        var receipt = service.PlaceOrder(order);

        Assert.Equal(2400m, receipt.Total);
        Assert.Equal(1, receipt.Id);
    }
}
