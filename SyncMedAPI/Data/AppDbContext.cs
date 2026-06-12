using SyncMedAPI.Models;

namespace SyncMedAPI.Data;

public class AppDbContext
{
    public List<UserDetails> Users { get; set; } = new();
    public List<MedicineDetails> Medicines { get; set; } = new();

    public List<CartDetails> CartItems { get; set; } = new();
    public List<OrderDetails> Orders { get; set; } = new();
    public List<OrderItemDetails> OrderItems { get; set; } = new();

    public AppDbContext()
    {
        Users = new List<UserDetails>
        {
            new UserDetails
            {
                UserId = 1,
                Name = "Admin",
                Email = "admin@gmail.com",
                Username="Tharun",
                Password = "123",
                DOB = new DateTime(1995, 1, 1),
                Role = "Admin",
                Balance = 1000,
                IsActive = true
            },
            new UserDetails
            {
                UserId = 2,
                Name = "User",
                Email = "user@gmail.com",
                Username="Varun",
                Password = "123",
                DOB = new DateTime(2000, 1, 1),
                Role = "User",
                Balance = 500,
                IsActive = true
            }
        };

        Medicines = new List<MedicineDetails>
        {
            new MedicineDetails
            {
                MedicineId = 1,
                Name = "Paracetamol",
                Photo = "paracetamol.jpg",
                QuantityAvailable = 50,
                ExpiryDate = new DateTime(2027, 12, 31),
                UnitPrice = 20,
                IsActive = true
            },
            new MedicineDetails
            {
                MedicineId = 2,
                Name = "Cetaphil",
                Photo = "cetaphil.jpg",
                QuantityAvailable = 30,
                ExpiryDate = new DateTime(2027, 6, 30),
                UnitPrice = 150,
                IsActive = true
            }
        };
    }
}
