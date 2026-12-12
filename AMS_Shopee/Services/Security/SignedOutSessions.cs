// Signing out ends the session for good, not just in the browser that signed out.
// e-PINS, e-SRS and e-LEDGER all use this same file, and the signed_out_sessions table
// (database update 023 in e-SRS's Database folder).
//
// Every sign-in gets a random session id in its cookie. Signing out saves that id in signed_out_sessions,
// and SessionGuard (the account check every 5 minutes) turns away any cookie whose id is there.
// So a copied cookie stops working within 5 minutes of signing out, instead of lasting until it expires.
// Before update 023 is run, the table is missing: then signing out works the old way and nothing breaks.

using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace AMS_Shopee.Services.Security;

public static class SignedOutSessions
{
    public const string Claim = "session_id";

    public static string NewId() => Guid.NewGuid().ToString("N");

    /// Saves the session id when someone signs out. It stays 8 days, longer than any cookie lasts
    /// (7 days with "Keep me signed in"), and older rows are cleared out at the same time.
    public static async Task RecordAsync(DbContext db, string? sessionId, ILogger log)
    {
        if (string.IsNullOrEmpty(sessionId)) return;   // a cookie from before this change
        try
        {
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT IGNORE INTO signed_out_sessions (session_id, expires_at) VALUES ({sessionId}, UTC_TIMESTAMP() + INTERVAL 8 DAY)");
            await db.Database.ExecuteSqlRawAsync("DELETE FROM signed_out_sessions WHERE expires_at < UTC_TIMESTAMP()");
        }
        catch (Exception ex) when (IsMissingTable(ex))
        {
            log.LogWarning("Sign-out couldn't end other copies of the session: run database update 023_signed_out_sessions.sql");
        }
    }

    /// True when this session was signed out (so a copy of its cookie must not work anymore).
    public static async Task<bool> IsSignedOutAsync(DbContext db, string? sessionId, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(sessionId)) return false;
        try
        {
            return await db.Database
                .SqlQuery<long>($"SELECT COUNT(*) AS `Value` FROM signed_out_sessions WHERE session_id = {sessionId}")
                .SingleAsync(ct) > 0;
        }
        catch (Exception ex) when (IsMissingTable(ex))
        {
            return false;   // update 023 isn't in this database yet
        }
    }

    private static bool IsMissingTable(Exception ex) =>
        ex is MySqlException { ErrorCode: MySqlErrorCode.NoSuchTable }
        || ex.InnerException is MySqlException { ErrorCode: MySqlErrorCode.NoSuchTable };
}
