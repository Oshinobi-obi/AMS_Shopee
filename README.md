<p align="center">
  <img src="docs/banner.svg" width="100%" alt="e-SRS: supply requisitions for DepEd NCR offices">
</p>

<p align="center">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white">
  <img alt="Blazor Server" src="https://img.shields.io/badge/Blazor-Interactive%20Server-512BD4?logo=blazor&logoColor=white">
  <img alt="MySQL 8" src="https://img.shields.io/badge/MySQL-8.0-00007F?logo=mysql&logoColor=white">
  <img alt="EF Core 9" src="https://img.shields.io/badge/EF%20Core-9%20(Pomelo)-0B2FA8">
  <img alt="Bootstrap 5.3" src="https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap&logoColor=white">
  <img alt="Internal use" src="https://img.shields.io/badge/use-DepEd%20NCR%20internal-FDB515">
</p>

<p align="center">
  <b>Shop-style ordering portal for the offices of the DepEd NCR Regional Office.</b><br>
  Offices browse what the Asset Management Section (AMS) has in stock, request it within their APP-CSE,
  and follow every Requisition and Issue Slip (RIS, Appendix 63) until the items are issued.
</p>

<p align="center">
  <a href="https://assetshop.runasp.net">Live site</a> ·
  <a href="https://github.com/Oshinobi-obi/AMS_Storage_and_Report_System">e-PINS (admin side)</a> ·
  <a href="https://github.com/Oshinobi-obi/AMS_Finance_Ledger_and_Summary">e-LEDGER (Finance)</a> ·
  <a href="#getting-started">Run it locally</a>
</p>

---

## What offices can do

| | |
|---|---|
| **Browse the catalog** | Photos, prices, specifications, MFD and EXP dates, and colour-coded AMS stock: 🟢 in stock, 🟡 low, 🔴 out. Guests can browse; offices log in to request. |
| **Choose colors** | Items like ballpens and folders let you say how many of each color. The colors are written on the RIS. |
| **Stay within the APP-CSE** | Every item shows the office's *APP-CSE total · requested to date · remaining*. The system refuses anything over the balance, with a clear explanation. |
| **Cart → RIS in one view** | The cart fills in a live preview of the official **Appendix 63** slip: entity, division, office, items, purpose and signatories. |
| **Submit with confidence** | A confirmation shows the full summary first. Quantities are reserved from the APP-CSE while AMS reviews. |
| **Follow every request** | *Submitted → Approved → Print, sign and pick up → Issued*. Choose who will receive the items, print the complete slip for signing, or cancel while it's still pending. Copy a past requisition back into the cart in one click. |
| **Signed copy on file** | Once AMS issues the items, the **wet-signed RIS (PDF)** appears on the request for good. |
| **My APP-CSE** | The office's whole plan per quarter, with issued, pending and remaining, ready to print and check against the signed APP-CSE. |
| **Suggest a supply** | A light bulb button for items AMS doesn't carry yet, and a page that shows what AMS decided. |
| **My accountability** | RO personnel open the property under their name and their signed PAR, ICS and return slips, one by one or as a ZIP. Each person's birthday and own 6-digit PIN are asked first. |
| **Help and What's new** | Searchable answers to common questions, and a list of every update. |

**Also:** live updates with no refreshing, announcements from AMS, notification sounds, desktop notifications, light and dark mode, seasonal themes, a live Philippine-time clock, and layouts that work on phones from 320 px up to large monitors.

## Screenshots

<p align="center">
  <img src="docs/light-dark.gif" width="88%" alt="The catalog switching between light and dark mode">
</p>

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/cart-and-ris.png" alt="Cart with the live Appendix 63 RIS preview"><br><sub><b>Cart and RIS preview:</b> the slip fills in as you edit.</sub></td>
    <td width="50%"><img src="docs/screenshots/my-requisitions.png" alt="My requisitions list with statuses"><br><sub><b>My requisitions:</b> every RIS and where it is now.</sub></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/screenshots/my-app-cse.png" alt="The office's APP-CSE per quarter"><br><sub><b>My APP-CSE:</b> allocation, issued, pending and remaining.</sub></td>
    <td width="50%">
      <picture>
        <source media="(prefers-color-scheme: dark)" srcset="docs/screenshots/catalog-dark.png">
        <img src="docs/screenshots/catalog.png" alt="Supplies catalog">
      </picture><br><sub><b>Catalog:</b> follows your GitHub light/dark theme.</sub>
    </td>
  </tr>
</table>

<p align="center">
  <img src="docs/screenshots/phones.png" width="80%" alt="Catalog, My requisitions and cart on a 360 px phone"><br>
  <sub>The same pages on a 360 px phone.</sub>
</p>

<sub>Screenshots show sample data and made-up names.</sub>

## How a requisition moves

```mermaid
flowchart LR
    A["🛒 Office adds items<br/>(within its APP-CSE)"] --> B["📝 Submit RIS"]
    B -->|Pending approval| C{"AMS reviews<br/>in e-PINS"}
    C -->|"Reject, with a reason"| R["Office sees the reason<br/>and can resubmit"]
    C -->|"Approve: APP-CSE used,<br/>stock reserved"| D["🖨️ Office prints the RIS,<br/>signs, picks up the items"]
    D --> E["✍️ AMS signs, scans the slip,<br/>marks it Issued (stock deducted)"]
    E --> F["📄 Signed PDF saved for<br/>the office and AMS"]
```

The three websites share one MySQL database. A background watcher on each server notices status changes within about five seconds and updates every open page, with a sound for *approved*, *rejected* and *issued*.

## Tech stack

| Layer | Used |
|---|---|
| Web app | ASP.NET Core **.NET 10**, Blazor Web App (**Interactive Server**, SignalR) |
| Data | **MySQL 8.0.16+**, Entity Framework Core 9 with Pomelo, `IDbContextFactory` per operation |
| Sign-in | Cookie authentication, **bcrypt** (cost 12), antiforgery, per-IP rate limit, account lockout |
| UI | Bootstrap 5.3, Bootstrap Icons, custom DepEd NCR design system, no JavaScript framework |
| Files | Signed RIS PDFs and item photos stored **in the database**, so e-PINS and e-SRS can both read them |
| Hosting | IIS (MonsterASP.NET), HTTPS |

## Project structure

```text
AMS_Shopee/
├─ Components/
│  ├─ Account/        LoginForm (modal)
│  ├─ Accountability/ DocumentViewer
│  ├─ Catalog/        ItemCard, ItemDetail
│  ├─ Layout/         MainLayout, TopBar, AnnouncementBar, LiveNotifier, SignInResult, PasswordGuard
│  ├─ Pages/          Home (catalog), Cart, MyRequisitions, MyRequisition, MyAppCse, MyAccountability,
│  │                  MySuggestions, Help, WhatsNew, ChangePassword
│  ├─ Requisition/    RisDocument (Appendix 63 layout)
│  ├─ Shared/         Modals, PersonnelPicker, DatePicker, StockBadge, QuotaMeter, SeasonDecor, ThemeToggle, PhClock
│  └─ Suggestions/    Suggest-a-supply button and form
├─ Data/              AmsDbContext and entities
├─ Database/          SQL scripts for the three websites, 000 → 024 (run in order)
├─ Endpoints/         Sign-in and sign-out, signed RIS PDF, item photos, accountability documents
├─ Services/          Catalog, Requisition, Accountability, Live, Security and Ui
└─ wwwroot/           app.css, css/ (accountability, motion, ris, season), js/, sounds/, images/
```

## Getting started

### 1. Requirements
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* MySQL **8.0.16 or newer** (CHECK constraints are used)
* Visual Studio 2022+ or VS Code

### 2. Database
Create an empty database (e.g. `ams_stockwatch`), then run the scripts in **`Database/`** in order. They serve all three websites, and each one records itself in `schema_migrations`.

| Script | What it does |
|---|---|
| `000_base_schema` | **New databases only.** Users, offices, personnel, property tables, and a starter Super Admin |
| `001_requisition_portal` | Catalog, APP-CSE, cart, RIS, stock ledger, suggestions, offices. Run it only once |
| `002_sample_data` | *Optional, for testing only.* Sample items, APP-CSE and office logins |
| `003` → `006` | Default signatories, RIS header, signed RIS copies, item photos |
| `007` → `008` | Property register, announcements |
| `009` → `010` | Offices that match the APP-CSE workbook, perishable supplies (MFD and EXP) |
| `011` → `014` | SPLV and SPHV deliveries with end users, date signed and returns of property documents |
| `015` → `018` | RIS codes of the offices, LRPO on the ESSD APP-CSE, returned property, equipment types, delivery documents |
| `019` → `021` | Birthday check, item dates and colors, 6-digit PIN for *My accountability* |
| `022_finance_ledger` | Finance accounts and beginning balances for e-LEDGER |
| `023_signed_out_sessions` | Signing out really ends the session, on all three websites |
| `024_finance_ledger_edits` | The changes Finance saves on a ledger card |

Read the note at the top of a script before running it: most are safe to run again, `001` is not.

> [!TIP]
> On shared hosting (phpMyAdmin), select your database first and remove any `USE ams_stockwatch;` line before running a script.

### 3. Connection string (never in Git)
```bash
cd AMS_Shopee
dotnet user-secrets set "ConnectionStrings:Default" "server=localhost;port=3306;database=ams_stockwatch;user=YOUR_USER;password=YOUR_PASSWORD;"
```

### 4. Run
```bash
dotnet run
```
The site opens on http://localhost:5203. Office accounts are created by AMS in **e-PINS → Accounts**. Each one must choose its own password at its first sign-in.

## Configuration

| Setting | Where | Purpose |
|---|---|---|
| `ConnectionStrings:Default` | User Secrets (dev) / `ConnectionStrings__Default` environment variable (server) | MySQL connection. Never in a file |
| `https_port` | `appsettings.Production.json` | Redirects `http://` visitors to HTTPS (usually `443`) |
| `Auth:AllowHttpCookies` | `appsettings.Production.json` | **Temporary** switch for a server without SSL. Keep it off |
| `StockWatch:BaseUrl` and `Integration:Key` | `appsettings.json` / server settings | Where *My accountability* gets a property document that is stored on e-PINS. The key is the same on both sites and never in Git |
| Entity Name, Fund Cluster, signatories, seasonal theme, APP-CSE switch | e-PINS → **Settings** | Printed on every RIS, or used by the whole site |

`appsettings.Production.json`, `App_Data/`, logs and database dumps are excluded by `.gitignore`.

## Deployment (MonsterASP.NET)
1. Run the new database scripts on the hosted database **before** publishing.
2. In the control panel, add the environment variable `ConnectionStrings__Default` with the hosted connection string.
3. Create `appsettings.Production.json` with `"https_port": 443`.
4. Publish with the site's Web Deploy profile, turn on **SSL / Force HTTPS** in the control panel, then restart the site.

## Security at a glance
* Every SQL statement is parameterized (EF Core, `ExecuteSqlInterpolated`), so text typed into the site can't change a query.
* Passwords are stored with bcrypt; 5 wrong tries lock an account for 15 minutes; at most 40 sign-in attempts per IP every 5 minutes.
* Sessions are re-checked every 5 minutes: deactivated accounts and changed passwords are signed out. Signing out really ends the session.
* Offices can only open their own requisitions and PDFs. *My accountability* asks for the person's birthday and PIN, and locks for 15 minutes after 5 wrong tries.
* HTTPS-only cookies and a strict Content Security Policy.

## Related
* **[e-PINS](https://github.com/Oshinobi-obi/AMS_Storage_and_Report_System)**, the admin side: approvals, inventory, catalog, property records, APP-CSE upload, reports.
* **[e-LEDGER](https://github.com/Oshinobi-obi/AMS_Finance_Ledger_and_Summary)**, the Finance site: Supplies Ledger Cards and yearly summaries from the same stock records.

---

<p align="center">
  <sub>Built for the <b>Asset Management Section, DepEd NCR</b> by <a href="https://github.com/Oshinobi-obi">Oshinobi</a>. For internal use of the Regional Office.</sub>
</p>
