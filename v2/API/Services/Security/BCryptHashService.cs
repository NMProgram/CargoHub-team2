namespace API.Services.Security;

public class BCryptHashService : IHashService
{
    public string Hash(string pass)
    {
        return BCrypt.Net.BCrypt.EnhancedHashPassword(pass);
    }

    public bool VerifyHash(string pass, string hash)
    {
        return BCrypt.Net.BCrypt.EnhancedVerify(pass, hash);
    }
}