namespace OrderCalc.Core.Currency;

/// <summary>Конвертер с фиксированными курсами (рублей за единицу валюты).</summary>
public sealed class FixedRateCurrencyConverter : ICurrencyConverter
{
    private readonly Dictionary<string, decimal> _rates;

    public FixedRateCurrencyConverter(IDictionary<string, decimal> rates)
    {
        ArgumentNullException.ThrowIfNull(rates);
        _rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var (code, rate) in rates)
        {
            if (rate <= 0)
                throw new ArgumentOutOfRangeException(nameof(rates), $"Курс {code} должен быть больше нуля.");
            _rates[code] = rate;
        }
    }

    public decimal FromRub(decimal amountRub, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Валюта не задана.", nameof(currency));

        if (currency.Equals("RUB", StringComparison.OrdinalIgnoreCase))
            return amountRub;

        if (!_rates.TryGetValue(currency, out var rate))
            throw new NotSupportedException($"Валюта {currency} не поддерживается.");

        return amountRub / rate;
    }
}
