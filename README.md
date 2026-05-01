# Retail POS + ERP (Twelve Clothing Ltd. prototype)

Pre-assessment prototype: an outlet **POS** records sales in a **local SQLite** database, shows **inventory**, and **syncs** successfully committed sales to a **central SQLite** store (simulating the ERP). An **Angular** SPA talks to the ASP.NET Core API.

---

## How to run the project

### Prerequisites

- **.NET SDK 9** (e.g. 9.0.302 or newer) — `dotnet --version`
- **Node.js** — Angular CLI 21 supports **`^20.19.0`**, **`^22.12.0`**, or **`>=24.0.0`** only. Use **Node 22 LTS** or a current **Node 20.19+** install.
  - **Do not use Node 21** (or other odd/unlisted versions): you may see `ERR_REQUIRE_ESM` loading `yargs/helpers/helpers.mjs` when running `ng serve`.
  - This repo includes **`retail-pos-angular/.nvmrc`** (`22`) for `nvm use` / `fnm use`.
  - If you still see ESM errors after switching Node, remove **`NODE_OPTIONS`** if it contains experimental flags (e.g. `no-experimental-require-module`), then open a new terminal.

### 1. API (backend)

```bash
cd RetailPOS.API
dotnet restore
dotnet run
```

- Default URL: **http://localhost:5000** (see `Properties/launchSettings.json`).
- Health check: `GET http://localhost:5000/` → `{ "service", "status" }`.
- OpenAPI (Development): `GET http://localhost:5000/openapi/v1.json`.
- SQLite files are created next to the API project on first run: **`local.db`** (outlet), **`central.db`** (ERP simulation).

### 2. Angular (frontend)

```bash
cd retail-pos-angular
npm install
npm start
```

- Dev server: **http://localhost:4200**.
- The app expects the API at **`http://localhost:5000/api`** (see `src/app/core/api.config.ts`). Run the API **before** or **alongside** the SPA.

### 3. Integration tests (optional)

```bash
dotnet test RetailPOS.API.IntegrationTests/RetailPOS.API.IntegrationTests.csproj
```

Covers sale flow, sync, idempotency, and offline/retry scenarios.

### Typical demo flow

1. Start **RetailPOS.API**, then **retail-pos-angular**.
2. With **`ASPNETCORE_ENVIRONMENT=Development`** (default from `launchSettings.json`), the API seeds **demo products** once if `Products` is empty (`DemoSeed:Enabled` in `appsettings.Development.json`).
3. Open **http://localhost:4200** (or whatever port `ng serve` prints) — default route is **POS**.
4. Try barcodes **`EAN-JEANS-001`**, **`EAN-SHIRT-002`**, **`EAN-POLO-003`**, **`DEMO-TOTE-99`** on the POS screen, then check **Inventory** and **Sync**.

To **re-run the seed** from scratch, stop the API, delete **`RetailPOS.API/local.db`** (and optionally `central.db`), start the API again.

**Configuration:** `DemoSeed:Enabled` is **false** in base `appsettings.json` and **true** in `appsettings.Development.json`. Integration tests force it **off**.

---

## Tech stack used

| Area | Technology |
|------|------------|
| Backend | ASP.NET Core **9.0** (C#), minimal hosting + controllers |
| ORM | Entity Framework Core **9**, SQLite provider |
| Local data | **SQLite** `local.db` — products, sales |
| Central (simulated ERP) | **SQLite** `central.db` — `SyncedSales` |
| API docs | `Microsoft.AspNetCore.OpenApi` (OpenAPI 3) |
| Background processing | `BackgroundService` — **sync worker** (configurable interval, default **60s**) |
| Frontend | **Angular 21** — standalone components, **zoneless** change detection, **Signals** |
| UI | **Angular Material 21** |
| HTTP | `HttpClient`, RxJS |
| Tests | **xUnit** + `WebApplicationFactory` (`RetailPOS.API.IntegrationTests`) |

---

## Design decisions

1. **Layering** — Controllers → services → repositories → EF `DbContext`s. Controllers stay thin; business rules live in services.

2. **Two databases** — **`local.db`** holds outlet truth (sales + stock updates). **`central.db`** holds **`SyncedSales`** only, keyed by the same **sale `Id`** as locally, for idempotent pushes.

3. **Central ERP is in-process (prototype)** — Sync does **not** call a separate HTTP ERP service; `SyncService` writes to `CentralDbContext` in the same process. This matches the assignment’s behaviour (dedupe, statuses) while avoiding extra services. Called out explicitly in **`context/project-brief.md`** as Gap #1.

4. **Per-sale push** — The sync loop processes **pending** sales one by one (not one giant batch JSON). Easier to reason about for retries and logging; idempotency is per sale `Id` (Gap #2 in the brief).

5. **Sale `Id` as idempotency key** — `Sale.Id` (GUID) is generated once and reused on every retry; `SyncedSale.Id` is unique in `central.db`, so duplicate pushes are harmless.

6. **`ICentralDatabaseGuard`** — Production uses a no-op guard; **integration tests** substitute a throwing guard to simulate central outage without mocking the entire host.

7. **JSON enums as strings** — Sale `syncStatus` serializes as `"Pending"` / `"Synced"` / `"Failed"` for the Angular models.

8. **CORS** — Policy **`Angular`** allows **`http://localhost:4200`** for browser calls and OpenAPI fetches from the dev server.

9. **`.NET 9` instead of `.NET 10`** — SDK availability on the build machine; behaviour is equivalent for this scope (documented in `context/project-brief.md`).

---

## Limitations

- **No authentication or authorization** — every endpoint is open; not production-safe.
- **Single outlet** — no multi-store routing or tenancy.
- **Central ERP is not a real network service** — there is no separate ERP HTTP API; `central.db` is a stand-in.
- **Not true offline in the browser** — data is local on the server’s SQLite file; the Angular app still assumes a reachable API (no service worker / PWA offline queue).
- **SQLite only** — no SQL Server/PostgreSQL; no migrations in the loop (`EnsureCreated` for prototype speed).
- **Angular unit/E2E** — API integration tests exist; full browser E2E (Playwright, etc.) is not part of the repo.
- **Retry UX** — **`POST /api/sync/retry-failed`** is implemented on the API; the SPA may not expose a dedicated button (can be called via REST).

---

## How sync works

### States

Each sale has **`SyncStatus`**: **Pending** → (success) **Synced**, or after repeated failures **Failed**. **`SyncAttempts`** counts how many times a sync **pass** touched the sale (incremented before each push attempt).

### Push rules

1. **`SyncPendingAsync`** loads all **Pending** sales.
2. For each sale it **increments `SyncAttempts`**, then calls **`PushToCentralAsync`**:
   - Runs **`ICentralDatabaseGuard`** (production: no-op).
   - If a row with the same **`Id`** already exists in **`SyncedSales`**, the push returns without error (idempotent skip).
   - Otherwise inserts a **`SyncedSale`** and **`SaveChanges`** to `central.db`.
3. On success the sale is marked **Synced**. On exception the sale stays **Pending** until **`SyncAttempts >= 3`**, then becomes **Failed**.

### Triggers

- **Manual** — `POST /api/sync/sync-sales` (and alias `POST /sync-sales`) runs **`SyncPendingAsync`** once.
- **Background** — **`SyncBackgroundWorker`** wakes every **`SyncWorker:IntervalSeconds`** (default **60**) and runs the same sync logic inside a scoped **`ISyncService`**.

### Status API

- **`GET /api/sync/status`** returns all sales with string status, totals, and **`SyncAttempts`** (what the **Sync** dashboard shows).

### Retry after failure

- **`POST /api/sync/retry-failed`** calls **`RetryFailedAsync`**: selects **`Failed`** sales, resets them to **Pending** with **`SyncAttempts = 0`**, then runs **`SyncPendingAsync`** again. Use this after central is “available” again (or after removing a test guard).

### Idempotency

- Calling **`POST /api/sync/sync-sales`** when nothing is pending returns **`synced: 0`**, **`failed: 0`**.
- Re-pushing an already-synced sale does not duplicate **`SyncedSales`** because **`Id`** is unique.

---

## Repository layout

| Path | Purpose |
|------|---------|
| `RetailPOS.API/` | Web API, EF contexts, services, workers |
| `RetailPOS.API.IntegrationTests/` | xUnit integration tests |
| `retail-pos-angular/` | Angular SPA (POS, Inventory, Sync) |
| `context/` | Backlog, brief, requirements traceability |

---

## Further reading

- Full architecture and domain rules: **`RetailPOS_ERP_Application_Design.md`**
- Pre-assessment alignment and gaps: **`context/project-brief.md`**, **`context/execution-stories.md`**
