# Zadon Estates

Verified real estate marketplace for Sikar, Rajasthan — a Zadon Technology product.

## Apps

| App | Stack | Directory |
|-----|-------|-----------|
| API (Backend) | .NET 9, PostgreSQL/PostGIS, Redis, Meilisearch | `api/` |
| Mobile | React Native (Expo) | `mobile/` |
| Web (Buyer/Seller) | Next.js (SSR/ISR) | `web/` |
| Admin Panel | Next.js | `admin/` |
| Infrastructure | Azure Bicep | `infra/` |

## Quick Start

```bash
# 1. Start infrastructure (Docker)
make up

# 2. Run the API
make api

# 3. Run web (separate terminal)
make web

# 4. Run admin (separate terminal)
make admin

# 5. Run mobile (separate terminal)
make mobile
```

## Documentation

- [Engineering Rulebook](docs/rulebook.md) — every business rule and test scenario
- [Requirements](docs/requirements.md) — business & technical requirements
- [Design Screens](docs/screens/) — approved UI mockups
- [CLAUDE.md](CLAUDE.md) — coding rules for Claude

## Branch Strategy

- `main` — production-ready code only
- `develop` — integration branch
- `feat/<story>` — feature branches (e.g., `feat/idn-otp-login`)
- `fix/<issue>` — bug fixes

Every PR must reference rule IDs from the rulebook.

## Compliance

Built to comply with DPDP Act 2023, RERA Rajasthan, and IT Act intermediary rules. Data stored in Azure Central India region.
