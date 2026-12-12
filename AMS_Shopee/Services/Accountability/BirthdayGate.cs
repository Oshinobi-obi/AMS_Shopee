// This is the birthday and PIN check of My accountability. The page is confidential, so before
// a person's documents are shown they have to prove it's them.
//
//   Only AMS sets birthdays, in e-PINS > Employees. Visitors can't set one here, because the page
//   needs no login and anyone could pick another person's name and set a birthday for them.
//   I only keep a hash of it (BirthdayHash) in personnel_birthdays (database update 019).
//
//   A birthday alone isn't private (officemates and Facebook friends know it), so the first time the
//   birthday matches, the person creates their own 6-digit PIN (AccountabilityPin, database update 021).
//   After that, the birthday AND the PIN are asked every time. AMS never sees the PIN; it can only
//   reset it in e-PINS > Employees, so the person can create a new one.
//
//   Wrong tries (birthday or PIN) share one counter: after 5 the person is locked out for 15 minutes.
//   To change a birthday, reset a PIN or unlock early, AMS uses e-PINS > Employees.
//
// When everything matches, the page gets a short pass (a protected token) that the PDF links
// use, so nobody can open a document just by guessing its address.

using AMS_Shopee.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace AMS_Shopee.Services.Accountability;

/// Ok: open the page. NeedsPin: the birthday matches but no PIN is made yet, so the person creates one.
/// PinRequired: a PIN is set but none was entered (the page didn't know yet). Nothing is counted.
public enum BirthdayCheck { Ok, NeedsPin, PinRequired, Wrong, Locked, NotSet, Unavailable }

public enum PinSave { Saved, AlreadySet, BirthdayChanged }

public sealed record BirthdayStatus(bool IsSet, DateTime? LockedUntilUtc, bool Unavailable = false, bool HasPin = false)
{
    public bool IsLocked => LockedUntilUtc is { } u && u > DateTime.UtcNow;
}

public sealed record BirthdayResult(BirthdayCheck Check, int TriesLeft = 0, DateTime? LockedUntilUtc = null);

public sealed class BirthdayGate(IDbContextFactory<AmsDbContext> dbFactory, IDataProtectionProvider protection, ILogger<BirthdayGate> log)
{
    public const int MaxTries = 5;
    public static readonly TimeSpan LockFor = TimeSpan.FromMinutes(15);
    /// How long a pass (and the opened page) stays valid.
    public static readonly TimeSpan PassLifetime = TimeSpan.FromMinutes(30);

    private readonly ITimeLimitedDataProtector _pass =
        protection.CreateProtector("AMS_Shopee.Accountability.Pass.v1").ToTimeLimitedDataProtector();

    public async Task<BirthdayStatus> StatusAsync(uint personnelId)
    {
        try
        {
            var row = await ReadAsync(personnelId);
            return new BirthdayStatus(row is not null, row?.LockedUntil, HasPin: row?.PinHash is not null);
        }
        catch (Exception ex) when (MissingSchema(ex))
        {
            log.LogError("personnel_birthdays is missing or old. Run database updates 019_personnel_birthdays.sql and 021_accountability_pin.sql.");
            return new BirthdayStatus(false, null, Unavailable: true);
        }
    }

    /// Checks the birthday, and the PIN once the person has made one.
    public async Task<BirthdayResult> VerifyAsync(uint personnelId, DateOnly birthday, string? pin)
    {
        BirthdayRow? row;
        try { row = await ReadAsync(personnelId); }
        catch (Exception ex) when (MissingSchema(ex)) { return new BirthdayResult(BirthdayCheck.Unavailable); }
        if (row is null) return new BirthdayResult(BirthdayCheck.NotSet);
        if (row.LockedUntil is { } until && until > DateTime.UtcNow) return new BirthdayResult(BirthdayCheck.Locked, 0, until);
        if (row.PinHash is not null && string.IsNullOrEmpty(pin)) return new BirthdayResult(BirthdayCheck.PinRequired);

        // I check both every time, even when the birthday is already wrong, so how long the check
        // takes doesn't tell a guesser whether the birthday was right.
        var birthdayOk = BirthdayHash.Verify(personnelId, birthday, row.BirthdayHash);
        var pinOk = row.PinHash is null || AccountabilityPin.Verify(personnelId, pin, row.PinHash);

        // This is the atomic part: every UPDATE below only runs while the person isn't locked,
        // and the try count goes up inside the database, so guesses sent at the same moment
        // from several tabs can't all read the same count and get past the 5-try limit.
        var now = DateTime.UtcNow;
        await using var db = await dbFactory.CreateDbContextAsync();
        if (birthdayOk && pinOk)
        {
            var opened = await db.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE personnel_birthdays SET failed_tries = 0, locked_until = NULL, last_verified = {now}
                 WHERE personnel_id = {personnelId} AND (locked_until IS NULL OR locked_until <= {now})");
            if (opened == 1) return new BirthdayResult(row.PinHash is null ? BirthdayCheck.NeedsPin : BirthdayCheck.Ok);
            return await LockedOrNotSetAsync(personnelId);   // other guesses locked it a moment ago
        }

        // MySQL runs these SET parts left to right, so locked_until already sees the new failed_tries.
        // If an old lock already ran out, the count starts over at 1.
        var counted = await db.Database.ExecuteSqlInterpolatedAsync($@"
            UPDATE personnel_birthdays
               SET failed_tries = CASE WHEN locked_until IS NOT NULL THEN 1 ELSE failed_tries + 1 END,
                   locked_until = CASE WHEN failed_tries >= {MaxTries} THEN {now.Add(LockFor)} ELSE NULL END
             WHERE personnel_id = {personnelId} AND (locked_until IS NULL OR locked_until <= {now})");
        if (counted == 0) return await LockedOrNotSetAsync(personnelId);

        var after = await ReadAsync(personnelId);
        if (after is null) return new BirthdayResult(BirthdayCheck.NotSet);
        if (after.LockedUntil is { } lockedUntil && lockedUntil > now)
        {
            log.LogWarning("My accountability of personnel {Id} locked after {Tries} wrong tries", personnelId, MaxTries);
            return new BirthdayResult(BirthdayCheck.Locked, 0, lockedUntil);
        }
        return new BirthdayResult(BirthdayCheck.Wrong, Math.Max(1, MaxTries - after.FailedTries));
    }

    /// Saves the person's new PIN, right after their birthday matched (VerifyAsync gave NeedsPin).
    /// I check the birthday again here, so a PIN can never be saved without it. The UPDATE only runs
    /// while no PIN is set and the birthday is still the one that was checked, so if someone else made
    /// a PIN a moment ago, or AMS changed the birthday, nothing is overwritten.
    public async Task<PinSave> CreatePinAsync(uint personnelId, DateOnly birthday, string pin)
    {
        if (AccountabilityPin.Problem(pin, birthday) is { } problem) throw new ArgumentException(problem, nameof(pin));
        var row = await ReadAsync(personnelId);
        if (row is null || !BirthdayHash.Verify(personnelId, birthday, row.BirthdayHash)) return PinSave.BirthdayChanged;
        if (row.PinHash is not null) return PinSave.AlreadySet;

        var hash = AccountabilityPin.Hash(personnelId, pin);
        await using var db = await dbFactory.CreateDbContextAsync();
        var saved = await db.Database.ExecuteSqlInterpolatedAsync($@"
            UPDATE personnel_birthdays SET pin_hash = {hash}, pin_set_at = {DateTime.UtcNow}
             WHERE personnel_id = {personnelId} AND pin_hash IS NULL AND birthday_hash = {row.BirthdayHash}");
        if (saved == 1)
        {
            log.LogInformation("My accountability PIN created by personnel {Id}", personnelId);
            return PinSave.Saved;
        }
        return (await ReadAsync(personnelId))?.PinHash is not null ? PinSave.AlreadySet : PinSave.BirthdayChanged;
    }

    private async Task<BirthdayResult> LockedOrNotSetAsync(uint personnelId)
    {
        var row = await ReadAsync(personnelId);
        return row is null ? new BirthdayResult(BirthdayCheck.NotSet)
                           : new BirthdayResult(BirthdayCheck.Locked, 0, row.LockedUntil);
    }

    // Pass for the PDF links

    public string IssuePass(uint personnelId) => _pass.Protect(personnelId.ToString(), PassLifetime);

    public uint? ReadPass(string? pass)
    {
        if (string.IsNullOrWhiteSpace(pass)) return null;
        try { return uint.TryParse(_pass.Unprotect(pass), out var id) ? id : null; }
        catch (System.Security.Cryptography.CryptographicException) { return null; }   // expired or edited
    }

    private async Task<BirthdayRow?> ReadAsync(uint personnelId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Database.SqlQuery<BirthdayRow>($@"
            SELECT birthday_hash AS BirthdayHash, pin_hash AS PinHash, failed_tries AS FailedTries, locked_until AS LockedUntil
              FROM personnel_birthdays WHERE personnel_id = {personnelId}").FirstOrDefaultAsync();
    }

    // The table is missing (update 019 not run) or has no PIN columns yet (update 021 not run)
    private static bool MissingSchema(Exception ex)
    {
        var message = ex.GetBaseException().Message;
        return (message.Contains("personnel_birthdays") && message.Contains("doesn't exist"))
            || message.Contains("Unknown column 'pin_hash'");
    }

    private sealed class BirthdayRow
    {
        public string BirthdayHash { get; set; } = "";
        public string? PinHash { get; set; }
        public int FailedTries { get; set; }
        public DateTime? LockedUntil { get; set; }
    }
}
