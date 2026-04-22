namespace AuthService.Infrastructure.Security;

using AuthService.Domain.Services;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;

public class RefreshTokenHasher : IRefreshTokenHasher
{
   

    public string GenerateOpaqueRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public string HashRefreshToken(string refreshToken)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    public bool VerifyRefreshToken(string refreshToken, string hash)
    {
        var refreshTokenHash = HashRefreshToken(refreshToken);
        return refreshTokenHash == hash;
    }
}