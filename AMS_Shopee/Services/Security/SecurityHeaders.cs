// The security headers every response gets, and the cookie settings that go with them.
// e-PINS, e-SRS and e-LEDGER all use this same file.
//
// The Content-Security-Policy tells the browser to run only this site's own script files. So even
// if someone managed to put a <script> into a page, the browser wouldn't run it. The one inline
// script Blazor writes (the import map in App.razor) gets this page's random "nonce", so it still runs.
// If the policy ever blocks something it shouldn't, set "Security:CspReportOnly": true in appsettings:
// the browser then only warns in its console (F12) instead of blocking, until it's fixed.

using System.Security.Cryptography;
using Microsoft.AspNetCore.StaticAssets;

namespace AMS_Shopee.Services.Security;

public static class SecurityHeaders
{
    private const string NonceKey = "csp-nonce";

    /// The random script nonce of the page being made (App.razor puts it on the import map).
    public static string? Nonce(HttpContext? http) => http?.Items[NonceKey] as string;

    /// HSTS for a year, and the form-protection (antiforgery) cookie only over HTTPS.
    public static void AddSecurityOptions(this WebApplicationBuilder builder)
    {
        var httpAllowed = builder.Environment.IsDevelopment() || builder.Configuration.GetValue("Auth:AllowHttpCookies", false);
        builder.Services.AddHsts(o => o.MaxAge = TimeSpan.FromDays(365));
        builder.Services.AddAntiforgery(o =>
            o.Cookie.SecurePolicy = httpAllowed ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always);
    }

    public static IApplicationBuilder UseSecurityHeaders(this WebApplication app)
    {
        var reportOnly = app.Configuration.GetValue("Security:CspReportOnly", false);
        return app.Use(async (context, next) =>
        {
            var nonce = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));   // hex, so HTML never needs to escape it
            context.Items[NonceKey] = nonce;

            var h = context.Response.Headers;
            // The pages show personal data, so the browser shouldn't keep copies. The site's own files (CSS,
            // scripts, fonts, pictures) are skipped: they add their cache time to this header instead of
            // replacing it, so "no-store" would win and every page load would download them all again.
            if (context.GetEndpoint()?.Metadata.GetMetadata<StaticAssetDescriptor>() is null)
            {
                h["Cache-Control"] = "no-store, no-cache, must-revalidate";
                h["Pragma"] = "no-cache";
                h["Expires"] = "0";
            }

            h["X-Content-Type-Options"] = "nosniff";                // browsers shouldn't guess file types
            h["X-Frame-Options"] = "SAMEORIGIN";                    // other websites can't show this site in a frame
            var policy = Policy(context, nonce);
            if (reportOnly)
            {
                h["Content-Security-Policy"] = "frame-ancestors 'self'";
                h["Content-Security-Policy-Report-Only"] = policy;
            }
            else h["Content-Security-Policy"] = policy;
            h["Referrer-Policy"] = "strict-origin-when-cross-origin";
            h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=(), usb=()";
            h["Cross-Origin-Opener-Policy"] = "same-origin";
            h["Cross-Origin-Resource-Policy"] = "same-origin";      // other sites can't load these files
            h["X-XSS-Protection"] = "0";                            // the old browser filter caused more problems than it fixed
            await next();
        });
    }

    private static string Policy(HttpContext context, string nonce)
    {
        var https = context.Request.IsHttps;
        var socket = (https ? "wss://" : "ws://") + context.Request.Host;   // Blazor's live connection
        var parts = new List<string>
        {
            "default-src 'self'",
            $"script-src 'self' 'nonce-{nonce}'",
            "style-src 'self' 'unsafe-inline'",   // for style="..." on elements, also the ones Blazor sets
            "img-src 'self' data: blob:",         // photo previews before upload are blob: pictures
            "font-src 'self' data:",
            $"connect-src 'self' {socket}",
            "media-src 'self' data: blob:",
            "frame-src 'self' blob:",              // the PDF previews
            "worker-src 'self' blob:",
            "object-src 'none'",
            "base-uri 'self'",
            "form-action 'self'",
            "frame-ancestors 'self'",
        };
        if (https) parts.Add("upgrade-insecure-requests");
        return string.Join("; ", parts);
    }
}
