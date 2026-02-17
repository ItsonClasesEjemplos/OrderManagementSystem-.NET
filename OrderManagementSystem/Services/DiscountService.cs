namespace OrderManagementSystem.Services;

public class DiscountService
{
    public decimal ApplyDiscount(decimal total)
    {
        if (total > 10000)
            return total * 0.85m;

        if (total > 5000)
            return total * 0.90m;

        return total;
    }
}