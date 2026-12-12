using ShoppingApp;
using Xunit;

namespace ShoppingApp.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    [Fact]
    public void Regular_customer_pays_full_price()
    {
        var total = _calculator.Apply(price: 500m, quantity: 2, isPremium: false);

        Assert.Equal(1000m, total);
    }

    [Fact]
    public void Premium_customer_gets_ten_percent_off()
    {
        var total = _calculator.Apply(price: 500m, quantity: 2, isPremium: true);

        Assert.Equal(900m, total);
    }

    [Theory]
    [InlineData(9, 4500)]    // 9 items: no bulk discount
    [InlineData(10, 4750)]   // 10 items: 5% off 5000
    [InlineData(20, 9500)]   // 20 items: 5% off 10000
    public void Bulk_discount_starts_at_ten_units(int quantity, decimal expected)
    {
        var total = _calculator.Apply(price: 500m, quantity: quantity, isPremium: false);

        Assert.Equal(expected, total);
    }

    [Fact]
    public void Premium_and_bulk_discounts_stack()
    {
        // 10 x 500 = 5000, minus 10% = 4500, minus 5% = 4275
        var total = _calculator.Apply(price: 500m, quantity: 10, isPremium: true);

        Assert.Equal(4275m, total);
    }

    [Fact]
    public void Rounding_is_applied_to_two_decimals()
    {
        // 3 x 99.99 = 299.97; minus 10% = 269.973
        var total = _calculator.Apply(price: 99.99m, quantity: 3, isPremium: true);

        Assert.Equal(269.97m, total);
    }

    [Fact]
    public void Zero_priced_item_costs_nothing()
    {
        var total = _calculator.Apply(price: 0m, quantity: 5, isPremium: true);

        Assert.Equal(0m, total);
    }

    [Fact]
    public void Large_premium_bulk_order_gets_both_discounts()
    {
        // 100 x 500 = 50000; -10% = 45000; -5% = 42750
        var total = _calculator.Apply(price: 500m, quantity: 100, isPremium: true);

        Assert.Equal(42750m, total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Zero_or_negative_quantity_throws(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _calculator.Apply(price: 100m, quantity: quantity, isPremium: false));
    }

    [Fact]
    public void Negative_price_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _calculator.Apply(price: -1m, quantity: 1, isPremium: false));
    }

    [Fact]
    public void Single_unit_never_gets_bulk_discount()
    {
        var total = _calculator.Apply(price: 500m, quantity: 1, isPremium: false);

        Assert.Equal(500m, total);
    }
}
