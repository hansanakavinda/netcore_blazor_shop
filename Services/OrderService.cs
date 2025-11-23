using netcore_blazor_e_commerce.Models;

namespace netcore_blazor_e_commerce.Services;

public class OrderService
{
    private readonly List<Order> _orders = new();
    private int _nextOrderId = 1;

    public Task<Order> CreateOrderAsync(Customer customer, List<CartItem> cartItems)
    {
        var order = new Order
        {
            Id = _nextOrderId++,
            OrderDate = DateTime.Now,
            Customer = customer,
            Status = OrderStatus.Pending
        };

        foreach (var cartItem in cartItems)
        {
            if (cartItem.Product != null)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    ProductName = cartItem.Product.Name,
                    Price = cartItem.Product.Price,
                    Quantity = cartItem.Quantity
                });
            }
        }

        _orders.Add(order);
        return Task.FromResult(order);
    }

    public Task<List<Order>> GetAllOrdersAsync()
    {
        return Task.FromResult(_orders.OrderByDescending(o => o.OrderDate).ToList());
    }

    public Task<Order?> GetOrderByIdAsync(int id)
    {
        return Task.FromResult(_orders.FirstOrDefault(o => o.Id == id));
    }

    public Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order != null)
        {
            order.Status = status;
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }
}
