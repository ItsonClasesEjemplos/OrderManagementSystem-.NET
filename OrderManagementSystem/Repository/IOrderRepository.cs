using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repository;

public interface IOrderRepository
{
    void Save(Order order);
}