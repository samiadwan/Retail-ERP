# Design Coverage Analysis

> **Inputs**
> - Source of truth (requirements): [`pre-assessment-requirements.md`](pre-assessment-requirements.md)
> - Solution design: [`../RetailPOS_ERP_Application_Design.md`](../RetailPOS_ERP_Application_Design.md)
>
> **Verdict:** Design covers ~95% of the brief. Two minor gaps remain — both in the sync transport layer.
> All gaps are documentation-only at this stage; no code exists yet.

---

## Requirement → Design Mapping

Legend: `Covered` (fully addressed) · `Partial` (addressed but simplified) · `Gap` (not addressed).

### Task 1 — POS Sale Module (Mandatory)

| Requirement | Design Reference | Status |
|---|---|---|
| Create Sale with Product, Quantity, Price, Barcode | `CreateSaleDto` (§6.1), `SaleService.CreateAsync` (§6.4), `SalesController.Create` (§6.5), Angular `PosComponent` (§7.3) | Covered |
| Unique Sale ID | `Sale.Id = Guid.NewGuid()` client/API-generated (§6.1) — used as idempotency key | Covered |
| Timestamp | `Sale.Timestamp = DateTime.UtcNow` (§6.1) | Covered |
| Store in local DB (SQLite / Local JSON) | `LocalDbContext` on SQLite `local.db` (§6.2, §12) | Covered |

### Task 2 — Inventory Management (Basic)

| Requirement | Design Reference | Status |
|---|---|---|
| Product list with ID, Name, Stock | `Product` model (§6.1) has `Id`, `Name`, `StockQuantity` (+ `Barcode`, `Price`, `CreatedAt`) | Covered |
| Reduce stock on sale | `SaleService.CreateAsync` decrements `product.StockQuantity` before saving sale (§6.4) with stock-guard | Covered |

### Task 3 — Sync Mechanism (Most Important Part)

| Requirement | Design Reference | Status |
|---|---|---|
| API `/sync-sales` | `SyncController` exposes `POST /api/sync/sync-sales` (§6.5) | Covered (path differs slightly: `/api/sync/sync-sales` vs brief's `/sync-sales`) |
| Send unsynced sales to server | `SyncService.SyncPendingAsync` queries `SyncStatus = Pending` (§6.4) | **Partial — see Gap #2 (per-record, not batch)** |
| Server saves data | `CentralDbContext.SyncedSales` insert in `PushToCentralAsync` (§6.4) | **Partial — see Gap #1 (in-process, not HTTP)** |
| Prevent duplicates | `UNIQUE` index on `SyncedSale.Id` + `AnyAsync(s => s.Id == sale.Id)` existence check (§6.2, §6.4) | Covered |
| Retry if sync fails | `SyncAttempts` counter, status reverts to `Pending` up to 3 attempts, `SyncBackgroundWorker` retries every 60s (§6.4, §6.6) | Covered |
| Mark records as "Synced" | `SyncStatus = Synced` written after successful push (§6.4) | Covered |
| **Bonus:** Queue-based approach | `SyncBackgroundWorker : BackgroundService` (`IHostedService`) (§6.6) | Covered (in-process queue) |

### Task 4 — Data Consistency

| Requirement | Design Reference | Status |
|---|---|---|
| Idempotency — no duplicate inserts | GUID `SaleId` reused across retries + existence check + UNIQUE constraint (§6.2, §9 "Idempotency Guarantee") | Covered |
| Status field Pending / Synced / Failed | `SyncStatus` enum with three values (§6.1) persisted via `HasConversion<int>()` (§6.2) | Covered |

### Task 5 — Basic API

| Requirement | Design Reference | Status |
|---|---|---|
| Create product | `POST /api/products` (§6.5, §8) | Covered |
| Get products | `GET /api/products` (§6.5, §8) | Covered |
| Create sale | `POST /api/sales` (§6.5, §8) | Covered |
| Sync sales | `POST /api/sync/sync-sales` (§6.5, §8) — also `GET /api/sync/status` for dashboard | Covered |

### Task 6 — Simple UI (Optional, Angular preferred)

| Requirement | Design Reference | Status |
|---|---|---|
| Product list | `InventoryComponent` with MatTable (§7.4) | Covered |
| Sale entry screen | `PosComponent` with barcode + quantity + total (§7.3) | Covered |
| Sync button | `SyncComponent` with `triggerSync()` + progress spinner (§7.5) | Covered |
| Angular preferred | Angular 21 (zoneless, standalone, Signals) — §2, §7 | Covered |

### Task 7 — Code Quality & Structure

| Requirement | Design Reference | Status |
|---|---|---|
| Proper folder structure | Backend + frontend trees in §4 | Covered |
| Controller / Service / Repository separation | `Controllers/`, `Services/` (+ `Interfaces/`), `Repositories/` (+ `Interfaces/`) — §4, §6.3, §6.4, §6.5 | Covered |
| Clean code | DI, DTOs, record types, async/await throughout | Covered |
| Error handling | Backend: try/catch → 404/400 (§6.5, §11). Frontend: MatSnackBar + loading signals (§11) | Covered |

### Task 8 — Documentation (Mandatory)

| Requirement | Design Reference | Status |
|---|---|---|
| How to run the project | §12 "Setup & Run Instructions" (prereqs, backend, seed, frontend, usage) | Covered |
| Tech stack used | §2 "Tech Stack" table + dependency lists | Covered |
| Design decisions | §13 "Design Decisions" (SQLite, EF Core, GUID, IHostedService, Signals, zoneless) | Covered |
| Limitations | §14 "Known Limitations" (auth, multi-outlet, offline mode, concurrency, pagination, tests, …) | Covered |
| How sync works | §9 "Sync Mechanism — Detailed Flow" + §10 "Data Consistency Strategy" | Covered |

---

## Gaps

### Gap #1 — Central ERP is in-process (no HTTP receiver)

**Observation.** The brief says "Simulate: Local POS → Central ERP Sync" and "Create API: `/sync-sales`", and the design's own architecture diagram (§3) draws a separate `CENTRAL ERP SERVER` receiving `POST /sync-sales`. The implementation, however, bundles both DBs into a single ASP.NET process and `SyncService.PushToCentralAsync` writes directly to `centralDb` via EF Core rather than calling a receiver controller over HTTP.

Relevant snippet from the design:

```761:781:RetailPOS_ERP_Application_Design.md
    private async Task PushToCentralAsync(Sale sale)
    {
        // Check if already synced (idempotency guard)
        var exists = await centralDb.SyncedSales.AnyAsync(s => s.Id == sale.Id);
        if (exists) return;

        centralDb.SyncedSales.Add(new SyncedSale
        {
            Id             = sale.Id,
            ProductId      = sale.ProductId,
            ProductName    = sale.ProductName,
            Barcode        = sale.Barcode,
            Quantity       = sale.Quantity,
            UnitPrice      = sale.UnitPrice,
            TotalPrice     = sale.TotalPrice,
            SaleTimestamp  = sale.Timestamp,
            ReceivedAt     = DateTime.UtcNow
        });

        await centralDb.SaveChangesAsync();
    }
```

**Impact.** Idempotency + dedup are still correctly demonstrated, so the requirement is functionally satisfied. But a literal reading of the brief expects the central server to be reachable at an HTTP endpoint so a reviewer can `curl` it independently.

**Remediation options.**
- **(a) Document-only fix:** add a note under §13 "Design Decisions" — e.g. "Central ERP co-located in the same process for prototype simplicity; swapping in `HttpClient` + a separate project is a one-file change."
- **(b) Code fix:** introduce a `CentralSyncController` with `POST /api/central/sync-sales` that accepts `IEnumerable<SyncSaleDto>`, and rewrite `PushToCentralAsync` to call it via `HttpClient`. Base URL configurable in `appsettings.json`.

### Gap #2 — Sync is per-record, not batch

**Observation.** `SyncService.SyncPendingAsync` iterates pending sales and pushes each one in its own operation:

```714:744:RetailPOS_ERP_Application_Design.md
    public async Task<(int synced, int failed)> SyncPendingAsync()
    {
        var pending = (await saleRepo.GetPendingAsync()).ToList();
        if (!pending.Any()) return (0, 0);

        int synced = 0, failed = 0;

        foreach (var sale in pending)
        {
            sale.SyncAttempts++;
            sale.LastSyncAttemptAt = DateTime.UtcNow;

            try
            {
                await PushToCentralAsync(sale);
                sale.SyncStatus = SyncStatus.Synced;
                synced++;
            }
            ...
        }

        await saleRepo.UpdateRangeAsync(pending);
        return (synced, failed);
    }
```

**Impact.** The brief's wording "Send unsynced sales to server" is plural, implying a single batch `POST` body. The current shape means N calls instead of 1, which is chatty over a real network and makes partial-failure semantics more subtle.

**Remediation options.**
- **(a) Document-only fix:** note under §13 that per-record push keeps per-sale retry semantics simple and the central endpoint is still idempotent.
- **(b) Code fix:** change `SyncSaleDto` to `IEnumerable<SyncSaleDto>` in the receiver and have `SyncService` batch-push in one call; keep the idempotency check server-side (`INSERT OR IGNORE` / `AnyAsync`).

---

## Summary

| Task | Status |
|---|---|
| 1 — POS Sale | Covered |
| 2 — Inventory | Covered |
| 3 — Sync Mechanism | Covered (transport-layer Gaps #1 & #2) |
| 4 — Data Consistency | Covered |
| 5 — Basic API | Covered |
| 6 — Simple UI | Covered |
| 7 — Code Quality | Covered |
| 8 — Documentation | Covered |
| Bonus — Queue-based | Covered |

**Recommendation.** Proceed to implementation against the design doc. Gaps #1 and #2 can be closed either with a one-paragraph note in "Design Decisions" or with the small code deltas described above — decide before scaffolding `SyncService`.
