using SyncMedAPI.Models;


namespace SyncMedAPI.Services.Interfaces;

public interface IUserService
{
    (bool, string) SignUp(SignupUserDetails user);
    (bool, string) Login(string email, string password);
    (bool, string) Logout(int id);
    (bool, string) Recharge(int userId, decimal amount);
    UserDetails GetUserByEmail(string email);
}