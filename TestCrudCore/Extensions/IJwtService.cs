namespace TestCrudCore.Extensions
{
    public interface IJwtService
    {
        string GenerateToken(int UserId, string UserName);
    }
}
