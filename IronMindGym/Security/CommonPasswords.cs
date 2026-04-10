using System.Collections.Frozen;

namespace IronMindGym.Security;

// The most used passwords that are long enough for the registration form: guessed first, so none of them is accepted.
public static class CommonPasswords
{
    private static readonly FrozenSet<string> Known = Load();

    public static bool Contains(string password) => Known.Contains(password);

    private static FrozenSet<string> Load()
    {
        using var stream = typeof(CommonPasswords).Assembly.GetManifestResourceStream("IronMindGym.Security.common-passwords.txt")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(line => !line.StartsWith('#')).ToFrozenSet(StringComparer.OrdinalIgnoreCase);
    }
}
