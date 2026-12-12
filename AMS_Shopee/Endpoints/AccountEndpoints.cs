using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Antiforgery;
using System.Security.Claims;
using AMS_Shopee.Data;
using AMS_Shopee.Data.Entities;
using AMS_Shopee.Services.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AMS_Shopee.Endpoints;

public static class AccountEndpoints
{
    private const uint MaxFailures = 5;
    private static readonly TimeSpan LockFor = TimeSpan.FromMinutes(15);
    private const int TargetBcryptCost = 12;
    private static readonly TimeZoneInfo Manila = AMS_Shopee.Services.PhZone.Manila;

    public sealed class LoginForm
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string? ReturnUrl { get; set; }
        public uint? PendingItemId { get; set; }   // item the guest tried to add
        public int? PendingQty { get; set; }
        public bool RememberMe { get; set; }       // "Keep me signed in for 7 days"
    }

    public static void MapAccountEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/account");

        group.MapPost("/login", async ([FromForm] LoginForm f, HttpContext http,
                                       IDbContextFactory<AmsDbContext> dbFactory, TimeProvider clock, IWebHostEnvironment env) =>
        {
            var back = SafeLocal(f.ReturnUrl);
            var username = f.Username.Trim();
            await using var db = await dbFactory.CreateDbContextAsync();
            var now = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Manila).DateTime;
            var ip = http.Connection.RemoteIpAddress?.ToString();

            var user = await db.Users.Include(u => u.Office)
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user?.LockedUntil is { } until && until > now)
                return Results.LocalRedirect(Append(back, "login=locked"));

            var ok = user is not null && user.IsActive != false && PasswordMatches(f.Password, user.PasswordHash);
            // The shared starting password of the sample office accounts is public, so it can't sign in.
            // AMS has to reset the account first. Only someone who typed that password sees this message.
            var samplePassword = ok && !env.IsDevelopment() && PasswordRules.HasSamplePassword(user!.PasswordHash);
            db.LoginAttempts.Add(new LoginAttempt { Username = username, IpAddress = ip, WasSuccessful = ok && !samplePassword });
            if (samplePassword)
            {
                await db.SaveChangesAsync();
                return Results.LocalRedirect(Append(back, "login=setup"));
            }

            if (!ok)
            {
                if (user is not null && ++user.FailedLoginAttempts >= MaxFailures)
                {
                    user.LockedUntil = now + LockFor;
                    user.FailedLoginAttempts = 0;
                }
                await db.SaveChangesAsync();
                return Results.LocalRedirect(Append(back, "login=failed"));   // the modal opens again with a message
            }

            user!.FailedLoginAttempts = 0;
            user.LockedUntil = null;
            user.LastLoginAt = now;
            if (BCrypt.Net.BCrypt.PasswordNeedsRehash(user.PasswordHash, TargetBcryptCost))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(f.Password, TargetBcryptCost);
            db.UserActivities.Add(new UserActivity
            {
                UserId = user.UserId, ActivityType = "LOGIN", Description = "Signed in", IpAddress = ip,
            });
            await db.SaveChangesAsync();

            await SignInAsync(http, user, f.RememberMe, SignedOutSessions.NewId());

            if (f.PendingItemId is uint itemId)
                back = Append(back, $"add={itemId}&qty={Math.Max(1, f.PendingQty ?? 1)}");
            return Results.LocalRedirect(back);
        }).RequireRateLimiting("login");

        // This gives a fresh login cookie with the latest account details.
        // Right after a password change, Change password sends a short signed note ("changed"),
        // because the old cookie may already be rejected for its old password stamp.
        // Without a note, the person has to be logged in as usual.
        group.MapGet("/refresh", async (HttpContext http, IDbContextFactory<AmsDbContext> dbFactory,
                                        IDataProtectionProvider protection, string? returnUrl, string? changed) =>
        {
            var note = AMS_Shopee.Services.Security.SessionGuard.ReadPasswordChangedNote(protection, changed);
            uint id;
            if (note is { } n) id = n.UserId;
            else if (!uint.TryParse(http.User.FindFirstValue(ClaimTypes.NameIdentifier), out id))
                return Results.LocalRedirect("/");

            await using var db = await dbFactory.CreateDbContextAsync();
            var user = await db.Users.Include(u => u.Office).AsNoTracking().FirstOrDefaultAsync(u => u.UserId == id);
            if (user is null || user.IsActive == false
                || (note is { } c && c.Stamp != AMS_Shopee.Services.Security.SessionGuard.PasswordStamp(user.PasswordHash)))
            {
                await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return Results.LocalRedirect("/");
            }
            var keep = note?.KeepSignedIn
                ?? (await http.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme)).Properties?.IsPersistent
                ?? false;
            await SignInAsync(http, user, keep, http.User.FindFirstValue(SignedOutSessions.Claim) ?? SignedOutSessions.NewId());
            return Results.LocalRedirect(SafeLocal(returnUrl));
        });

        group.MapPost("/logout", async (HttpContext http, IAntiforgery antiforgery, IDbContextFactory<AmsDbContext> dbFactory, ILoggerFactory logs) =>
        {
            // The sign-out form sends the form token, so another website can't sign people out.
            if (!await antiforgery.IsRequestValidAsync(http)) return Results.LocalRedirect("/");
            // Copies of this sign-in cookie stop working too (Services/Security/SignedOutSessions.cs)
            await using (var db = await dbFactory.CreateDbContextAsync())
                await SignedOutSessions.RecordAsync(db, http.User.FindFirstValue(SignedOutSessions.Claim), logs.CreateLogger("AMS_Shopee.SignOut"));
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.LocalRedirect("/?logout=done");   // SignInNotice shows the check
        });
    }

    // sessionId: a new one at sign-in, the same one when the cookie is only refreshed (see SignedOutSessions)
    private static Task SignInAsync(HttpContext http, User user, bool keepSignedIn, string sessionId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, string.IsNullOrWhiteSpace(user.DisplayName) ? user.FullName : user.DisplayName),
            new(ClaimTypes.Role, user.Role),
            new("office_id", user.OfficeId?.ToString() ?? ""),
            new("office_acronym", user.Office?.OfficeAcronym ?? ""),
            new("can_requisition", user.Office?.CanRequisition == true ? "1" : "0"),
            new("must_change_password", user.RequirePasswordChange ? "1" : "0"),
            new(AMS_Shopee.Services.Security.SessionGuard.StampClaim, AMS_Shopee.Services.Security.SessionGuard.PasswordStamp(user.PasswordHash)),
            new(AMS_Shopee.Services.Security.SessionGuard.KeepClaim, keepSignedIn ? "1" : "0"),
            new(SignedOutSessions.Claim, sessionId),
        };
        return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties
            {
                IsPersistent = keepSignedIn,
                ExpiresUtc = keepSignedIn ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddHours(9),
            });
    }

    private static bool PasswordMatches(string password, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(password, hash); }
        catch (BCrypt.Net.SaltParseException) { return false; }
    }

    private static string SafeLocal(string? url) =>
        !string.IsNullOrEmpty(url) && url.StartsWith('/') && !url.StartsWith("//") && !url.StartsWith("/\\")
            ? url : "/";

    private static string Append(string url, string query) =>
        url + (url.Contains('?') ? "&" : "?") + query;
}
