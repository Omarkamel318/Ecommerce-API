# E-Commerce REST API — .NET 8

A production-style e-commerce backend built with **.NET 8** and **Clean Architecture**, covering the full lifecycle of an online store: product catalog with variants, category hierarchy, discounts, JWT authentication with rotating refresh tokens, guest & authenticated carts, and a complete order lifecycle with checkout, cancellation, and admin management.

This project was built as a portfolio piece to demonstrate real-world backend engineering practices — not just CRUD, but the architectural and data-integrity decisions that come with building something meant to run in production.

<!-- Badges — update the GitHub username/repo before publishing -->

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Database Schema](#database-schema)
- [Key Design Decisions](#key-design-decisions)
- [API Endpoints](#api-endpoints)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Roadmap](#roadmap)
- [License](#license)
- [Contact](#contact)

---

## Overview

This API powers a full e-commerce storefront's backend: browsing a categorized product catalog with color/size variants and time-boxed discounts, managing a cart as a guest or a logged-in customer, and placing orders through a controlled checkout and status-management flow. Every write endpoint that matters is protected by role-based authorization, validated with FluentValidation, and returns a consistent response envelope — with centralized exception handling and structured logging underneath all of it.

## Features

**Catalog**
- Self-referencing category hierarchy (unlimited depth), with products assigned to leaf categories only
- Products with color/size variants, per-variant stock tracking, and ordered image galleries
- Time-boxed discounts (percentage or fixed amount) with a computed status (`Scheduled` / `Active` / `Expired` / `Deactivated`)

**Auth**
- ASP.NET Core Identity, role-based (`Admin` / `Customer`)
- JWT access tokens with **rotating refresh tokens** — multi-device sessions, single-device logout, and "log out everywhere"
- Register, login, forgot/reset password

**Cart & Checkout**
- Guest carts (cookie-based), automatically merged into the account on login
- Live pricing — cart totals reflect current product/discount state, recalculated on every read
- Checkout snapshots product, discount, and shipping data onto the order — so historical orders never change when a product is edited later
- Saved, reusable shipping addresses

**Orders**
- Restricted order status state machine (`Pending → Confirmed → Shipped → Delivered`, with `Cancelled` only from early states)
- Customer self-service cancellation, with automatic stock restoration
- Admin order management: status transitions, filtered + paginated order listing across all customers

**Cross-cutting**
- FluentValidation on every request DTO, with a shared, consistent error envelope
- Centralized global exception handling — no raw stack traces ever reach the client
- Serilog structured logging (console + rolling file)

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | .NET 8, ASP.NET Core Web API |
| ORM | Entity Framework Core 8 |
| Database | SQL Server |
| Auth | ASP.NET Core Identity, JWT Bearer |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| Logging | Serilog |
| API Docs | Swagger / OpenAPI |

## Architecture

The solution follows **Clean Architecture**, with dependencies flowing in one direction only:

```
ECommerce.API  ──depends on──▶  ECommerce.Infrastructure  ──depends on──▶  ECommerce.Application  ──depends on──▶  ECommerce.Domain
```

- **Domain** — entities, enums, and repository interfaces. Zero framework dependencies — no EF Core, no ASP.NET Core.
- **Application** — DTOs, service interfaces, service implementations, validators, mapping profiles. Depends only on Domain.
- **Infrastructure** — EF Core `DbContext`, repository implementations, Identity, JWT token generation, image storage, email. Implements the interfaces Application defines.
- **API** — controllers, middleware, DI composition root. The only layer that knows about HTTP.

This separation means the core business rules (in `Application`) have no idea whether data comes from SQL Server or how a password gets hashed — those are implementation details that live in `Infrastructure` and can be swapped without touching business logic.

## Database Schema

**Core domain — catalog, cart, orders**

![Core database schema](docs/db-diagram-core.png)

**Identity — users, roles, and ASP.NET Core Identity's built-in tables**

![Identity database schema](docs/db-diagram-identity.png)

## Key Design Decisions

A few decisions worth calling out, since they reflect real trade-offs rather than defaults:

- **Orders snapshot, carts don't.** `OrderItem` copies product name, price, discount, and variant details at the moment of checkout — so if a product's price or discount changes later, past orders stay historically accurate. `CartItem`, by contrast, only stores a reference and recalculates price live on every read, since a cart *should* reflect current pricing.
- **Guest carts merge on login.** A cart can exist before login (tracked via a cookie-based guest ID) and is merged into the user's account cart the moment they authenticate — checkout itself always requires a logged-in user.
- **Refresh token rotation.** Every refresh issues a new token and revokes the old one, with the replacement recorded — laying the groundwork for reuse detection (flagging a stolen, already-used token) without requiring it to function correctly today.
- **Restricted order state machine.** Status transitions are validated against an explicit allow-list (e.g., you cannot jump from `Pending` directly to `Delivered`), rather than allowing any status to be set at any time.
- **Stock is checked and deducted at checkout**, not reserved at add-to-cart — a deliberate simplicity trade-off, with the residual race condition on concurrent checkouts acknowledged rather than hidden.

## API Endpoints

Full request/response schemas are available via Swagger at `/swagger` once running. Summary of the main resource groups:

| Resource | Endpoints |
|---|---|
| `Auth` | Register, Login, Refresh, Revoke, Revoke-All, Forgot/Reset Password |
| `Categories` | CRUD, root categories, children lookup |
| `Products` | CRUD (multipart, with variant/image handling), filtered + paginated listing |
| `Discounts` | CRUD, active listing, toggle active status |
| `Genders` | CRUD |
| `Cart` | Get cart, add/update/remove item |
| `Addresses` | CRUD (per-user) |
| `Orders` | Checkout, cancel, admin status change, admin listing (filtered/paginated), customer's own orders, order details |

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or container)

### Setup

```bash
git clone https://github.com/<your-username>/ecommerce-api-dotnet.git
cd ecommerce-api-dotnet
```

1. Update the connection string in `ECommerce.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

2. Set your JWT secret and seed-admin credentials (use user-secrets or environment variables in real deployments — never commit real values):
```json
"Jwt": {
  "Issuer": "ECommerceApi",
  "Audience": "ECommerceClient",
  "SecretKey": "<a long, random value>",
  "AccessTokenExpiryMinutes": 15,
  "RefreshTokenExpiryDays": 7
},
"Seed": {
  "AdminEmail": "admin@ecommerce.com",
  "AdminPassword": "<a strong password>"
}
```

3. Apply migrations:
```bash
dotnet ef database update --project ECommerce.Infrastructure --startup-project ECommerce.API
```

4. Run the API:
```bash
dotnet run --project ECommerce.API
```

5. Browse the API via Swagger at `https://localhost:<port>/swagger`.

## Project Structure

```
ECommerce.sln
src/
├── ECommerce.Domain/          # Entities, enums, repository interfaces — no framework dependencies
├── ECommerce.Application/     # DTOs, service interfaces & implementations, validators, mapping
├── ECommerce.Infrastructure/  # EF Core, Identity, JWT, repositories, external services
└── ECommerce.API/             # Controllers, middleware, DI composition
```

## Roadmap

- [ ] Reviews & Wishlist module
- [ ] Refresh token reuse (theft) detection
- [ ] Optimistic concurrency on stock (`RowVersion`) to close the checkout race condition
- [ ] Payment gateway integration

## License

Distributed under the MIT License. See `LICENSE` for details.

## Contact

**Omar** — .NET Backend Developer

<!-- Add your LinkedIn / email / portfolio link here -->
- LinkedIn: `<your LinkedIn URL>`
- Email: `<your email>`

---

*Built as part of a full-stack .NET training program and extended independently as a portfolio project.*
