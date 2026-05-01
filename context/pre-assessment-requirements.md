# Pre-Interview Assessment — Software Engineer (ERP)

> **Authoritative brief.** Extracted verbatim (with structural normalization) from
> `Pre Assessment - SE - Question.docx` on 2026-05-01. Do not edit to "fix" the brief —
> edit the design / implementation instead.

---

## Candidate Fields (to be filled on submission)

- **Name:** _______
- **Mobile:** _______
- **Email:** _______

---

## Header

| Field | Value |
|---|---|
| **Company** | TEAM Group |
| **System** | Retail ERP (Twelve Clothing Ltd.) |
| **Time Limit** | 48 hours |
| **Submission** | GitHub Repo + Short Documentation (PDF / README) |

---

## Scenario

You are developing a **Retail POS + ERP Integration Module**.

Each outlet:

- Can operate **offline**
- Generates sales transactions
- Needs to **sync data with central ERP**

---

## Objective

Build a **mini system (prototype)** that demonstrates:

- POS sale entry
- Local data storage (offline support)
- Sync mechanism to central server
- Basic inventory update

---

## Assignment Tasks

### 1. POS Sale Module (Core Task — Mandatory)

Create a simple application (Web or API + UI):

**Features:**

- **Create Sale:**
  - Product
  - Quantity
  - Price
  - Barcode (simulate input)
- **Generate:**
  - Unique Sale ID
  - Timestamp
- **Store data in:**
  - Local database (simulate offline)

> You can use: **SQLite / Local JSON DB**

---

### 2. Inventory Management (Basic)

- **Maintain product list:**
  - Product ID
  - Name
  - Stock Quantity
- **When sale happens:**
  - Reduce stock locally

---

### 3. Sync Mechanism (Most Important Part)

Simulate: **Local POS → Central ERP Sync**

**Requirements:**

- Create API:
  - `/sync-sales`
- Send unsynced sales to server
- Server should:
  - Save data
  - Prevent duplicates

**Must Handle:**

- Retry if sync fails
- Mark records as "Synced"

> **Bonus:** Use queue-based approach

---

### 4. Data Consistency Handling

Implement:

- **Idempotency:**
  - Same sale should not be inserted twice
- **Status field:**
  - Pending / Synced / Failed

---

### 5. Basic API (Backend)

Create APIs:

- Create product
- Get products
- Create sale
- Sync sales

---

### 6. Simple UI (Optional but Recommended)

- Product list
- Sale entry screen
- Sync button

> Angular preferred (but not mandatory)

---

### 7. Code Quality & Structure

Must show:

- Proper folder structure
- Separation of:
  - Controller / Service / Repository
- Clean code
- Error handling

---

### 8. Documentation (Mandatory)

Provide a README with.

**Must include:**

- How to run the project
- Tech stack used
- Design decisions
- Limitations
- How sync works
