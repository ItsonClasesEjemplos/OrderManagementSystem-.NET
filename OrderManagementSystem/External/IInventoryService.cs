using OrderManagementSystem.Models;

namespace OrderManagementSystem.External;

public interface IInventoryService
{
    void UpdateStock(Product product, int quantity);
}