namespace API.Services.Security;

public interface IHashService
{
    string Hash(string pass);
    bool VerifyHash(string pass, string hash);
}
