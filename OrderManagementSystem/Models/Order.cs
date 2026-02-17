namespace OrderManagementSystem.Models;

public class Order
{
    public string Id { get; }
    public List<OrderItem> Items { get; } = new();
    public bool Paid { get; private set; }

    public Order(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id requerido");

        Id = id;
    }

    public void AddItem(OrderItem item)
    {
        Items.Add(item);
    }

    public decimal CalculateTotal()
        => Items.Sum(i => i.GetSubtotal());

    public void MarkAsPaid()
    {
        Paid = true;
    }
}