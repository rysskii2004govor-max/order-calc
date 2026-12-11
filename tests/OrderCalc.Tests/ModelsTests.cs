using OrderCalc.Core.Models;

namespace OrderCalc.Tests;

public class ProductTests
{
    [Fact]
    public void Ctor_ValidArgs_TrimsName()
    {
        var p = new Product("  Мышь ", 1200m);
        Assert.Equal("Мышь", p.Name);
        Assert.Equal(1200m, p.Price);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Ctor_EmptyName_Throws(string? name)
    {
        var ex = Assert.Throws<ArgumentException>(() => new Product(name!, 10m));
        Assert.Equal("name", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Ctor_NonPositivePrice_Throws(decimal price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Product("Мышь", price));
    }
}

public class OrderItemTests
{
    private static readonly Product Mouse = new("Мышь", 1200m);

    [Fact]
    public void Amount_IsPriceTimesQuantity()
    {
        Assert.Equal(3600m, new OrderItem(Mouse, 3).Amount);
    }

    [Fact]
    public void Ctor_NullProduct_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new OrderItem(null!, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Ctor_NonPositiveQuantity_Throws(int qty)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrderItem(Mouse, qty));
    }
}

public class OrderTests
{
    private static readonly Product Mouse = new("Мышь", 1200m);
    private static readonly Product Keyboard = new("Клавиатура", 3500m);

    [Fact]
    public void NewOrder_IsEmpty_WithRegularLevel()
    {
        var order = new Order();
        Assert.True(order.IsEmpty);
        Assert.Equal(CustomerLevel.Regular, order.Level);
        Assert.Equal(0m, order.Subtotal());
    }

    [Fact]
    public void AddItem_DifferentProducts_AddsLines()
    {
        var order = new Order(CustomerLevel.Gold);
        order.AddItem(Mouse, 1);
        order.AddItem(Keyboard, 2);

        Assert.False(order.IsEmpty);
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(8200m, order.Subtotal());
    }

    [Fact]
    public void AddItem_SameProduct_IncreasesQuantity()
    {
        var order = new Order();
        order.AddItem(Mouse, 1);
        order.AddItem(new Product("Мышь", 1200m), 2);

        var line = Assert.Single(order.Items);
        Assert.Equal(3, line.Quantity);
    }

    [Fact]
    public void AddItem_SameNameDifferentPrice_AddsSeparateLine()
    {
        var order = new Order();
        order.AddItem(Mouse, 1);
        order.AddItem(new Product("Мышь", 999m), 1);

        Assert.Equal(2, order.Items.Count);
    }

    [Fact]
    public void AddItem_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new Order().AddItem(null!, 1));
    }

    [Fact]
    public void AddItem_ExistingProductWithZeroQuantity_Throws()
    {
        var order = new Order();
        order.AddItem(Mouse, 1);
        Assert.Throws<ArgumentOutOfRangeException>(() => order.AddItem(Mouse, 0));
        Assert.Equal(1, order.Items[0].Quantity);
    }
}
