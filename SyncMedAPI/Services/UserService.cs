using SyncMedAPI.Data;
using SyncMedAPI.Models;
using SyncMedAPI.Services.Interfaces;

namespace SyncMedAPI.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

   public (bool, string) SignUp(SignupUserDetails user)
        {
            if (_context.Users.Any(u => u.Email == user.Email))
                return (false, "User already exists");
            var signupuser=new UserDetails ();
            signupuser.UserId = _context.Users.Count + 1;
            signupuser.Balance = 0;
            signupuser.IsActive = true;
            signupuser.Role = "User";
            signupuser.Email=user.Email;
            signupuser.Username=user.Username;
            signupuser.Password=user.Password;
            signupuser.DOB=user.Dob;
            _context.Users.Add(signupuser);
 
            return (true, "Signup successful");
        }

    public (bool, string) Login(string email, string password)
    {
        var user = _context.Users.FirstOrDefault(x =>x.Email == email && x.Password == password && x.IsActive);

        if (user == null)
            return (false, "Invalid email or password");

        return (true, "Login successful");
    }

    public (bool, string) Logout(int id)
    {
        var user = _context.Users.FirstOrDefault(x => x.UserId == id && x.IsActive);

        if (user == null)
            return (false, "User not found");

        return (true, "Logout successful");
    }

    public (bool, string) Recharge(int userId, decimal amount)
    {
        var user = _context.Users.FirstOrDefault(x => x.UserId == userId);

        if (user == null)
            return (false, "User not found");

        if (amount <= 0)
            return (false, "Invalid amount");

        user.Balance += amount;

        return (true, "Recharge successful");
    }

    
public UserDetails GetUserByEmail(string email)
{
    return _context.Users.FirstOrDefault(x => x.Email == email)!;
}

}
