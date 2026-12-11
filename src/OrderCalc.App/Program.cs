using System.Diagnostics;
using OrderCalc.App;
using OrderCalc.Core.Currency;
using OrderCalc.Core.Models;
using OrderCalc.Core.Notifications;
using OrderCalc.Core.Pricing;
using OrderCalc.Core.Services;
using OrderCalc.Core.Storage;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var rates = new Dictionary<string, decimal> { ["USD"] = 90m, ["EUR"] = 100m };
var converter = new FixedRateCurrencyConverter(rates);

if (args.Length > 0 && args[0] == "--bench")
{
    // Простой замер производительности: N оформлений заказа без вывода в консоль.
    int n = args.Length > 1 ? int.Parse(args[1]) : 200_000;
    var service = new OrderService(new DiscountCalculator(), converter,
                                   new InMemoryOrderRepository(), new NullNotificationSender());
    var keyboard = new Product("Клавиатура", 3500m);
    var mouse = new Product("Мышь", 1200m);

    for (int i = 0; i < 1000; i++) PlaceOne(service, keyboard, mouse);   // прогрев JIT

    var before = GC.GetAllocatedBytesForCurrentThread();
    var sw = Stopwatch.StartNew();
    for (int i = 0; i < n; i++) PlaceOne(service, keyboard, mouse);
    sw.Stop();
    var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

    Console.WriteLine($"Заказов: {n:N0}");
    Console.WriteLine($"Время: {sw.Elapsed.TotalMilliseconds:N0} мс");
    Console.WriteLine($"Среднее на заказ: {sw.Elapsed.TotalMilliseconds * 1000 / n:N2} мкс");
    Console.WriteLine($"Память на заказ: {allocated / (double)n:N0} байт");
    return;
}

var app = new OrderService(new DiscountCalculator(), converter,
                           new InMemoryOrderRepository(), new ConsoleNotificationSender());

var order = new Order(CustomerLevel.Gold);
order.AddItem(new Product("Клавиатура", 3500m), 2);
order.AddItem(new Product("Мышь", 1200m), 1);

Console.WriteLine($"Сумма без скидки: {order.Subtotal():0.00} RUB");
Console.WriteLine(app.PlaceOrder(order, "RUB", "SALE5"));
Console.WriteLine(app.PlaceOrder(order, "USD"));

static void PlaceOne(OrderService service, Product a, Product b)
{
    var o = new Order(CustomerLevel.Silver);
    o.AddItem(a, 2);
    o.AddItem(b, 3);
    service.PlaceOrder(o, "EUR", "SALE5");
}

sealed class NullNotificationSender : INotificationSender
{
    public void Send(string recipient, string message) { }
}
