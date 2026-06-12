using SyncMedAPI.Data;
using SyncMedAPI.Models;
using SyncMedAPI.Services.Interfaces;

namespace SyncMedAPI.Services;

public class OrderItemService : IOrderItemService
{
    private readonly AppDbContext _context;

    public OrderItemService(AppDbContext context)
    {
        _context = context;
    }

    public List<OrderItemDetails> GetOrderItems(int orderId)
    {
        return _context.OrderItems.Where(o => o.OrderId == orderId).ToList();
    }

    public List<OrderItemDetails> GetAllOrderItems()
{
    return _context.OrderItems;
}

}