# e-SRS (AMS_Shopee)

The office portal for supply requisitions (catalog, cart, RIS, My accountability): .NET 10 Blazor Web App (Interactive Server), EF Core 9 with Pomelo, MySQL 8, Bootstrap 5.3. It shares one database with e-PINS (AMS admin site, `../AMS_Storage_and_Report_System`) and e-LEDGER (Finance, `../AMS_Finance_Ledger_&_Summary`).

## Default behaviour (every session, from the first reply)

1. **Plan first.** Before doing any task, post a short plan: the goal, the files to touch, the steps, and how the result will be checked. Then carry it out. Wait for a yes first only when the plan deletes data, changes the database, commits, pushes or publishes, or when the user must choose between options.
2. **Caveman on, level `full`.** Follow `.claude/skills/caveman/SKILL.md` (same copy in `.agents/skills/`) for chat replies: short fragments, no filler. `caveman lite`, `caveman ultra` and `caveman off` switch it.
   - Chat replies only. Code, code comments, text shown on the website, SQL, commit messages and documents stay in normal sentences.
   - Never drop `not`, `never` or `no`. Use full sentences for data-loss or security warnings and for steps the user must do by hand.
3. **Structured prompt reminder.** When a request is long, has several asks or contradicts itself, sort it into Goal, Deliverable, Context, Constraints and Done when before starting. Then add one line: "Tip: `.claude/prompts/write-structured-prompt.md` has a template for this." Don't add it to short, clear requests.
4. **Less code.** Use the `write-less-code` skill when writing or changing code.

## Commands (from the repository root)

- **Build**: `dotnet build AMS_Shopee.slnx` (must end with 0 warnings, 0 errors)
- **Run**: `dotnet run --project AMS_Shopee` (http://localhost:5203, needs the `ConnectionStrings:Default` user secret)
- **Package check**: `dotnet list AMS_Shopee package --vulnerable --include-transitive`
- **Test and lint**: none set up. Check changes by building, then opening the page in light mode, dark mode and phone width.

## Code Style

Services check the signed-in user first, return `OpResult` with a message a non-technical user understands, and open one `DbContext` per operation. Comments say why, in plain English.

// Service pattern (Services/Requisition/RequisitionService.cs):
```csharp
public async Task<OpResult> SetReceiverAsync(CurrentUser u, uint risId, uint? personnelId, CancellationToken ct = default)
{
    if (!u.IsOffice) return new(false, "Only office accounts can do this.");
    await using var db = await dbFactory.CreateDbContextAsync(ct);
    var ris = await db.RisTransactions.FirstOrDefaultAsync(r => r.RisId == risId && r.OfficeId == u.OfficeId, ct);
    if (ris is null) return new(false, "Requisition not found.");
    if (ris.Status is not (Pending or Approved))
        return new(false, $"{ris.RisNo} is already {Friendly(ris.Status)}, so the receiver can't be changed here.");
    if (personnelId is uint pid && !await db.RoPersonnel.AnyAsync(p => p.PersonnelId == pid && p.OfficeId == u.OfficeId, ct))
        return new(false, "Choose someone from your own office.");

    ris.ReceivedByPersonnelId = personnelId;
    await db.SaveChangesAsync(ct);
    return new(true, "Saved. This name will be printed under Received by.", RisId: risId);
}
```

- Every query for an office's data filters by `u.OfficeId`, so one office never sees another's records.
- Philippine time comes from `PhZone.Manila` with the injected clock (`NowPh` in `RequisitionService.cs`), never `DateTime.Now`.
- Raw SQL only through `ExecuteSqlInterpolatedAsync` or `SqlQuery` with `$"..."`, so values become parameters.
- Submitting or cancelling a requisition runs in a transaction with `SELECT ... FOR UPDATE`. Keep the locks in `RequisitionService.cs`.

## Architecture Constraints

- `Components/Pages/` -> routed pages; `Components/Shared/` -> reusable parts, with `Modals/` for confirmations and results
- `Components/Layout/` -> page frame, sign-in notices, live updates
- `Endpoints/` -> sign-in, sign-out and file downloads (plain HTTP, outside Blazor)
- `Services/` -> business rules, grouped by Catalog, Requisition, Accountability, Live, Security and Ui
- `Database/` -> the numbered SQL scripts for all three sites
- `wwwroot/app.css` -> main styles. Dark mode is `html[data-theme="dark"]`.

New database work goes in a service. Only ChangePassword still queries the database itself.

- **Database changes**: add the next numbered script in `AMS_Shopee/Database/`, safe to run twice, ending with its `schema_migrations` row. Never edit a script that is already published. Then update the mapping in every site that uses the table. No EF migrations.
- **Copied files**: `SecurityHeaders`, `PasswordRules`, `SignedOutSessions` and `js/address.js` exist in all three sites, `ItemColors` and `BirthdayHash` also in e-PINS. A change to one copy needs the same change in the others. Only `PasswordRules` differs a little: the longer minimum is for Super Admin and Finance accounts.
- **Content Security Policy**: no inline `<script>`, no `onclick="..."`, no CDN links. Put JavaScript in `wwwroot/js/`.

## Boundaries

- Forbidden: printing, copying or committing secrets. The connection string lives only in user secrets (this PC) and in the `ConnectionStrings__Default` environment variable of each website (server). Never put it in `appsettings.Production.json`.
- Forbidden: connecting to or changing the production database. Give the user the script to run.
- Forbidden: editing `bin/`, `obj/` and `wwwroot/lib/` (Bootstrap and icons, served locally).
- Forbidden: opening or committing files in `App_Data/`.
- This repository is public. No real names of personnel, passwords or security findings in code, docs or commits.
- Scope: edit only what the task needs. Report other problems instead of fixing them.

## Git Workflow

Work is on `master`. Commit or push only when the user asks. Message style: `e-SRS: short summary`, then a bullet per change.
