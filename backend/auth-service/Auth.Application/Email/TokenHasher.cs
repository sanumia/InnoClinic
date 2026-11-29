using System.Security.Cryptography;
using System.Text;

namespace Auth.Application.Email;

public static class TokenHasher
{
    public static string Hash(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }

    public static bool Matches(string token, string? hash)
    {
        if (string.IsNullOrEmpty(hash))
            return false;

        var computed = Hash(token);
        var left = Encoding.UTF8.GetBytes(computed);
        var right = Encoding.UTF8.GetBytes(hash);
        return left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right);
    }
}
