namespace OrderManagementSystem.Models;

public class Product
{
    public string Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; private set; }

    public Product(string id, string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id requerido");

        if (price <= 0)
            throw new ArgumentException("Precio inválido");

        if (stock < 0)
            throw new ArgumentException("Stock inválido");

        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public void ReduceStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Cantidad inválida");

        if (quantity > Stock)
            throw new InvalidOperationException("Stock insuficiente");

        Stock -= quantity;
    }
}