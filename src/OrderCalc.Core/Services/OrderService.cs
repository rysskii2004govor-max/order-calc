using OrderCalc.Core.Currency;
using OrderCalc.Core.Models;
using OrderCalc.Core.Notifications;
using OrderCalc.Core.Pricing;
using OrderCalc.Core.Storage;

namespace OrderCalc.Core.Services;

/// <summary>Оформление заказа: скидка → валюта → сохранение → уведомление.</summary>
public sealed class OrderService
{
    public const string ManagerAddress = "manager@shop.local";

    private readonly DiscountCalculator _discounts;
    private readonly ICurrencyConverter _converter;
    private readonly IOrderRepository _repository;
    private readonly INotificationSender _notifier;

    public OrderService(DiscountCalculator discounts, ICurrencyConverter converter,
                        IOrderRepository repository, INotificationSender notifier)
    {
        _discounts = discounts ?? throw new ArgumentNullException(nameof(discounts));
        _converter = converter ?? throw new ArgumentNullException(nameof(converter));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
    }

    public OrderReceipt PlaceOrder(Order order, string currency = "RUB", string? promoCode = null)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.IsEmpty)
            throw new InvalidOperationException("Нельзя оформить пустой заказ.");

        var subtotal = order.Subtotal();
        var rate = _discounts.GetDiscountRate(order.Level, subtotal, promoCode);
        var totalRub = subtotal * (1 - rate);
        var total = Math.Round(_converter.FromRub(totalRub, currency), 2, MidpointRounding.AwayFromZero);

        var receipt = new OrderReceipt(subtotal, rate, total, currency.ToUpperInvariant());
        receipt.Id = _repository.Save(receipt);

        try
        {
            _notifier.Send(ManagerAddress, receipt.ToString());
            receipt.NotificationSent = true;
        }
        catch (Exception)
        {
            // Заказ уже сохранён: сбой уведомления не должен отменять оформление.
            receipt.NotificationSent = false;
        }

        return receipt;
    }
}
