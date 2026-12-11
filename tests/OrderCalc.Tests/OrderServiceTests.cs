using System.Globalization;
using Moq;
using OrderCalc.Core.Currency;
using OrderCalc.Core.Models;
using OrderCalc.Core.Notifications;
using OrderCalc.Core.Pricing;
using OrderCalc.Core.Services;
using OrderCalc.Core.Storage;

namespace OrderCalc.Tests;

public class OrderServiceTests
{
    private readonly Mock<ICurrencyConverter> _converter = new(MockBehavior.Strict);
    private readonly Mock<IOrderRepository> _repository = new();
    private readonly Mock<INotificationSender> _notifier = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        // Конвертер-заглушка: возвращает сумму без изменений, кроме USD (курс 100).
        _converter.Setup(c => c.FromRub(It.IsAny<decimal>(), "RUB")).Returns((decimal a, string _) => a);
        _converter.Setup(c => c.FromRub(It.IsAny<decimal>(), "USD")).Returns((decimal a, string _) => a / 100m);
        _repository.Setup(r => r.Save(It.IsAny<OrderReceipt>())).Returns(7);
        _service = new OrderService(new DiscountCalculator(), _converter.Object, _repository.Object, _notifier.Object);
    }

    private static Order GoldOrder()
    {
        var order = new Order(CustomerLevel.Gold);
        order.AddItem(new Product("Клавиатура", 3500m), 2);
        order.AddItem(new Product("Мышь", 1200m), 1);
        return order;   // 8200 ₽
    }

    [Fact]
    public void PlaceOrder_AppliesDiscount_SavesAndNotifies()
    {
        var receipt = _service.PlaceOrder(GoldOrder(), "RUB", "SALE5");

        Assert.Equal(8200m, receipt.SubtotalRub);
        Assert.Equal(0.15m, receipt.DiscountRate);
        Assert.Equal(6970m, receipt.Total);            // 8200 × 0,85
        Assert.Equal("RUB", receipt.Currency);
        Assert.Equal(7, receipt.Id);
        Assert.True(receipt.NotificationSent);

        _repository.Verify(r => r.Save(receipt), Times.Once);
        _notifier.Verify(n => n.Send(OrderService.ManagerAddress,
            It.Is<string>(m => m.Contains("№7"))), Times.Once);
    }

    [Fact]
    public void PlaceOrder_ConvertsCurrency_AndRounds()
    {
        var order = new Order();
        order.AddItem(new Product("Кабель", 333.33m), 1);

        var receipt = _service.PlaceOrder(order, "USD");

        Assert.Equal(3.33m, receipt.Total);            // 333,33 / 100 = 3,3333 → 3,33
        Assert.Equal("USD", receipt.Currency);
        _converter.Verify(c => c.FromRub(333.33m, "USD"), Times.Once);
    }

    [Fact]
    public void PlaceOrder_NotifierFails_OrderStillSaved()
    {
        _notifier.Setup(n => n.Send(It.IsAny<string>(), It.IsAny<string>()))
                 .Throws(new InvalidOperationException("SMTP недоступен"));

        var receipt = _service.PlaceOrder(GoldOrder());

        Assert.False(receipt.NotificationSent);
        _repository.Verify(r => r.Save(It.IsAny<OrderReceipt>()), Times.Once);
    }

    [Fact]
    public void PlaceOrder_EmptyOrder_Throws_AndNothingSaved()
    {
        Assert.Throws<InvalidOperationException>(() => _service.PlaceOrder(new Order()));
        _repository.Verify(r => r.Save(It.IsAny<OrderReceipt>()), Times.Never);
        _notifier.VerifyNoOtherCalls();
    }

    [Fact]
    public void PlaceOrder_NullOrder_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _service.PlaceOrder(null!));
    }

    [Fact]
    public void PlaceOrder_UnsupportedCurrency_PropagatesError_AndNothingSaved()
    {
        _converter.Setup(c => c.FromRub(It.IsAny<decimal>(), "JPY")).Throws<NotSupportedException>();

        Assert.Throws<NotSupportedException>(() => _service.PlaceOrder(GoldOrder(), "JPY"));
        _repository.Verify(r => r.Save(It.IsAny<OrderReceipt>()), Times.Never);
    }

    [Fact]
    public void Receipt_ToString_ContainsIdTotalAndCurrency()
    {
        var prev = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
        try
        {
            var text = _service.PlaceOrder(GoldOrder()).ToString();
            Assert.StartsWith("Заказ №7: 7380,00 RUB", text);   // Gold 10 %
        }
        finally
        {
            CultureInfo.CurrentCulture = prev;
        }
    }

    public static IEnumerable<object?[]> NullDependencies()
    {
        var calc = new DiscountCalculator();
        var conv = Mock.Of<ICurrencyConverter>();
        var repo = Mock.Of<IOrderRepository>();
        var note = Mock.Of<INotificationSender>();
        yield return new object?[] { null, conv, repo, note, "discounts" };
        yield return new object?[] { calc, null, repo, note, "converter" };
        yield return new object?[] { calc, conv, null, note, "repository" };
        yield return new object?[] { calc, conv, repo, null, "notifier" };
    }

    [Theory]
    [MemberData(nameof(NullDependencies))]
    public void Ctor_NullDependency_Throws(DiscountCalculator? d, ICurrencyConverter? c,
                                           IOrderRepository? r, INotificationSender? n, string param)
    {
        var ex = Assert.Throws<ArgumentNullException>(() => new OrderService(d!, c!, r!, n!));
        Assert.Equal(param, ex.ParamName);
    }
}
