namespace OrderCalc.Core.Currency;

/// <summary>Перевод суммы из рублей в другую валюту.</summary>
public interface ICurrencyConverter
{
    decimal FromRub(decimal amountRub, string currency);
}
