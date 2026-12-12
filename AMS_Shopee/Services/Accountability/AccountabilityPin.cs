// This is the PIN of My accountability (database update 021). The person creates it themselves,
// the first time they open the page, right after their birthday matches. AMS never sees it.
// Like the birthday, I only save it as a one-way PBKDF2 hash.
// Format: pbkdf2-sha256$<iterations>$<salt base64>$<hash base64>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace AMS_Shopee.Services.Accountability;

public static class AccountabilityPin
{
    public const int Length = 6;
    private const int Iterations = 100_000, SaltBytes = 16, HashBytes = 32;
    private const string Scheme = "pbkdf2-sha256";

    public static bool IsWellFormed(string? pin) => pin is { Length: Length } && pin.All(char.IsAsciiDigit);

    /// Why a new PIN can't be used, or null if it's fine.
    public static string? Problem(string? pin, DateOnly birthday)
    {
        if (!IsWellFormed(pin)) return $"Use exactly {Length} numbers.";
        if (IsEasy(pin!)) return "That PIN is too easy to guess. Avoid repeated or counting numbers like 111111, 123456 or 121212.";
        if (BirthdayForms(birthday).Contains(pin)) return "Don't use your birthday as your PIN.";
        return null;
    }

    public static string Hash(long personnelId, string pin)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltBytes);
        var hash = Derive(personnelId, pin, salt, Iterations);
        return $"{Scheme}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verify(long personnelId, string? pin, string stored)
    {
        if (!IsWellFormed(pin)) return false;
        var parts = stored.Split('$');
        if (parts.Length != 4 || parts[0] != Scheme || !int.TryParse(parts[1], out var iterations)) return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            return CryptographicOperations.FixedTimeEquals(Derive(personnelId, pin!, salt, iterations), expected);
        }
        catch (FormatException) { return false; }
    }

    // 111111, 123456, 987654, 121212, 123123
    private static bool IsEasy(string pin)
    {
        var steps = pin.Zip(pin.Skip(1), (a, b) => b - a).Distinct().ToList();
        if (steps.Count == 1 && steps[0] is 0 or 1 or -1) return true;
        return pin == string.Concat(Enumerable.Repeat(pin[..2], Length / 2))
            || pin == string.Concat(Enumerable.Repeat(pin[..3], Length / 3));
    }

    private static string[] BirthdayForms(DateOnly d) =>
        [.. new[] { "MMddyy", "ddMMyy", "yyMMdd", "MMyyyy", "yyyyMM" }.Select(f => d.ToString(f, CultureInfo.InvariantCulture))];

    // "pin|" keeps these hashes apart from the birthday hashes, which use the same person id
    private static byte[] Derive(long personnelId, string pin, byte[] salt, int iterations) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes($"pin|{personnelId}|{pin}"), salt, iterations, HashAlgorithmName.SHA256, HashBytes);
}
