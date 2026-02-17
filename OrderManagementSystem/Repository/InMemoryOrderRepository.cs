using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repository;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _database = new();

    public void Save(Order order)
    {
        _database.Add(order);
    }

    public int Count()
        => _database.Count;
}