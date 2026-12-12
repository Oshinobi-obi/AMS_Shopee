// Password rules for e-SRS (e-PINS and e-LEDGER use the same ones):
//   8 or more characters with a letter and a number, not a very common password
//   (like "Password1" or "Welcome2026"), and not the username.
//
// It also knows the office accounts made by Database/002_sample_data.sql. That script gave every
// office the same starting password and it is on GitHub, so anyone could know it. Those accounts
// can't sign in until AMS resets them in e-PINS > Accounts. Only the hash is kept here, never the password.

namespace AMS_Shopee.Services.Security;

public static class PasswordRules
{
    public const int MinLength = 8;
    public const int MaxLength = 128;

    /// The password hash that 002_sample_data.sql gives every office account.
    public const string SampleHash = "$2b$12$eYn/08ASuRZfWepdU/3W6uosoKKhPSk/jZjmIYtHzmPEZfqnbrB3W";

    /// True while the account still has the shared starting password from the sample script.
    public static bool HasSamplePassword(string? passwordHash) => passwordHash == SampleHash;

    /// True when someone picks the public sample password again. It's a BCrypt check, so call it when
    /// saving, not on every key press.
    public static bool IsSamplePassword(string password)
    {
        try { return BCrypt.Net.BCrypt.Verify(password, SampleHash); }
        catch (BCrypt.Net.SaltParseException) { return false; }
    }

    /// What's wrong with a new password, or null when it's fine. Quick enough to run while typing.
    public static string? Problem(string password, string? username = null, int minLength = MinLength)
    {
        if (password.Length < minLength) return $"Use at least {minLength} characters.";
        if (password.Length > MaxLength) return $"Use {MaxLength} characters or fewer.";
        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit)) return "Use at least one letter and one number.";
        if (IsCommon(password)) return "That password is too easy to guess. Avoid common words like \"password\" or \"welcome\".";
        var name = username?.Trim() ?? "";
        if (name.Length >= 4 && password.Contains(name, StringComparison.OrdinalIgnoreCase))
            return "Don't use your username in the password.";
        return null;
    }

    // Words people often use with a few numbers or symbols at the end ("Welcome1!", "P@ssw0rd2026").
    private static readonly HashSet<string> CommonWords = new(StringComparer.Ordinal)
    {
        "password", "passwd", "pass", "qwerty", "qwertyuiop", "asdfgh", "asdfghjkl", "zxcvbn", "abc", "abcd",
        "abcde", "abcdef", "abcdefg", "abcdefgh", "letmein", "welcome", "admin", "administrator", "iloveyou",
        "iloveu", "changeme", "monkey", "dragon", "sunshine", "princess", "football", "baseball", "basketball",
        "master", "login", "user", "test", "guest", "default", "secret", "hello", "love", "summer", "winter",
        "ams", "deped", "office", "supply", "supplies", "finance", "ledger", "stockwatch", "philippines",
        "manila", "pilipinas", "mahalkita",
    };

    private static bool IsCommon(string password)
    {
        // Drop the numbers and symbols at the end, read the usual look-alikes (@ = a, 0 = o, ...),
        // then keep only the letters.
        var core = password.TrimEnd("0123456789!@#$%^&*()-_=+.,?~ ".ToCharArray());
        if (core.Length == 0) core = password;
        var letters = new string(core.ToLowerInvariant()
            .Select(c => c switch { '@' or '4' => 'a', '0' => 'o', '1' or '!' => 'i', '3' => 'e', '$' or '5' => 's', '7' => 't', _ => c })
            .Where(char.IsLetter).ToArray());
        return letters.Length == 0
            || CommonWords.Contains(letters)
            || letters.Distinct().Count() == 1;   // "aaaaaaa1"
    }
}
