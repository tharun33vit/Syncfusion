namespace SyncMedAPI.Models;

public class MedicineDetails
{
    public int MedicineId { get; set; }
    public string Name { get; set; } = "";
    public string Photo { get; set; } = "";
    public int QuantityAvailable { get; set; }
    public DateTime ExpiryDate { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; }
}
