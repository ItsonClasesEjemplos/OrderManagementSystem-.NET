namespace OrderManagementSystem.Models;

public class OrderItem
{
    public Product Product { get; }
    public int Quantity { get; }

    public OrderItem(Product product, int quantity)
    {
        if (product == null)
            throw new ArgumentException("Producto requerido");

        if (quantity <= 0)
            throw new ArgumentException("Cantidad inválida");

        Product = product;
        Quantity = quantity;
    }

    public decimal GetSubtotal()
        => Product.Price * Quantity;
}