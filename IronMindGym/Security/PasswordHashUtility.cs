using Microsoft.AspNetCore.Identity;

namespace IronMindGym.Security;

public enum PasswordCheck
{
    Failed,
    Valid,
    ValidButOutdated
}

public static class PasswordHashUtility
{
    private static readonly PasswordHasher<object> Hasher = new();
    private static readonly object HashingContext = new();

    public static string Hash(string password) => Hasher.HashPassword(HashingContext, password);

    public static PasswordCheck Check(string password, string hash)
    {
        try
        {
            return Hasher.VerifyHashedPassword(HashingContext, hash, password) switch
            {
                PasswordVerificationResult.Success => PasswordCheck.Valid,
                PasswordVerificationResult.SuccessRehashNeeded => PasswordCheck.ValidButOutdated,
                _ => PasswordCheck.Failed
            };
        }
        catch (FormatException)
        {
            return PasswordCheck.Failed;
        }
    }

    public static bool Verify(string password, string hash) => Check(password, hash) != PasswordCheck.Failed;
}
