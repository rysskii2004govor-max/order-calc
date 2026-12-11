using OrderCalc.Core.Currency;
using OrderCalc.Core.Storage;

namespace OrderCalc.Tests;

public class FixedRateCurrencyConverterTests
{
    private readonly FixedRateCurrencyConverter _conv =
        new(new Dictionary<string, decimal> { ["USD"] = 90m, ["EUR"] = 100m });

    [Theory]
    [InlineData("RUB", 900, 900)]
    [InlineData("rub", 900, 900)]
    [InlineData("USD", 900, 10)]
    [InlineData("eur", 900, 9)]
    public void FromRub_KnownCurrency_Converts(string currency, decimal rub, decimal expected)
    {
        Assert.Equal(expected, _conv.FromRub(rub, currency));
    }

    [Fact]
    public void FromRub_UnknownCurrency_ThrowsNotSupported()
    {
        Assert.Throws<NotSupportedException>(() => _conv.FromRub(100m, "JPY"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void FromRub_EmptyCurrency_Throws(string? currency)
    {
        Assert.Throws<ArgumentException>(() => _conv.FromRub(100m, currency!));
    }

    [Fact]
    public void Ctor_NullRates_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new FixedRateCurrencyConverter(null!));
    }

    [Fact]
    public void Ctor_NonPositiveRate_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new FixedRateCurrencyConverter(new Dictionary<string, decimal> { ["USD"] = 0m }));
    }
}

public class InMemoryOrderRepositoryTests
{
    [Fact]
    public void Save_AssignsSequentialIds_AndFindReturnsReceipt()
    {
        var repo = new InMemoryOrderRepository();
        var first = new OrderReceipt(100m, 0m, 100m, "RUB");
        var second = new OrderReceipt(200m, 0m, 200m, "RUB");

        Assert.Equal(1, repo.Save(first));
        Assert.Equal(2, repo.Save(second));
        Assert.Equal(2, repo.Count);
        Assert.Same(second, repo.Find(2));
    }

    [Fact]
    public void Find_MissingId_ReturnsNull()
    {
        Assert.Null(new InMemoryOrderRepository().Find(42));
    }

    [Fact]
    public void Save_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new InMemoryOrderRepository().Save(null!));
    }
}
