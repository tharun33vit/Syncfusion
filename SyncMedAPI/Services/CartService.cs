using SyncMedAPI.Data;
using SyncMedAPI.Models;
using SyncMedAPI.Services.Interfaces;

namespace SyncMedAPI.Services;

public class CartService : ICartService
{
    private readonly AppDbContext _context;

    public CartService(AppDbContext context)
    {
        _context = context;
    }

    public (bool, string) AddToCart(string email, int medicineId, int quantity)
    {
        var medicine = _context.Medicines.FirstOrDefault(m => m.MedicineId == medicineId && m.IsActive);
        var userId=_context.Users.FirstOrDefault(c=>c.Email==email)!.UserId;

        if (medicine == null)
            return (false, "Medicine not found");

        if (quantity <= 0)
            return (false, "Invalid quantity");

        var cart = new CartDetails
        {
            CartId = _context.CartItems.Count + 1,
            UserId = userId,
            MedicineId = medicineId,
            Quantity = quantity
        };

        _context.CartItems.Add(cart);

        return (true, "Added to cart");
    }

    public List<CartDetails> GetCart(string email)
    {
        var userId=_context.Users.FirstOrDefault(c=>c.Email==email)!.UserId;
        return _context.CartItems.Where(c => c.UserId == userId).ToList();
    }

    public (bool, string) UpdateCart(string email, int cartId, int quantity)
    {
        var userId=_context.Users.FirstOrDefault(c=>c.Email==email)!.UserId;
        var item = _context.CartItems
            .FirstOrDefault(c => c.CartId == cartId && c.UserId == userId);
       
        if (item == null)
            return (false, "Cart item not found or not authorized");

        if (quantity <= 0)
            return (false, "Quantity must be greater than 0");

        var medicine = _context.Medicines
            .FirstOrDefault(m => m.MedicineId == item.MedicineId && m.IsActive);

        if (medicine == null)
            return (false, "Medicine not found");

        if (medicine.ExpiryDate <= DateTime.Now)
            return (false, "Medicine is expired");

        if (quantity > medicine.QuantityAvailable)
            return (false, "Not enough stock");

        item.Quantity = quantity;

        return (true, "Cart updated successfully");
    }


    public (bool, string) RemoveFromCart(string email, int cartId)
    {
         var userId=_context.Users.FirstOrDefault(c=>c.Email==email)!.UserId;
        var item = _context.CartItems
            .FirstOrDefault(c => c.CartId == cartId && c.UserId == userId);

        if (item == null)
            return (false, "Cart item not found or not authorized");

        _context.CartItems.Remove(item);

        return (true, "Item removed from cart");
    }


    public (bool, string) ClearCart(string email)
    {
         var userId=_context.Users.FirstOrDefault(c=>c.Email==email)!.UserId;
        var items = _context.CartItems.Where(c => c.UserId == userId).ToList();

        if (!items.Any())
            return (false, "Cart already empty");

        _context.CartItems.RemoveAll(c => c.UserId == userId);

        return (true, "Cart cleared successfully");
    }

}

