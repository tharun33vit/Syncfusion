using System.Runtime.CompilerServices;
using SyncMedAPI.Models;

namespace SyncMedAPI.Services.Interfaces;

public interface ICartService
{
    (bool, string) AddToCart(string email, int medicineId, int quantity);
    List<CartDetails> GetCart(string email);
    (bool, string) UpdateCart(string email,int cartId, int quantity);
    (bool, string) RemoveFromCart(string email,int cartId);
    (bool, string) ClearCart(string email);
}