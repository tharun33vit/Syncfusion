namespace SyncMedAPI.Models;

public class CartDetails
{
    public int CartId { get; set; }
    public int UserId { get; set; }
    public int MedicineId { get; set; }
    public int Quantity { get; set; }
}
