namespace netcore_blazor_e_commerce.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public Customer Customer { get; set; } = new();
    public List<OrderItem> OrderItems { get; set; } = new();
    public decimal TotalAmount => OrderItems.Sum(item => item.Subtotal);
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
}

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}
