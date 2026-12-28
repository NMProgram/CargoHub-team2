namespace API.Services.Security;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using API.Models;

using Microsoft.IdentityModel.Tokens;

public class JwtTokenService : ITokenService
{
    public string CreateToken(User user)
    {
        string key = Environment.GetEnvironmentVariable("JWT_KEY")
            ?? throw new KeyNotFoundException("The JWT key environment variable was not set.");

        int expireMins = int.Parse(Environment.GetEnvironmentVariable("JWT_EXPIRE_MINS")
            ?? throw new KeyNotFoundException("The JWT Expiry minutes environment variable was not set."));

        ICollection<Claim> claims = GetClaims(user);

        SigningCredentials signature = CreateSignature(key);

        JwtSecurityToken token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMins),
            signingCredentials: signature
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static ICollection<Claim> GetClaims(User user)
    {
        ICollection<Claim> claims = [
            new Claim(JwtRegisteredClaimNames.Sub, user.ID.ToString()),
            new Claim("API_KEY", user.APIKey),
        ];

        foreach (var role in user.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role.Name));
        }

        return claims;
    }

    private static SigningCredentials CreateSignature(string key)
    {
        return new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256
        );
    }
}