namespace OrderManagementSystem.Services;

public class TaxService
{
    public decimal ApplyTax(decimal amount)
        => amount * 1.16m;
}