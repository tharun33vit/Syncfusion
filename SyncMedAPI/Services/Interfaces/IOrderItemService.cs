using SyncMedAPI.Models;

namespace SyncMedAPI.Services.Interfaces;

public interface IOrderItemService
{
    List<OrderItemDetails> GetOrderItems(int orderId);
    List<OrderItemDetails> GetAllOrderItems();
}