namespace SyncMedAPI.Models;

public class UserDetails
{
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = "";
    public DateTime DOB { get; set; }
    public string Role { get; set; } = "";
    public decimal Balance { get; set; }
    public bool IsActive { get; set; }
}