# Project Brief — Persistent Memory

> **Read me first.** This is the one-page memory for any new agent or contributor.
> For the full wording of the assignment see [`pre-assessment-requirements.md`](pre-assessment-requirements.md).
> For the gap analysis see [`design-coverage-analysis.md`](design-coverage-analysis.md).

---

## What

**Retail POS + ERP Integration Module** — a 48-hour pre-interview prototype for TEAM Group / Twelve Clothing Ltd.
Each retail outlet runs a POS that operates offline, records sales locally, and syncs to a central ERP when online.

## Who / When

| Field | Value |
|---|---|
| Company | TEAM Group |
| System | Retail ERP (Twelve Clothing Ltd.) |
| Role | Software Engineer (ERP) |
| Time box | 48 hours |
| Deliverable | GitHub repo + README / PDF |

## Stack (chosen in the design doc)

| Layer | Tech |
|---|---|
| Backend | ASP.NET Core **9** (C# 13) — *downgraded from 10 because the build machine only has .NET 9 SDK (9.0.302); functionally equivalent for this prototype* |
| ORM | Entity Framework Core **9** |
| Local DB | **SQLite** (`local.db`) |
| Central DB | SQLite (`central.db`) — in-process for prototype |
| Background jobs | `IHostedService` (`SyncBackgroundWorker`) |
| Frontend | Angular **21.2.x** (zoneless, standalone, Signals) |
| UI Kit | Angular Material 21 |
| API Docs | Built-in OpenAPI (.NET 9, `Microsoft.AspNetCore.OpenApi`) |

## The 8 Deliverables → Where They Live

All locations reference [`../RetailPOS_ERP_Application_Design.md`](../RetailPOS_ERP_Application_Design.md).

| # | Deliverable | Design Section |
|---|---|---|
| 1 | POS Sale Module (product, qty, price, barcode, GUID id, timestamp, SQLite) | §6.1, §6.4, §6.5, §7.3 |
| 2 | Inventory management + stock decrement | §5, §6.1, §6.4 |
| 3 | Sync mechanism `/sync-sales`, retry, mark Synced (+ queue bonus) | §6.4, §6.5, §6.6, §9 |
| 4 | Data consistency — idempotency + Pending/Synced/Failed | §6.1, §6.2, §10 |
| 5 | Basic API — products GET/POST, sales POST, sync POST | §6.5, §8 |
| 6 | Simple Angular UI — list, sale entry, sync button | §7.3, §7.4, §7.5 |
| 7 | Code quality — Controller/Service/Repository, error handling | §4, §6, §11 |
| 8 | README — run, stack, decisions, limitations, sync flow | §9, §12, §13, §14 |

## Known Deviations From the Brief (see coverage analysis for detail)

1. **Central ERP is in-process** — no HTTP receiver for `POST /sync-sales`; `SyncService` writes directly to `centralDb`.
2. **Per-record sync** — loop-based push rather than a single batched `POST` body.

Both are functionally equivalent for idempotency/dedup; either fix them with a small code delta or call them out in "Design Decisions".

## Working State (as of 2026-05-01)

- Design doc written: [`../RetailPOS_ERP_Application_Design.md`](../RetailPOS_ERP_Application_Design.md). The design targets .NET 10; the implementation uses .NET 9 — see the Stack table above.
- Backend scaffolded: [`../RetailPOS.API/`](../RetailPOS.API) — `net9.0`, controllers template, EF Core 9 + SQLite packages installed, listens on `http://localhost:5000`.
- Frontend scaffolded: [`../retail-pos-angular/`](../retail-pos-angular) — Angular **21.2.0** (zoneless, standalone, SCSS, routing, no SSR), dev server on `http://localhost:4200`.
- **Env caveat:** `C:\Program Files\nodejs\node.exe` is v18.20.8; Angular 21 needs ≥ v20. Upgrade before running `ng serve` / `npm start` from a plain terminal. See S1.4 notes.
- Context folder established: this folder

## Next Likely Steps

1. Decide Gap #1 / #2 strategy (doc-only vs code fix).
2. Scaffold `RetailPOS.API` (.NET 10) per §4 folder layout.
3. Scaffold `retail-pos-angular` (Angular 21) per §4 folder layout.
4. Implement models → contexts → repositories → services → controllers → worker.
5. Implement Angular core services → feature components → routing.
6. Write project README from §12 + §13 + §14 + §9.
