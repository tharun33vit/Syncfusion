namespace SyncMedAPI.Services.Interfaces

{
    public interface IAdminService
    {
        (bool, string) CreateAdmin(SignupUserDetails admin);
    }
}