using SyncMedAPI.Data;
using SyncMedAPI.Models;
using SyncMedAPI.Services.Interfaces;

 
namespace SyncMedAPI.Services
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;
 
        public AdminService(AppDbContext context)
        {
            _context = context;
        }
 
       
        public (bool, string) CreateAdmin(SignupUserDetails admin)
        {
            if (_context.Users.Any(u => u.Email == admin.Email))
                return (false, "User already exists");
            var signupuser=new UserDetails ();
            signupuser.UserId = _context.Users.Count + 1;
            signupuser.Balance = 0;
            signupuser.IsActive = true;
            signupuser.Role = "Admin";
            signupuser.Email=admin.Email;
            signupuser.Username=admin.Username;
            signupuser.Password=admin.Password;
            signupuser.DOB=admin.Dob;
            _context.Users.Add(signupuser);
 
            return (true, "Admin created successfully");
        }
    }
}