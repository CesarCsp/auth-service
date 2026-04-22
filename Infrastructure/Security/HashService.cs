namespace AuthService.Infrastructure.Security;

public interface IHashService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}

public class HashService : IHashService
{
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, 12);
    }

    public bool VerifyPassword(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(hash) || hash.Length < 60)
            throw new ArgumentException("Hash inválido");

        if (!hash.StartsWith("$2a$") && !hash.StartsWith("$2b$") && !hash.StartsWith("$2x$") && !hash.StartsWith("$2y$"))
            throw new ArgumentException("Hash no es BCrypt válido");

        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}