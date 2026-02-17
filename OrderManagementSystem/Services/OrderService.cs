using OrderManagementSystem.External;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repository;

namespace OrderManagementSystem.Services;

public class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IPaymentGateway _paymentGateway;
    private readonly IInventoryService _inventoryService;
    private readonly DiscountService _discountService;
    private readonly TaxService _taxService;

    public OrderService(
        IOrderRepository repository,
        IPaymentGateway paymentGateway,
        IInventoryService inventoryService,
        DiscountService discountService,
        TaxService taxService)
    {
        _repository = repository;
        _paymentGateway = paymentGateway;
        _inventoryService = inventoryService;
        _discountService = discountService;
        _taxService = taxService;
    }

    public bool Checkout(Order order)
    {
        if (!order.Items.Any())
            throw new InvalidOperationException("Orden vacía");

        var total = order.CalculateTotal();

        total = _discountService.ApplyDiscount(total);
        total = _taxService.ApplyTax(total);

        var paymentSuccess = _paymentGateway.ProcessPayment(total);

        if (!paymentSuccess)
            return false;

        foreach (var item in order.Items)
        {
            _inventoryService.UpdateStock(
                item.Product,
                item.Quantity);
        }

        order.MarkAsPaid();
        _repository.Save(order);

        return true;
    }
}