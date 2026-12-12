// This makes sure a login is still valid later on.
// I check the logged-in session against the database (at most every 5 minutes):
// a deactivated account, changed role or office permission, a changed/reset password, or signing out
// (on any copy of the cookie, see SignedOutSessions)
// ends the session, both on page loads (cookie check) and on open pages (Blazor revalidation).

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AMS_Shopee.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace AMS_Shopee.Services.Security;

public static class SessionGuard
{
    public static readonly TimeSpan CheckEvery = TimeSpan.FromMinutes(5);
    public const string StampClaim = "pwd_stamp";
    public const string KeepClaim = "keep_signed_in";
    private const string PasswordChangedPurpose = "AMS_Shopee.Account.PasswordChanged.v1";
    private static readonly TimeSpan PasswordChangedLifetime = TimeSpan.FromMinutes(1);
    private const string CheckedKey = "checked_at";

    /// A short fingerprint of the password hash. It changes when the password changes,
    /// without putting the hash itself in the cookie.
    public static string PasswordStamp(string passwordHash) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(passwordHash)))[..16];

    // This is the note Change password hands to /account/refresh. Right after a password change the
    // cookie still has the old stamp, so the cookie check could log the person out before /account/refresh
    // runs. The note is signed by the server, lasts 1 minute and only works for the new password,
    // so /account/refresh can give a new cookie without needing the old one.
    public static string PasswordChangedNote(IDataProtectionProvider protection, uint userId, string newPasswordHash, bool keepSignedIn) =>
        protection.CreateProtector(PasswordChangedPurpose).ToTimeLimitedDataProtector()
            .Protect($"{userId}|{PasswordStamp(newPasswordHash)}|{(keepSignedIn ? 1 : 0)}", PasswordChangedLifetime);

    public static (uint UserId, string Stamp, bool KeepSignedIn)? ReadPasswordChangedNote(IDataProtectionProvider protection, string? note)
    {
        if (string.IsNullOrWhiteSpace(note)) return null;
        try
        {
            var parts = protection.CreateProtector(PasswordChangedPurpose).ToTimeLimitedDataProtector().Unprotect(note).Split('|');
            return parts.Length == 3 && uint.TryParse(parts[0], out var id) ? (id, parts[1], parts[2] == "1") : null;
        }
        catch (CryptographicException) { return null; }   // expired or edited
    }

    public static async Task<bool> IsStillValidAsync(ClaimsPrincipal principal, IDbContextFactory<AmsDbContext> dbFactory, CancellationToken ct = default)
    {
        if (!uint.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return false;
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var u = await db.Users.AsNoTracking().Where(x => x.UserId == id)
            .Select(x => new { x.IsActive, x.Role, x.PasswordHash, Can = x.Office != null && x.Office.CanRequisition == true })
            .FirstOrDefaultAsync(ct);

        return u is not null
            && u.IsActive != false
            && principal.FindFirstValue(ClaimTypes.Role) == u.Role
            && (principal.FindFirstValue("can_requisition") == "1") == u.Can
            && principal.FindFirstValue(StampClaim) == PasswordStamp(u.PasswordHash)
            && !await SignedOutSessions.IsSignedOutAsync(db, principal.FindFirstValue(SignedOutSessions.Claim), ct);
    }

    /// Cookie check on every request (limited to one database query per 5 minutes per user).
    public static async Task ValidatePrincipalAsync(CookieValidatePrincipalContext context)
    {
        if (context.Principal is null) return;
        var props = context.Properties;
        if (props.Items.TryGetValue(CheckedKey, out var last) &&
            DateTimeOffset.TryParse(last, out var at) && DateTimeOffset.UtcNow - at < CheckEvery)
            return;

        bool valid;
        try
        {
            var dbFactory = context.HttpContext.RequestServices.GetRequiredService<IDbContextFactory<AmsDbContext>>();
            valid = await IsStillValidAsync(context.Principal, dbFactory, context.HttpContext.RequestAborted);
        }
        catch (Exception)
        {
            return;   // database problem, so I don't log everyone out, just try again on the next request
        }

        if (!valid)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return;
        }
        props.Items[CheckedKey] = DateTimeOffset.UtcNow.ToString("O");
        context.ShouldRenew = true;
    }
}

/// Checks the logged-in office of an OPEN page every 5 minutes, so a deactivated
/// account becomes a guest even if the page is never reloaded.
public sealed class RevalidatingAuthStateProvider(ILoggerFactory loggerFactory, IDbContextFactory<AmsDbContext> dbFactory)
    : RevalidatingServerAuthenticationStateProvider(loggerFactory)
{
    protected override TimeSpan RevalidationInterval => SessionGuard.CheckEvery;

    protected override async Task<bool> ValidateAuthenticationStateAsync(AuthenticationState state, CancellationToken ct)
    {
        if (state.User.Identity?.IsAuthenticated != true) return true;   // guests, nothing to check
        try { return await SessionGuard.IsStillValidAsync(state.User, dbFactory, ct); }
        catch (Exception) { return true; }   // keep the page usable if the database has a problem
    }
}
