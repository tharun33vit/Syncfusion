using SyncMedAPI.Data;
using SyncMedAPI.Models;
using SyncMedAPI.Services.Interfaces;

namespace SyncMedAPI.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public (bool, string) PlaceOrder(string email)
    {
        var userId=_context.Users.FirstOrDefault(c=>c.Email==email)!.UserId;
        var cartItems = _context.CartItems.Where(c => c.UserId == userId).ToList();

        if (!cartItems.Any())
            return (false, "Cart is empty");

        int orderId = _context.Orders.Count + 1;

        var order = new OrderDetails
        {
            OrderId = orderId,
            UserId = userId,
            OrderDate = DateTime.Now,
            OrderStatus = "Placed"
        };

        _context.Orders.Add(order);

        foreach (var item in cartItems)
        {
            var medicine = _context.Medicines.FirstOrDefault(m => m.MedicineId == item.MedicineId);

            if (medicine != null)
            {
                _context.OrderItems.Add(new OrderItemDetails
                {
                    OrderId = orderId,
                    UserId = userId,
                    MedicineId = item.MedicineId,
                    PurchaseQuantity = item.Quantity,
                    Price = medicine.UnitPrice * item.Quantity,
                    ModifiedDate = DateTime.Now
                });

                medicine.QuantityAvailable -= item.Quantity;
            }
        }

        _context.CartItems.RemoveAll(c => c.UserId == userId);

        return (true, "Order placed successfully");
    }

    public List<OrderDetails> GetOrders(string email)
    {
        var userId=_context.Users.FirstOrDefault(c=>c.Email==email)!.UserId;
        return _context.Orders.Where(o => o.UserId == userId).ToList();
    }

    public OrderDetails? GetOrderById(int orderId)
    {
        return _context.Orders.FirstOrDefault(o => o.OrderId == orderId);
    }

   public (bool, string) DeleteOrder(int orderId)
{
    var order = _context.Orders
        .FirstOrDefault(o => o.OrderId == orderId);

    if (order == null)
        return (false, "Order not found");

    if (order.OrderStatus == "Cancelled")
        return (false, "Order already cancelled");

    var items = _context.OrderItems
        .Where(o => o.OrderId == orderId)
        .ToList();

    foreach (var item in items)
    {
        var medicine = _context.Medicines
            .FirstOrDefault(m => m.MedicineId == item.MedicineId);

        if (medicine != null)
        {
            medicine.QuantityAvailable += item.PurchaseQuantity;
        }
    }

    order.OrderStatus = "Cancelled";

    return (true, "Order cancelled successfully");
}

public List<OrderDetails> GetAllOrders()
{
    return _context.Orders;
}

}