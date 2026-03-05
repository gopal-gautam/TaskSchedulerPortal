using System.Security.Cryptography;
using System.Text;

namespace TaskSchedulerPortal.Services;

public class PasswordService
{
    public string HashPassword(string password)
    {
        using var sha = SHA256.Create();

        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));

        return Convert.ToBase64String(bytes);
    }

    public bool Verify(string password, string hash)
    {
        return HashPassword(password) == hash;
    }
}