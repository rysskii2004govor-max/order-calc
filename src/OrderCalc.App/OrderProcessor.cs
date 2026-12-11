namespace OrderCalc.App;

// Исходная (монолитная) версия: расчёт, валюта, хранение и уведомления в одном классе.
public class OrderProcessor
{
    private readonly List<(string Name, decimal Price, int Qty)> _items = new();
    private readonly Dictionary<int, string> _db = new();

    public string CustomerType = "regular";

    public void Add(string name, decimal price, int qty)
    {
        if (qty <= 0) throw new ArgumentException("Количество должно быть больше нуля");
        _items.Add((name, price, qty));
    }

    public decimal Process(string currency, string promo)
    {
        if (_items.Count == 0) throw new InvalidOperationException("Пустой заказ");

        decimal sum = 0;
        foreach (var it in _items) sum += it.Price * it.Qty;

        decimal discount = 0;
        if (CustomerType == "gold") discount = 0.10m;
        else if (CustomerType == "silver") discount = 0.05m;
        if (promo == "SALE5") discount += 0.05m;
        if (sum > 10000) discount += 0.03m;
        sum = sum * (1 - discount);

        if (currency == "USD") sum = sum / 90m;
        else if (currency == "EUR") sum = sum / 100m;
        else if (currency != "RUB") throw new Exception("Неизвестная валюта");
        sum = Math.Round(sum, 2);

        var id = _db.Count + 1;
        _db[id] = $"{sum} {currency}";

        var mail = new SmtpMailer();          // жёсткая зависимость
        mail.Send("manager@shop.local", $"Заказ {id}: {sum} {currency}");
        Console.WriteLine($"Заказ {id} оформлен: {sum} {currency}");
        return sum;
    }
}

public class SmtpMailer
{
    public void Send(string to, string text) => Console.WriteLine($"[SMTP -> {to}] {text}");
}
