namespace UserManagementSystemApp.Repositories.Interfaces
{
    public interface IJwtService
    {
        string GenerateJwtToken(IUser user);

        string GenerateRefreshToken();

        bool ValidateRefreshToken(string token);
    }
}
