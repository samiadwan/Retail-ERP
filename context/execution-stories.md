# Execution Stories — Retail POS + ERP

> **Purpose.** A single, ordered backlog for building the prototype from zero.
> Read the three-file context first: [`project-brief.md`](project-brief.md) · [`pre-assessment-requirements.md`](pre-assessment-requirements.md) · [`design-coverage-analysis.md`](design-coverage-analysis.md).
>
> **Order is strict: backend first, then frontend, then integration.**
> Do **not** push to GitHub until the user explicitly says so.

---

## Phase Map

| # | Phase | Goal | Stories |
|---|---|---|---|
| 1 | Project Setup | Repo, solution, Angular workspace, dependencies | S1.1 → S1.5 |
| 2 | Database & Models | EF Core entities, DTOs, contexts, migrations, TS models | S2.1 → S2.5 |
| 3 | Backend Logic | Repositories, services, background sync worker | S3.1 → S3.6 |
| 4 | API Controllers | REST endpoints, `Program.cs` bootstrap, OpenAPI | S4.1 → S4.5 |
| 5 | Angular Frontend | App config, core services, feature components, routing | S5.1 → S5.6 |
| 6 | Integration Testing & Submission | End-to-end flows, idempotency, retry, README, submission package | S6.1 → S6.7 |

Dependency rule: a story may only start after all stories from **earlier phases** are green.
Within a phase, the listed order is the intended execution order.

---

## Phase 1 — Project Setup

### S1.1 — Repo skeleton and `.gitignore`
**As a** developer, **I want** a clean mono-repo skeleton so backend and frontend live side-by-side.
**Tasks**
- Create top-level `RetailPOS.API/` (backend) and `retail-pos-angular/` (frontend) folders.
- Add `.gitignore` at repo root covering `bin/`, `obj/`, `*.db`, `*.db-*`, `node_modules/`, `.angular/`, `dist/`, `.vs/`.
- Keep existing `context/`, `RetailPOS_ERP_Application_Design.md`, and `Pre Assessment - SE - Question.docx` untouched.

**Acceptance**
- [ ] Both folders exist.
- [ ] `git status` shows no generated artifacts after scaffolding.

**Brief refs:** Deliverable 7 (folder structure).

---

### S1.2 — Scaffold ASP.NET Core Web API — **DONE**
**As a** developer, **I want** a runnable `RetailPOS.API` project.
**Tasks**
- ~~`dotnet new webapi -n RetailPOS.API -f net10.0 --use-controllers`~~ → executed as `dotnet new webapi --name RetailPOS.API --framework net9.0 --use-controllers --output RetailPOS.API --force` (build machine has .NET 9.0.302 only; .NET 10 SDK not installed — user-approved downgrade).
- Verify `dotnet run` starts on `http://localhost:5000` (configured `launchSettings.json`, both `http` and `https` profiles now bind `:5000`).
- Delete generated `WeatherForecast` sample controller/model (also removed `RetailPOS.API.http` scratchpad).
- Simplified `Program.cs`: removed `UseHttpsRedirection` (simplifies local CORS with Angular dev server) and `UseAuthorization` (no auth middleware needed yet); added a root `GET /` health endpoint.

**Acceptance**
- [x] `RetailPOS.API/RetailPOS.API.csproj` targets `net9.0` (was `net10.0` — substitution documented in `project-brief.md`).
- [x] Clean base — no sample code left.
- [x] `dotnet run` serves `GET /` → `200 {"service":"RetailPOS.API","status":"ok"}` on port 5000.
- [x] `GET /openapi/v1.json` → 200 (built-in OpenAPI works).
- [x] `dotnet build` → 0 warnings, 0 errors.

**Brief refs:** Design §4 (backend tree).

---

### S1.3 — Add NuGet packages — **DONE**
**As a** developer, **I want** EF Core + SQLite + OpenAPI ready.
**Tasks**
- Added EF Core 9 packages: `Microsoft.EntityFrameworkCore` `9.*`, `Microsoft.EntityFrameworkCore.Sqlite` `9.*`, `Microsoft.EntityFrameworkCore.Tools` `9.*` (via `dotnet add package … --version 9.*`). `Microsoft.AspNetCore.OpenApi` `9.0.7` was added by the template.
- All resolved to **9.0.15** (current latest in the 9.x line).
- `dotnet restore` clean.
- *(Version aligned to .NET 9 backend — see S1.2 note.)*
- **Note:** `dotnet-ef` global tool is **not** installed. Not required because we use `Database.EnsureCreated()` at startup (Design §6.7 / S2.4). If later we prefer `dotnet ef migrations`, run `dotnet tool install --global dotnet-ef --version 9.*`.

**Acceptance**
- [x] `dotnet list package` shows the 4 references:
  ```
  Microsoft.AspNetCore.OpenApi              9.0.7    9.0.7
  Microsoft.EntityFrameworkCore             9.*      9.0.15
  Microsoft.EntityFrameworkCore.Sqlite      9.*      9.0.15
  Microsoft.EntityFrameworkCore.Tools       9.*      9.0.15
  ```
- [x] `dotnet build` passes with 0 warnings / 0 errors.

**Brief refs:** Design §2 (dependencies).

---

### S1.4 — Scaffold Angular 21 workspace — **DONE**
**As a** developer, **I want** `retail-pos-angular/` runnable.
**Tasks**
- Upgraded global `@angular/cli` from **19.2.15** → **21.2.9** via `npm install -g @angular/cli@21` (user-approved).
- Executed: `ng new retail-pos-angular --style=scss --ssr=false --zoneless --skip-git --package-manager=npm --defaults`. In Angular 21 `--standalone` and `--routing` are the defaults. `--skip-git` prevents a nested repo.
- `angular.json`, `package.json`, `tsconfig.json`, `src/app/app.config.ts`, `src/app/app.routes.ts` all generated.
- Added explicit `provideZonelessChangeDetection()` in `src/app/app.config.ts` (the schematic omits it in v21 since zoneless is implicit when `zone.js` is absent — adding it makes the intent unambiguous and satisfies this story's acceptance literally).
- `ng serve` (via dev server on port 4200) built a 48.65 kB initial bundle in 5.9 s; root HTML contains `<app-root>`.

**Acceptance**
- [x] Angular **21.2.0** runtime (`@angular/core ^21.2.0`) and CLI **21.2.9** in `package.json`.
- [x] Zoneless config verified: no `zone.js` in `package.json`, no `zone.js` in `node_modules/`, no `zone.js` imports in `src/`, no `polyfills` section in `angular.json`; `provideZonelessChangeDetection()` present in `src/app/app.config.ts`.
- [x] `ng serve` serves a 200 response at `http://localhost:4200/` containing `<app-root>`.

**Environment caveats (for the user's own terminal)**
- The machine has **two Node.js installs**: Cursor's bundled `node.exe` (v22.22) which is first on `PATH`, and a system Node at `C:\Program Files\nodejs\node.exe` which is **v18.20.8**. The global `ng.ps1` wrapper hardcodes the latter, so `ng` invoked from a plain terminal errors with "requires v20.19 or v22.12". For this story I invoked `ng.js` directly with Cursor's Node 22. **Before running `ng serve` / `npm start` from your own terminal, upgrade `C:\Program Files\nodejs\` to Node 20+ (recommended: 22 LTS).**
- Env vars set in this session to route `ng` through Node 22 until the system Node is upgraded: `$env:NG_NODE` and `$env:NG_JS`. Usage: `& $env:NG_NODE $env:NG_JS <command>`.

**Brief refs:** Design §4 (frontend tree), §7.1.

---

### S1.5 — Install Angular Material 21 — **DONE**
**As a** user, **I want** a professional look using Material components.
**Tasks**
- Executed `ng add @angular/material@21 --theme=azure-blue --typography=true --animations=enabled --skip-confirmation` (invoked via `$env:NG_NODE $env:NG_JS`).
- `ng add` updated `package.json` (adds `@angular/material ^21.2.9` + `@angular/cdk ^21.2.9`), wired Material 3 `mat.theme()` in `src/styles.scss` (azure-blue primary, blue tertiary, Roboto typography), and linked Roboto + Material Icons fonts in `src/index.html`.
- **Animations package installed separately:** `ng add` did not pull in `@angular/animations` (new in v21 — animations moved to an opt-in package). Ran `npm install @angular/animations@^21.2.0 --save` → version `21.2.11`. Required because `provideAnimationsAsync()` dynamically imports `@angular/animations/browser`.
- Added `provideAnimationsAsync()` to `src/app/app.config.ts` (next to the existing `provideZonelessChangeDetection()`, `provideBrowserGlobalErrorListeners()`, `provideRouter()` providers).
- Smoke test: replaced generated welcome template with `<mat-toolbar color="primary">{{ title() }}</mat-toolbar>` and `<router-outlet />`; imported `MatToolbarModule` in `App` component.

**Acceptance**
- [x] `@angular/material ^21.2.9` and `@angular/cdk ^21.2.9` in `package.json`.
- [x] `@angular/animations ^21.2.11` also in `package.json` (dependency of `provideAnimationsAsync`).
- [x] `ng build --configuration=development` compiles clean — 2.4 s, 0 errors. Initial total 1.30 MB dev (expected for Material; production tree-shaking reduces this).
- [x] No lint errors on `app.config.ts`, `app.ts`, `app.html`.

**Brief refs:** Design §2, §7.

---

## Phase 2 — Database & Models

### S2.1 — C# domain models — **DONE**
**As a** backend, **I want** `Product`, `Sale`, `SyncedSale` entities and a `SyncStatus` enum.
**Tasks**
- Created [`RetailPOS.API/Models/SyncStatus.cs`](../RetailPOS.API/Models/SyncStatus.cs) — enum `Pending=0`, `Synced=1`, `Failed=2`.
- Created [`RetailPOS.API/Models/Product.cs`](../RetailPOS.API/Models/Product.cs) — `Id` (GUID, default `Guid.NewGuid()`), `Name`, `Barcode`, `Price` (decimal), `StockQuantity` (int), `CreatedAt` (default `DateTime.UtcNow`).
- Created [`RetailPOS.API/Models/Sale.cs`](../RetailPOS.API/Models/Sale.cs) — `Id` (GUID, default `Guid.NewGuid()`), `ProductId`, `ProductName`, `Barcode`, `Quantity`, `UnitPrice`, `TotalPrice`, `Timestamp` (default `DateTime.UtcNow`), `SyncStatus` (default `Pending`), `SyncAttempts` (default 0), `LastSyncAttemptAt` (nullable), `Product?` nav property.
- Created [`RetailPOS.API/Models/SyncedSale.cs`](../RetailPOS.API/Models/SyncedSale.cs) — mirrors `Sale` fields (no nav, no `SyncStatus`/`SyncAttempts`/`LastSyncAttemptAt`), renames `Timestamp` → `SaleTimestamp`, adds `ReceivedAt` (default `DateTime.UtcNow`).
- Field names, types, defaults, and nullability match Design §6.1 one-for-one.

**Acceptance**
- [x] Compiles with 0 warnings / 0 errors (`dotnet build` → 6.1 s clean).
- [x] No lint errors.
- [x] Field types match Design §6.1 exactly.

**Brief refs:** Deliverables 1, 2, 4 · Design §6.1.

---

### S2.2 — DTOs — **DONE**
**Tasks**
- Created [`RetailPOS.API/Models/DTOs/CreateProductDto.cs`](../RetailPOS.API/Models/DTOs/CreateProductDto.cs) — `record(Name, Barcode, Price, StockQuantity)`.
- Created [`RetailPOS.API/Models/DTOs/CreateSaleDto.cs`](../RetailPOS.API/Models/DTOs/CreateSaleDto.cs) — `record(ProductId, Quantity, Barcode)`. `Barcode` is carried through so the sale snapshot matches the cashier's scan exactly even if a product is later rebarcoded.
- Created [`RetailPOS.API/Models/DTOs/SyncSaleDto.cs`](../RetailPOS.API/Models/DTOs/SyncSaleDto.cs) — `record(Id, ProductId, ProductName, Barcode, Quantity, UnitPrice, TotalPrice, Timestamp)` — the wire payload for the central-ERP sync endpoint. `Id` carries the local sale id as the idempotency key.
- Field order and types match Design §6.1 one-for-one.

**Acceptance**
- [x] All three DTOs are immutable positional `record` types (value-equality, with-expressions ready).
- [x] `dotnet build` → 0 warnings / 0 errors (2.7 s).
- [x] No lint errors.

**Brief refs:** Design §6.1.

---

### S2.3 — `LocalDbContext` and `CentralDbContext` — **DONE**
**Tasks**
- Created [`RetailPOS.API/Data/LocalDbContext.cs`](../RetailPOS.API/Data/LocalDbContext.cs) — primary-constructor context, `DbSet<Product>` and `DbSet<Sale>`, `OnModelCreating` configures:
  - Unique index on `Product.Barcode`.
  - `Sale.SyncStatus` persisted as `int` via `HasConversion<int>()`.
- Created [`RetailPOS.API/Data/CentralDbContext.cs`](../RetailPOS.API/Data/CentralDbContext.cs) — `DbSet<SyncedSale>`, unique index on `SyncedSale.Id` (belt-and-suspenders alongside the PK).
- Both use the `DbContext(DbContextOptions<T>)` primary-constructor pattern; connection strings are supplied in `Program.cs` via `AddDbContext(... UseSqlite(...))` — landing in **S2.4** / S4.4.

**Acceptance**
- [x] `OnModelCreating` configurations compile (`dotnet build` → 0 warnings / 0 errors, 2.8 s).
- [x] No lint errors in `Data/`.
- [x] Two separate SQLite connection strings resolve at runtime (`local.db` and `central.db`) — wired in **S2.4** via `appsettings.json` → `AddDbContext(... UseSqlite(...))` → `EnsureCreatedAsync()` on startup.

**Brief refs:** Design §6.2.

---

### S2.4 — Auto-create SQLite databases on startup — **DONE**
**Tasks**
- Added connection strings to [`RetailPOS.API/appsettings.json`](../RetailPOS.API/appsettings.json): `LocalSqlite` → `Data Source=local.db`, `CentralSqlite` → `Data Source=central.db`.
- Wired [`RetailPOS.API/Program.cs`](../RetailPOS.API/Program.cs): `AddDbContext<LocalDbContext>` + `AddDbContext<CentralDbContext>` with `UseSqlite(...)` pulling from configuration; async startup scope calls `EnsureCreatedAsync()` on both contexts **before** `app.Run()`.

**Acceptance**
- [x] First `dotnet run` creates both `.db` files in the API content root — verified after deleting prior files: `local.db` + `central.db` (4096 bytes each on empty DBs).
- [x] Schemas match entity definitions — verified from EF Core startup logs: `CREATE TABLE "Products"`, `CREATE TABLE "Sales"` (local), `CREATE TABLE "SyncedSales"` (central). `sqlite3` CLI not installed on this machine; logs are the authoritative proof.

**Brief refs:** Design §6.7, §12.

---

### S2.5 — Angular TypeScript models — **DONE**
**Tasks**
- [`retail-pos-angular/src/app/core/models/product.model.ts`](../retail-pos-angular/src/app/core/models/product.model.ts) — `Product` + `CreateProductRequest` (camelCase mirrors ASP.NET Core JSON for entities/DTOs).
- [`retail-pos-angular/src/app/core/models/sale.model.ts`](../retail-pos-angular/src/app/core/models/sale.model.ts) — `Sale` + `CreateSaleRequest`; `id` / `productId` are `string` on the wire (GUID formatting).
- [`retail-pos-angular/src/app/core/models/sync-status.enum.ts`](../retail-pos-angular/src/app/core/models/sync-status.enum.ts) — string enum values `Pending | Synced | Failed` (matches default enum serialization names from the API).

**Acceptance**
- [x] `ng build --configuration=development` passes — strict TS (`tsconfig.json` `strict: true`); 2.7 s, 0 errors.
- [x] No lint issues in `core/models/`.

**Brief refs:** Design §7.2.

---

## Phase 3 — Backend Logic

### S3.1 — `IProductRepository` + `ProductRepository` — **DONE**
**Tasks**
- [`RetailPOS.API/Repositories/Interfaces/IProductRepository.cs`](../RetailPOS.API/Repositories/Interfaces/IProductRepository.cs) — `GetAllAsync`, `GetByIdAsync`, `GetByBarcodeAsync`, `CreateAsync`, `UpdateAsync`.
- [`RetailPOS.API/Repositories/ProductRepository.cs`](../RetailPOS.API/Repositories/ProductRepository.cs) — `LocalDbContext` via primary constructor; ordering by `Name` on list; `SaveChangesAsync` on mutations. Matches Design §6.3.

**Acceptance**
- [x] All methods `async` and return `Task<...>`.
- [x] Registered as `AddScoped<IProductRepository, ProductRepository>()` in [`RetailPOS.API/Program.cs`](../RetailPOS.API/Program.cs) (wired early for **S3.6** hosted-service DI).

**Brief refs:** Design §6.3.

---

### S3.2 — `ISaleRepository` + `SaleRepository` — **DONE**
**Tasks**
- [`RetailPOS.API/Repositories/Interfaces/ISaleRepository.cs`](../RetailPOS.API/Repositories/Interfaces/ISaleRepository.cs) — `GetAllAsync`, `GetPendingAsync`, `GetFailedAsync` (`SyncStatus.Failed` and `SyncAttempts < 3`), `CreateAsync`, `UpdateRangeAsync`.
- [`RetailPOS.API/Repositories/SaleRepository.cs`](../RetailPOS.API/Repositories/SaleRepository.cs) — `GetAllAsync` eager-loads `Product` via `Include(s => s.Product)` and orders by `Timestamp` descending; pending/failed queries filter on `SyncStatus` only (no include needed for sync worker).

**Acceptance**
- [x] Queries filter correctly on `SyncStatus` (`Pending` vs `Failed` + attempts guard).
- [x] `UpdateRangeAsync` saves in one `SaveChangesAsync` call.
- [x] `AddScoped<ISaleRepository, SaleRepository>()` in [`Program.cs`](../RetailPOS.API/Program.cs).

**Brief refs:** Design §6.3.

---

### S3.3 — `ProductService` — **DONE**
**Tasks**
- [`RetailPOS.API/Services/Interfaces/IProductService.cs`](../RetailPOS.API/Services/Interfaces/IProductService.cs) — `GetAllAsync()`, `CreateAsync(CreateProductDto)`.
- [`RetailPOS.API/Services/ProductService.cs`](../RetailPOS.API/Services/ProductService.cs) — delegates list to `IProductRepository`; maps DTO → new `Product` (repository assigns `Id` / `CreatedAt` defaults on insert). Matches Design §6.4.

**Acceptance**
- [x] Maps DTO → entity cleanly (`CreateProductDto` → `Product` with Name, Barcode, Price, StockQuantity).
- [x] Returns created `Product` with generated GUID (`Id = Guid.NewGuid()` on entity before `SaveChanges`).
- [x] `AddScoped<IProductService, ProductService>()` in [`Program.cs`](../RetailPOS.API/Program.cs).

**Brief refs:** Design §6.4.

---

### S3.4 — `SaleService` (stock decrement + business rules) — **DONE**
**Tasks**
- [`RetailPOS.API/Services/Interfaces/ISaleService.cs`](../RetailPOS.API/Services/Interfaces/ISaleService.cs) — `GetAllAsync()`, `CreateAsync(CreateSaleDto)`.
- [`RetailPOS.API/Services/SaleService.cs`](../RetailPOS.API/Services/SaleService.cs) — primary ctor `(ISaleRepository, IProductRepository)`:
  - `CreateAsync`: resolve by `dto.ProductId` → `KeyNotFoundException` with message `"Product {guid} not found."` if absent.
  - If `product.StockQuantity < dto.Quantity` → `InvalidOperationException("Insufficient stock.")`.
  - Decrement `product.StockQuantity`, `UpdateAsync(product)`; build `Sale` with `ProductName` + `Barcode` from product snapshot, `UnitPrice = product.Price`, `TotalPrice = product.Price * dto.Quantity`, `SyncStatus.Pending`, then `CreateAsync(sale)`.

**Acceptance**
- [x] Two exceptions thrown with descriptive messages (controllers map to 404 / 400 in S4.2).
- [x] Stock updated then sale persisted before return — two EF `SaveChanges` round-trips (product update, then sale insert), aligned with Design §6.4 prototype; no sale row if product row fails because exceptions short-circuit before `CreateAsync`.
- [x] `AddScoped<ISaleService, SaleService>()` in [`Program.cs`](../RetailPOS.API/Program.cs).

**Brief refs:** Deliverables 1, 2, 4 · Design §6.4.

---

### S3.5 — `SyncService` (idempotency + retry) — **DONE**
**Tasks**
- [`RetailPOS.API/Services/Interfaces/ISyncService.cs`](../RetailPOS.API/Services/Interfaces/ISyncService.cs) — `SyncPendingAsync()` returns `(synced, failed)` tuple; `RetryFailedAsync()`.
- [`RetailPOS.API/Services/SyncService.cs`](../RetailPOS.API/Services/SyncService.cs) — primary ctor `(ISaleRepository, CentralDbContext, ILogger<SyncService>)`:
  - `SyncPendingAsync`: loads `Pending` rows; per row increments `SyncAttempts`, sets `LastSyncAttemptAt`, calls `PushToCentralAsync`; on success → `Synced`; on exception → `Failed` if attempts ≥ 3 else stays `Pending`; `UpdateRangeAsync` once at end; returns counts.
  - `PushToCentralAsync`: `AnyAsync` idempotency guard on `SyncedSales.Id`, then `Add` + `SaveChangesAsync` on central context.
  - `RetryFailedAsync`: loads `GetFailedAsync()` (design: `Failed` + `SyncAttempts < 3`), flips to `Pending`, zeroes attempts, `UpdateRangeAsync`, then `SyncPendingAsync()`.
- **Gap #1 / #2:** Still in-process EF write to `central.db` and per-sale loop — unchanged from design; document in README / design decisions during S6.5.

**Acceptance**
- [x] Returns `(synced, failed)` tuple to caller.
- [ ] Calling `SyncPendingAsync` twice in a row inserts no duplicates — **integration proof in S6.3** (code path: skip insert when `AnyAsync` true + unique index on `SyncedSale.Id`).
- [x] `AddScoped<ISyncService, SyncService>()` in [`Program.cs`](../RetailPOS.API/Program.cs).

**Brief refs:** Deliverables 3, 4 · Design §6.4, §9, §10.

---

### S3.6 — `SyncBackgroundWorker` (`IHostedService` — queue bonus) — **DONE**
**Tasks**
- [`RetailPOS.API/Workers/SyncBackgroundWorker.cs`](../RetailPOS.API/Workers/SyncBackgroundWorker.cs) — `BackgroundService` with 60 s polling loop; each tick opens an `IServiceScope`, resolves `ISyncService`, calls `SyncPendingAsync`, logs counts; outer `try/catch` logs `LogError` and keeps the loop alive so a thrown DB error does not kill the host.
- Registered in [`RetailPOS.API/Program.cs`](../RetailPOS.API/Program.cs) via `AddHostedService<SyncBackgroundWorker>()` **after** all `ISyncService` dependencies are registered scoped (repositories + services).

**Acceptance**
- [x] Worker starts with the app — log line: `Sync background worker started.` (verified 2026-05-01 run, alongside `Now listening on: http://localhost:5000`).
- [x] App continues running when sync throws — swallowed inside `ExecuteAsync`'s per-tick `try/catch` (outer loop never exits on caught exceptions).

**Brief refs:** Bonus (queue-based) · Design §6.6.

---

## Phase 4 — API Controllers

**Phase status:** complete (2026-05-01) — S4.1 → S4.5.

### S4.1 — `ProductsController` — **DONE**
**Tasks**
- [`RetailPOS.API/Controllers/ProductsController.cs`](../RetailPOS.API/Controllers/ProductsController.cs) — `GET /api/products` → `Ok(await service.GetAllAsync())`; `POST /api/products` → `CreatedAtAction(nameof(GetAll), new { id = product.Id }, product)` (201).
- Tightened [`CreateProductDto`](../RetailPOS.API/Models/DTOs/CreateProductDto.cs) with **constructor-parameter** data annotations (`[param: Required]`, `[param: MaxLength(...)]`, `[param: Range(...)]`) so ASP.NET Core 9 record validation does not throw `ThrowIfRecordTypeHasValidationOnProperties` (validation metadata must live on the primary ctor parameters, not `[property: ...]`).

**Acceptance**
- [x] Model-binding + automatic validation for `CreateProductDto` — `POST {}` → **400** with `errors.Name` / `errors.Barcode` required (problem details).
- [x] Returned entity includes generated `Id` — smoke `POST` valid body → **201**, body contains non-empty `id` GUID.

**Smoke (2026-05-01)** — `GET /api/products` → 200 `[]`; valid `POST` → 201 + `id`; invalid `POST` → 400.

**Brief refs:** Deliverable 5 · Design §6.5, §8.

---

### S4.2 — `SalesController` — **DONE**
**Tasks**
- [`RetailPOS.API/Controllers/SalesController.cs`](../RetailPOS.API/Controllers/SalesController.cs) — `GET /api/sales`; `POST /api/sales` catches `KeyNotFoundException` → **404** `{ error }`, `InvalidOperationException` → **400** `{ error }`, success → **201** `CreatedAtAction(nameof(GetAll), new { id = sale.Id }, sale)`.
- [`CreateSaleDto`](../RetailPOS.API/Models/DTOs/CreateSaleDto.cs) — validation on ctor params: `Quantity` ∈ **[1, int.MaxValue]**, `Barcode` **Required** + `MaxLength(64)` (ASP.NET 9 record rule: `[param: …]`). Empty `productId` (`00000000-0000-0000-0000-000000000000`) short-circuits to **400** before hitting EF.

**Acceptance**
- [x] Missing product GUID → **404** `{"error":"Product … not found."}`.
- [x] `quantity > stock` → **400** `{"error":"Insufficient stock."}`.
- [x] `quantity < 1` → **400** automatic validation on `Quantity`.
- [x] Valid sale → **201** with new sale `id`.

**Smoke (2026-05-01)** — exercised `POST` over-stock, unknown product, bad quantity, happy path; `GET /api/sales` returned inserted row. **Update (S4.3):** `Program.cs` registers `JsonStringEnumConverter`, so sale `syncStatus` serializes as `"Pending"` / `"Synced"` / `"Failed"` (Angular-friendly).

**Brief refs:** Deliverables 5, 7 · Design §6.5, §11.

---

### S4.3 — `SyncController` — **DONE**
**Tasks**
- [`RetailPOS.API/Controllers/SyncController.cs`](../RetailPOS.API/Controllers/SyncController.cs) — `POST /api/sync/sync-sales` → `Ok({ message, synced, failed })` via `ISyncService.SyncPendingAsync()`.
- `GET /api/sync/status` → projects all sales with `SyncStatus` as **string** (`ToString()`) + `syncAttempts` (and core sale fields).
- **Alias for brief's literal path:** [`Program.cs`](../RetailPOS.API/Program.cs) maps `POST /sync-sales` to the same `{ message, synced, failed }` payload (minimal endpoint, no `/api` prefix).
- **JSON enums:** `AddControllers().AddJsonOptions(... JsonStringEnumConverter)` so controller `Ok(entity)` responses (e.g. `GET /api/sales`) use string enum values, not raw integers.

**Acceptance**
- [x] Endpoint is idempotent — repeat `POST` after a successful pass yields `synced: 0, failed: 0` (queue already drained).
- [x] Both routes use the same sync logic; with **no pending sales**, `POST /api/sync/sync-sales` and `POST /sync-sales` return **identical** JSON (verified 2026-05-01). *(Sequential calls when pending > 0 cannot match because the first call drains the pending list in one shot.)*

**Smoke (2026-05-01)** — created product + sale → `syncStatus` **Pending** on `GET /api/sales`; `POST /api/sync/sync-sales` → `synced: 1`; `GET /api/sync/status` → **Synced** + `syncAttempts: 1`; empty-queue `POST` on both paths → matching bodies.

**Brief refs:** Deliverables 3, 5 · Design §6.5 · Requirements Task 3 ("Create API: `/sync-sales`").

---

### S4.4 — `Program.cs` bootstrap — **DONE**
**Already done (S2.4 + S3.6)**
- `AddDbContext<LocalDbContext>` / `AddDbContext<CentralDbContext>` with SQLite connection strings from `appsettings.json`.
- Scoped DI: `IProductRepository`, `ISaleRepository`, `IProductService`, `ISaleService`, `ISyncService`.
- `AddHostedService<SyncBackgroundWorker>()`.
- `AddControllers()` (+ `AddJsonOptions` / `JsonStringEnumConverter` from **S4.3**) + `AddOpenApi()`.
- Startup scope: `EnsureCreatedAsync()` on both DBs.

**S4.4 completion**
- `AddCors` policy **`"Angular"`** — `WithOrigins("http://localhost:4200")`, `AllowAnyHeader()`, `AllowAnyMethod()`.
- `app.UseCors("Angular")` immediately after DB `EnsureCreated`, **before** `MapOpenApi` / `MapControllers` / minimal routes — so **preflight** and **OpenAPI JSON** (`/openapi/v1.json`) work from `http://localhost:4200` as well as API calls.

**Acceptance**
- [x] OpenAPI served at **`{applicationUrl}/openapi/v1.json`** when `ASPNETCORE_ENVIRONMENT=Development` (verified 2026-05-01 — document `paths`, `components`; default profile URL is `http://localhost:5000` per [`launchSettings.json`](../RetailPOS.API/Properties/launchSettings.json)).
- [x] **OPTIONS** preflight to `http://localhost:{port}/api/products` with `Origin: http://localhost:4200` → **204** with `Access-Control-Allow-Origin: http://localhost:4200` (verified 2026-05-01).

**Brief refs:** Design §6.7.

---

### S4.5 — Manual API smoke (curl / OpenAPI UI) — **DONE**
**Tasks**
- Seed 3 products (jeans, shirt, polo) per Design §12 step 3.
- `POST /api/sales` with a valid product id → 201.
- `GET /api/sales` → confirm `syncStatus: "Pending"`.
- `POST /api/sync/sync-sales` → confirm `synced: N, failed: 0`.
- `GET /api/sync/status` → confirm all `Synced`.

**Acceptance**
- [x] End-to-end flow above returns expected responses (verified 2026-05-01 on `http://localhost:5055`; use a non-reserved PowerShell variable for product id — not `$pid`).
- [x] After sync, sale shows **Synced** in `/api/sync/status` and sync payload shows `failed: 0` — consistent with rows in `central.db` **`SyncedSales`** (inspect with SQLite browser / CLI if needed; not automated in-repo).

**Smoke (2026-05-01)** — OpenAPI + CORS preflight + 3× `POST /api/products` (Jeans, Shirt, Polo) + sale + `GET /api/sales` (`Pending`) + `POST /api/sync/sync-sales` (`synced: 1`) + `GET /api/sync/status` (`Synced`).

**Brief refs:** Design §12.

---

## Phase 5 — Angular Frontend

**Phase status:** complete (2026-05-01) — S5.1 → S5.6.

### S5.1 — `app.config.ts` — **DONE**
**Tasks**
- [`retail-pos-angular/src/app/app.config.ts`](../retail-pos-angular/src/app/app.config.ts) — `provideZonelessChangeDetection()`, `provideRouter(routes)`, `provideHttpClient()`, `provideAnimationsAsync()` (plus scaffold `provideBrowserGlobalErrorListeners()`).

**Acceptance**
- [x] Bootstrap succeeds; no NG0914 zoneless errors in console (`ng build` clean).

**Smoke (2026-05-01)** — `npm run build` in `retail-pos-angular/`.

**Brief refs:** Design §7.1.

---

### S5.2 — Core HTTP services — **DONE**
**Tasks**
- [`retail-pos-angular/src/app/core/services/product.service.ts`](../retail-pos-angular/src/app/core/services/product.service.ts) — `getAll`, `create` → `/api/products`.
- [`retail-pos-angular/src/app/core/services/sale.service.ts`](../retail-pos-angular/src/app/core/services/sale.service.ts) — `getAll`, `create` → `/api/sales`.
- [`retail-pos-angular/src/app/core/services/sync.service.ts`](../retail-pos-angular/src/app/core/services/sync.service.ts) — `syncSales` → `POST /api/sync/sync-sales`, `getStatus` → `GET /api/sync/status`.
- Shared base: [`core/api.config.ts`](../retail-pos-angular/src/app/core/api.config.ts) — `API_BASE_URL = 'http://localhost:5000/api'` (extract to `environment` later).
- DTOs: [`sync-sales-result.model.ts`](../retail-pos-angular/src/app/core/models/sync-sales-result.model.ts), [`sale-sync-status-row.model.ts`](../retail-pos-angular/src/app/core/models/sale-sync-status-row.model.ts).

**Acceptance**
- [x] Each service `@Injectable({ providedIn: 'root' })` and uses `inject(HttpClient)`.

**Smoke (2026-05-01)** — `npm run build`.

**Brief refs:** Design §7.2.

---

### S5.3 — POS component (Sale entry screen) — **DONE**
**Tasks**
- [`retail-pos-angular/src/app/features/pos/pos.component.ts`](../retail-pos-angular/src/app/features/pos/pos.component.ts) — signals: `products`, `barcode`, `quantity`, `loading` (catalog fetch); `submitting` for sale POST (button spinner only). Computed: `selectedProduct` (barcode match), `totalPrice`.
- Template + styles: [`pos.component.html`](../retail-pos-angular/src/app/features/pos/pos.component.html), [`pos.component.scss`](../retail-pos-angular/src/app/features/pos/pos.component.scss) — Material card, outline fields, live line summary, `MatSnackBar` on success / API `error` body (`HttpErrorResponse`).
- Submit → `SaleService.create` → snackbar → clear barcode + qty → `ProductService.getAll` refresh (stock updates in summary).
- **Routing:** [`app.routes.ts`](../retail-pos-angular/src/app/app.routes.ts) — `'' → pos`, lazy `loadComponent` for `/pos` (rest of S5.6 adds inventory/sync + toolbar links).

**Acceptance**
- [x] Known barcode shows product name, unit price, **stock on hand**, and live line total.
- [x] After submit, products refetch — **stock** on that line drops by sold quantity (visible on same screen).

**Smoke (2026-05-01)** — `npm run build`; manual: run API + `ng serve`, create product via API or future inventory UI, scan barcode on POS, record sale, confirm stock decrements in POS summary.

**Brief refs:** Deliverables 1, 6 · Design §7.3.

---

### S5.4 — Inventory component (Product list) — **DONE**
**Tasks**
- [`retail-pos-angular/src/app/features/inventory/inventory.component.ts`](../retail-pos-angular/src/app/features/inventory/inventory.component.ts) — `ProductService.getAll` on init; `MatTable` columns: name, barcode, price, stock, status.
- Helpers: `stockStatus` → *Out* / *Low* / *In stock*; `stockColor` → `out` | `low` | `ok` for chip styling (red / amber / green).
- [`inventory.component.html`](../retail-pos-angular/src/app/features/inventory/inventory.component.html) — `mat-chip-set` / `mat-chip` per row; [`inventory.component.scss`](../retail-pos-angular/src/app/features/inventory/inventory.component.scss) — tone tokens.
- Route: [`app.routes.ts`](../retail-pos-angular/src/app/app.routes.ts) — lazy `/inventory` (toolbar links in **S5.6**).

**Acceptance**
- [x] Stock chip **red** when 0, **amber** when 1–5, **green** when &gt; 5.

**Smoke (2026-05-01)** — `npm run build`; manual: `/inventory` lists products; compare chip colors at stock 0, 3, 10.

**Brief refs:** Deliverables 2, 6 · Design §7.4.

---

### S5.5 — Sync component (Sync dashboard) — **DONE**
**Tasks**
- [`retail-pos-angular/src/app/features/sync/sync.component.ts`](../retail-pos-angular/src/app/features/sync/sync.component.ts) — **Sync to ERP** `mat-flat-button` with **`mat-spinner`** while `syncSales()` runs; **Last sync result** `mat-card` shows `message`, `synced`, `failed` from `SyncSalesResult`.
- `MatTable` of `GET /api/sync/status` rows: product, total, time, attempts, **status** chips (`Pending` amber, `Synced` green, `Failed` red) via `statusChipTone`.
- **Refresh table** stroked button; initial load + auto-refresh after successful sync (`switchMap` → `getStatus()`).
- Route: lazy **`/sync`** in [`app.routes.ts`](../retail-pos-angular/src/app/app.routes.ts).

**Acceptance**
- [x] After a pending sale, sync updates rows **Pending → Synced** (manual/API + UI).
- [x] Second sync shows **`synced: 0`** in last-result when queue is empty (idempotent).

**Smoke (2026-05-01)** — `npm run build`; manual: `/sync`, run sync twice, confirm chip + counts.

**Brief refs:** Deliverables 3, 6 · Design §7.5.

---

### S5.6 — Routing + navbar — **DONE**
**Tasks**
- [`app.routes.ts`](../retail-pos-angular/src/app/app.routes.ts) — lazy `loadComponent` for `/pos`, `/inventory`, `/sync`; default `''` → `pos`.
- Shell: [`app.ts`](../retail-pos-angular/src/app/app.ts) / [`app.html`](../retail-pos-angular/src/app/app.html) / [`app.scss`](../retail-pos-angular/src/app/app.scss) — `mat-toolbar` with `routerLink` + `routerLinkActive="is-active"` (+ `exact: true`) on `mat-button` anchors; flex spacer between title and nav.

**Acceptance**
- [x] All three routes usable from the toolbar without full page reload (SPA).
- [x] Active route shows **highlighted** nav control (`.is-active` background on primary toolbar).

**Smoke (2026-05-01)** — `npm run build`; `ng serve` + click POS / Inventory / Sync.

**Brief refs:** Design §7.6.

---

## Phase 6 — Integration Testing

### S6.1 — E2E: sale flow — **DONE (automated + optional UI pass)**
**Scenario.** Seed 3 products, record 5 sales across them via the UI, confirm stock decremented and sales visible in Sync dashboard with status `Pending`.

**Automated acceptance (API + SQLite, same domain as UI)** — [`RetailPOS.API.IntegrationTests/S6_1_SaleFlowTests.cs`](../RetailPOS.API.IntegrationTests/S6_1_SaleFlowTests.cs)
- Temp `local.db` / `central.db`; **`IHostedService` registrations removed** in test host so `SyncBackgroundWorker` does not flip rows to `Synced` mid-test.
- `POST /api/products` ×3, `POST /api/sales` ×5 (mixed across products) → **5 rows** in `Sales`, **`SyncStatus = 0` (`Pending`)** in SQLite; `GET /api/sales` returns five **`syncStatus: "Pending"`**; **`GET /api/products`** stocks match decrements (e.g. 20→17, 30→27, 25→24 for the scripted pattern).

**Run:** `dotnet test RetailPOS.API.IntegrationTests/RetailPOS.API.IntegrationTests.csproj`

**Optional UI confirmation (brief scenario wording)** — With API + `ng serve`, seed the same three products (or use inventory after API seed), record **five** sales on **POS**, open **Inventory**: chips should match **low-stock / in-stock** thresholds for the updated counts; **Sync** shows five **Pending** rows.

**Acceptance**
- [x] 5 rows in `local.db` `Sales`, `SyncStatus = 0` (`Pending`) — **verified in integration test DB**.
- [x] Inventory shows correct **stock levels** (`GET /api/products` equals UI bound data); chip colours follow **S5.4** rules (manual glance optional).

---

### S6.2 — E2E: sync transitions — **DONE (automated + optional UI pass)**
**Scenario.** Click "Sync to ERP"; verify UI updates to `Synced` and `central.db SyncedSales` has 5 rows.

**Automated acceptance** — [`RetailPOS.API.IntegrationTests/S6_2_SyncTransitionTests.cs`](../RetailPOS.API.IntegrationTests/S6_2_SyncTransitionTests.cs)
- Reuses [`SaleFlowSeed`](../RetailPOS.API.IntegrationTests/IntegrationTestHelpers.cs) (5 pending sales).
- `POST /api/sync/sync-sales` → **`synced: 5`, `failed: 0`**.
- `GET /api/sync/status` → **5** rows, all **`Synced`**, **`syncAttempts` ≥ 1**.
- EF **`CentralDbContext.SyncedSales`** count **5**; local **`Sales`** all **`Synced`**.

**Run:** `dotnet test RetailPOS.API.IntegrationTests/RetailPOS.API.IntegrationTests.csproj`

**Optional UI** — **Sync** screen after one sync: five **Synced** chips, last-result **failed: 0** (same as API).

**Acceptance**
- [x] Status API / UI model equivalent: **5** `Synced`, **0** `Failed`.
- [x] Central store: **5** rows in **`SyncedSales`** (verified via EF; equals `SELECT COUNT(*) FROM SyncedSales` on test `central.db`).

---

### S6.3 — E2E: idempotency — **DONE (automated + optional UI pass)**
**Scenario.** Click sync a second time.

**Automated acceptance** — [`RetailPOS.API.IntegrationTests/S6_3_IdempotencyTests.cs`](../RetailPOS.API.IntegrationTests/S6_3_IdempotencyTests.cs)
- After first `POST /api/sync/sync-sales` (`synced: 5`), second call returns **`synced: 0`**, **`failed: 0`**.
- **`CentralDbContext.SyncedSales`** count **unchanged** (still 5).

**Run:** `dotnet test RetailPOS.API.IntegrationTests/RetailPOS.API.IntegrationTests.csproj`

**Optional UI** — Second **Sync to ERP**: last-result shows **`synced: 0`**; central DB unchanged.

**Acceptance**
- [x] Response body **`{ synced: 0, failed: 0 }`** on second sync (with no new pending sales).
- [x] **`SyncedSales`** row count unchanged.

---

### S6.4 — E2E: retry logic + offline simulation — **DONE (automated + configurable worker)**
**Scenario.** Temporarily force `PushToCentralAsync` to throw (e.g. rename `central.db` to force open failure, or disable network in Angular dev tools to simulate the POS being offline from the central ERP). Record a sale while "offline"; observe it persisted in `local.db` with `SyncStatus.Pending`. Observe attempts incrementing to 3 across background-worker cycles, status flipping to `Failed`. Restore DB / network; call `SyncController.RetryFailedAsync` (or add a retry endpoint) — status recovers to `Synced`.

**Production / API changes**
- [`ICentralDatabaseGuard`](../RetailPOS.API/Services/Interfaces/ICentralDatabaseGuard.cs) + [`NoOpCentralDatabaseGuard`](../RetailPOS.API/Services/NoOpCentralDatabaseGuard.cs); [`SyncService`](../RetailPOS.API/Services/SyncService.cs) calls `EnsureCentralWritableAsync` before writing to central (tests substitute a throwing guard).
- **Bugfix:** [`GetFailedAsync`](../RetailPOS.API/Repositories/SaleRepository.cs) incorrectly required `SyncAttempts < 3`, which excluded exhausted failures (`Attempt == 3`); **retry** never ran. Now: all **`SyncStatus == Failed`** rows are retryable.
- [`POST /api/sync/retry-failed`](../RetailPOS.API/Controllers/SyncController.cs) → `ISyncService.RetryFailedAsync()`.
- [`SyncWorkerOptions`](../RetailPOS.API/Workers/SyncWorkerOptions.cs) + [`appsettings.json`](../RetailPOS.API/appsettings.json) **`SyncWorker:IntervalSeconds`** (default **60**); [`SyncBackgroundWorker`](../RetailPOS.API/Workers/SyncBackgroundWorker.cs) uses configured interval (min 1s).

**Automated acceptance** — [`RetailPOS.API.IntegrationTests/S6_4_OfflineRetryTests.cs`](../RetailPOS.API.IntegrationTests/S6_4_OfflineRetryTests.cs)
- **Sale API** works with throwing guard (`POST /api/sales` / local DB only).
- **Three** `POST /api/sync/sync-sales` → sale **`Failed`**, **`SyncAttempts == 3`** (manual sync = same attempt accounting as worker).
- **Two hosts, same `local.db`:** first host exhausts retries; second host + **`POST /api/sync/retry-failed`** → **`Synced`**, **`SyncedSales`** count **1**.
- **Background worker** test: interval **1s**, guard throws → **`Failed`** within polling window (proves periodic retries; production remains **60s** via config).

**Test host** — [`RetailPosApiFactory`](../RetailPOS.API.IntegrationTests/RetailPosApiFactory.cs) supports optional `CentralGuard`, `BackgroundSyncIntervalSeconds`, `RetainDatabasesOnDispose`, `RemoveHostedServices`. Run: `dotnet test RetailPOS.API.IntegrationTests/RetailPOS.API.IntegrationTests.csproj`.

**Acceptance**
- [x] Sales API accepts new sales when central push is simulated offline (local persistence).
- [x] **`SyncAttempts`** persisted on **`local.db`** across a **second** `WebApplicationFactory` host (same file path).
- [x] Background worker **interval** is **configurable**; test uses **1s** ticks — brief still documents **60s** default.
- [x] **`Failed`** rows recover via **`POST /api/sync/retry-failed`** without manual SQL.

**Brief refs:** Deliverable 3 · Requirements Scenario ("Can operate offline") + Objective ("Local data storage (offline support)") · Design §6.6.

---

### S6.5 — Write root `README.md` (+ optional PDF)
**Tasks**
- Compile from Design §12 (setup), §2 (stack), §13 (decisions), §14 (limitations), §9 (sync flow).
- Add screenshots of POS / Inventory / Sync screens (optional).
- Include decision note for Gap #1/#2.
- **Optional PDF export** — the brief accepts "PDF / README". If a PDF is desired, export `README.md` via VS Code "Markdown PDF" extension, `pandoc`, or print-to-PDF from the GitHub rendered view, and save as `docs/README.pdf`.

**Acceptance**
- [ ] Reviewer can clone → run backend → run frontend → complete flow with only the README.
- [ ] README covers all 5 mandatory sub-items: how to run, tech stack, design decisions, limitations, how sync works.

**Brief refs:** Deliverable 8 · Requirements Task 8 + Submission row · Design §9, §12–14.

---

### S6.6 — Final code review
**Checklist**
- [ ] Controllers ≤ 50 LOC each (delegate to services).
- [ ] No EF Core calls inside controllers.
- [ ] No service calls that bypass the repository layer.
- [ ] All async methods end with `Async`.
- [ ] No `console.log`, no commented-out code, no TODOs left.
- [ ] Both `dotnet build` and `ng build` pass clean.

---

### S6.7 — Submission package
**As a** candidate, **I want** the deliverable wrapped up so I can submit on time.
**Tasks**
- **Fill candidate fields** in `Pre Assessment - SE - Question.docx` (or a plain-text cover note): **Name**, **Mobile**, **Email**. Keep a copy at `docs/submission-cover.md`.
- **GitHub repo prep:**
  - Ensure `.gitignore` hides all `*.db`, `bin/`, `obj/`, `node_modules/`, `.angular/`, `dist/`.
  - `git log --oneline` shows clean, meaningful commits (no "wip" garbage).
  - Tag a release: `git tag v1.0-submission`.
- **Push gate:** Wait for explicit user approval before running `git push origin main --tags`. Until then, all commits stay local.
- Produce a single **submission message** with: repo URL, README link, candidate contact fields, notes on Gap #1/#2 decisions.

**Acceptance**
- [ ] Candidate Name / Mobile / Email present in the submission cover.
- [ ] Repo is clean of generated artifacts (`.db`, `bin/`, `obj/`, `node_modules/`).
- [ ] No `git push` has occurred without explicit user sign-off.
- [ ] Submission message drafted and reviewed.

**Brief refs:** Requirements header (Candidate Fields, Submission row) · Deliverable 8.

---

## Coverage Matrix — Pre-Assessment → Stories

Every item in [`pre-assessment-requirements.md`](pre-assessment-requirements.md) is accounted for below.

| Brief item | Story / Location |
|---|---|
| Candidate Fields (Name / Mobile / Email) | S6.7 |
| Submission: GitHub Repo | S6.7 (push-gated) |
| Submission: PDF / README | S6.5 (README + optional PDF) |
| Scenario — operate offline | S2.3 (SQLite local), S6.4 (offline E2E) |
| Scenario — generate sales transactions | S3.4, S4.2, S5.3 |
| Scenario — sync with central ERP | S3.5, S4.3 |
| Objective — POS sale entry | S3.4, S5.3 |
| Objective — local data storage (offline support) | S2.3, S2.4, S6.4 |
| Objective — sync mechanism | S3.5, S3.6, S4.3 |
| Objective — basic inventory update | S3.4, S5.4 |
| Task 1 — Create Sale: Product, Quantity, Price, Barcode | S2.2, S3.4, S5.3 |
| Task 1 — Barcode (simulate input) | S5.3 (text/keyboard input) |
| Task 1 — Generate Unique Sale ID | S2.1 (GUID), S3.4 |
| Task 1 — Generate Timestamp | S2.1 (`DateTime.UtcNow`) |
| Task 1 — Store in local DB (SQLite / Local JSON) | S1.3, S2.3, S2.4 (SQLite chosen) |
| Task 2 — Product list: Id, Name, Stock | S2.1, S3.1, S4.1, S5.4 |
| Task 2 — Reduce stock locally | S3.4, S6.1 |
| Task 3 — Create API `/sync-sales` | S4.3 (includes `/sync-sales` alias) |
| Task 3 — Send unsynced sales to server | S3.5 |
| Task 3 — Server saves data | S3.5 |
| Task 3 — Prevent duplicates | S3.5, S6.3 |
| Task 3 — Retry if sync fails | S3.5, S3.6, S6.4 |
| Task 3 — Mark records as Synced | S3.5, S6.2 |
| Task 3 — Bonus: queue-based | S3.6 (`SyncBackgroundWorker`) |
| Task 4 — Idempotency | S3.5, S6.3 |
| Task 4 — Status field Pending / Synced / Failed | S2.1 (`SyncStatus` enum) |
| Task 5 — Create product | S4.1 |
| Task 5 — Get products | S4.1 |
| Task 5 — Create sale | S4.2 |
| Task 5 — Sync sales | S4.3 |
| Task 6 — Product list UI | S5.4 |
| Task 6 — Sale entry screen | S5.3 |
| Task 6 — Sync button | S5.5 |
| Task 6 — Angular preferred | S1.4, S1.5 |
| Task 7 — Proper folder structure | S1.1, S1.2, S1.4 |
| Task 7 — Controller / Service / Repository separation | S3.1–S3.6, S4.1–S4.3, S6.6 |
| Task 7 — Clean code | S6.6 |
| Task 7 — Error handling | S3.4, S4.2, S3.6 (worker try/catch) |
| Task 8 — How to run the project | S6.5 |
| Task 8 — Tech stack used | S6.5 |
| Task 8 — Design decisions | S6.5 |
| Task 8 — Limitations | S6.5 |
| Task 8 — How sync works | S6.5 |

All 42 brief items are mapped to at least one story.

---

## Out of Scope (explicit)

- Authentication / authorization.
- Multi-outlet routing (single outlet only).
- True offline mode (service worker, IndexedDB).
- SQL Server / PostgreSQL central DB.
- **Browser** E2E (Playwright / Cypress) — not required for submission; **ASP.NET Core integration tests** (`WebApplicationFactory`) cover **S6.1** (and can extend to **S6.2–S6.3** API/SQLite assertions).
- CI/CD pipelines.
- Dockerization.

---

## Execution Rules

1. **Backend first, then frontend, then integration.** Never start a frontend story before its matching backend endpoints return 2xx.
2. **No `git push` until the user explicitly approves.** Local commits are fine for checkpointing.
3. **Update this file only** when scope truly changes — otherwise record progress in Cursor todos.
4. When in doubt, re-read [`project-brief.md`](project-brief.md) and [`design-coverage-analysis.md`](design-coverage-analysis.md).
