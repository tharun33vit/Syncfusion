using SyncMedAPI.Models;

namespace SyncMedAPI.Services.Interfaces;

public interface IOrderService
{
    (bool, string) PlaceOrder(string email);
    List<OrderDetails> GetOrders(string email);
    OrderDetails? GetOrderById(int orderId);
    (bool, string) DeleteOrder(int orderId);

    List<OrderDetails> GetAllOrders();

}