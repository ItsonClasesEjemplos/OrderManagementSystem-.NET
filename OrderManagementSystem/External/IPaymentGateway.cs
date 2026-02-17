namespace OrderManagementSystem.External;

public interface IPaymentGateway
{
    bool ProcessPayment(decimal amount);
}