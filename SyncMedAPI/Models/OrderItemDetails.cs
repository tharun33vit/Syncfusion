namespace SyncMedAPI.Models;

public class OrderItemDetails
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public int MedicineId { get; set; }
    public int PurchaseQuantity { get; set; }
    public decimal Price { get; set; }
    public DateTime ModifiedDate { get; set; }
}