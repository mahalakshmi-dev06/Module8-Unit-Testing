namespace ShoppingApp;

/// <summary>
/// The code under test: a shopping-cart discount calculator.
/// Premium customers get 10% off; orders of 10+ units get an extra 5%,
/// applied to the already-discounted amount.
/// </summary>
public class DiscountCalculator
{
    public const decimal PremiumDiscountRate = 0.10m;
    public const decimal BulkDiscountRate = 0.05m;
    public const int BulkQuantityThreshold = 10;

    public decimal Apply(decimal price, int quantity, bool isPremium)
    {
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least 1.");
        }

        var total = price * quantity;

        if (isPremium)
        {
            total -= total * PremiumDiscountRate;
        }

        if (quantity >= BulkQuantityThreshold)
        {
            total -= total * BulkDiscountRate;
        }

        return Math.Round(total, 2);
    }
}
