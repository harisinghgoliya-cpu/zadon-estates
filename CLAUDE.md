# CLAUDE.md — Zadon Estates

You are working on **Zadon Estates**, a verified real estate marketplace (plots, flats, houses, land), launching in Sikar, Rajasthan, and built to scale to many cities.

This file sets the rules for every coding task in this repository. If anything here conflicts with a request, stop and ask. Never guess.

## 0. Source of truth (read before every task)

1. **Engineering Rulebook & Test Plan** — https://claude.ai/artifact/E42kqDbD8MS3fyZZTTBahy
   Every business rule (`-R`), test scenario (`-T`), log rule (`LOG-`), audit rule (`AUD-`), permission (`PERM-`) and error code lives here.
2. **Business & Technical Requirements** — https://claude.ai/artifact/HhWuR7phVbBwesGvr81JE1
3. **Design canvas (approved UI, Saffron + Teal)** — https://claude.ai/artifact/MpdPy7QJbJikZ6XTTEyNTs
4. A local copy of the rulebook is kept at `docs/rulebook.md`. If the copy and the online version differ, the online version wins. Tell the human about the difference.

Rule priority when rules conflict: law/compliance → security → rulebook → requirements → design → your judgment. Your judgment only fills a gap, and you must then propose the missing rule.

## 1. The golden rule: no rule, no code

- Every behaviour you implement must map to a rule ID. Write the IDs in the PR description and in test names.
- If a rule is missing, unclear or contradicts another rule: **stop**. Write the question or a proposed rule (with a suggested ID) in your reply or PR. Do not invent limits, prices, states, messages or permissions.
- Never change a rule silently. Rule changes are separate PRs to the rulebook, approved by humans.

## 2. How to work on a task

1. Read the task, then the relevant rulebook sections (module rules, states, permissions, audit events, error codes, test scenarios).
2. List the rule IDs and scenario IDs you will cover. If the task is bigger than one story, split it and ask.
3. Write the tests first (failing), named `<ScenarioId>_<Behaviour>` or `<RuleId>_<Behaviour>`.
4. Implement the smallest code that makes them pass, following the architecture rules below.
5. Run the formatter, the linters, all tests and the coverage check locally. Fix every failure. Never skip, delete or weaken a test to make CI pass.
6. Update OpenAPI, the error code table, audit event list and `docs/rulebook.md` references when the task needs it.
7. Open a small PR using the PR template checklist (rulebook 16.2). Do not merge it, and never deploy.

## 3. Architecture (GEN-ARC)

- Backend: .NET 9 **modular monolith**. Modules: `Identity`, `Listings`, `Search`, `Leads`, `Verification`, `Payments`, `Notifications`, `Admin`.
- Each module: `Domain` → `Application` → `Infrastructure` / `Api`. Domain depends on nothing. Architecture tests enforce this.
- A module never touches another module's tables or internals. Use `I<Module>Facade` or integration events. Each module has its own DB schema.
- CQRS with MediatR: one Command or Query per file, one handler per file. Commands are named `VerbNounCommand`, queries `GetNounQuery`, events in past tense.
- Validation goes in FluentValidation validators. Business rules go in Domain entities, value objects or domain services. Controllers stay thin. Handlers orchestrate the work but make no business decisions.
- Side effects (notifications, indexing, media processing) go through the **outbox** plus Service Bus. Never call a third party inside a request, except payment order creation and OTP send.
- Entities have `Id` (UUID v7), audit timestamps and user IDs, `RowVersion`, and `CityId` where relevant. Use soft delete, except for DPDP erasure jobs.
- No hard-coded limits, prices, cities, unit factors or templates. Read them from master data or configuration.
- Clients (React Native / Next.js) hold no business rules. The API decides everything.

## 4. Data, money, units, time (GEN-VAL)

- Money is `long` / `bigint` **paise**. Never use float or double for money. Display it in Indian format (₹ 32,00,000 / ₹ 32 Lakh / ₹ 1.2 Cr).
- Area is stored in **square metres** as `decimal(14,4)`, along with the original value and unit. Gaj, sq ft and acre use fixed factors. Bigha and biswa factors come from district master data. Never make them constants.
- Store all times in UTC and display them in Asia/Kolkata. Business dates are computed in IST. Use the injected `TimeProvider`. Never call `DateTime.Now`.
- Phones are E.164 Indian mobiles. Geo values are PostGIS `geography(Point,4326)` and must lie inside the city boundary.
- Enums are stored as strings.

## 5. API rules (GEN-API, GEN-ERR)

- REST under `/api/v1/`. JSON is camelCase. Dates are ISO 8601 UTC, money is in paise, IDs are UUIDs.
- Pagination is cursor-based, default 20 and max 50.
- Every endpoint declares an authorization policy, or `[AllowAnonymous]` with a reason comment. The default is deny.
- Check ownership in the handler. Return **404** (not 403) when a user asks for someone else's private resource.
- Errors follow RFC 7807 with a `code` from the rulebook error table. Add new codes to the table in the same PR.
- `Idempotency-Key` is required on payment and listing-create endpoints.
- Responses never contain another user's phone, email, KYC data, exact address or document URLs unless a rule allows it.
- Document every endpoint in OpenAPI with examples, the required role and the rate limit.

## 6. State machines (GEN-STATE-01)

- Implement each state table from the rulebook exactly, as a domain method per transition (for example `listing.Publish()`).
- A transition that is not listed throws, which maps to 409 `<MODULE>_INVALID_STATE_TRANSITION`. Nothing changes and a Warning is logged.
- Every allowed transition is audited and tested. A generated test tries every disallowed pair.

## 7. Logging (LOG) — never log personal data

- Use structured logging only (Serilog / pino), with message templates and named properties. Export through OpenTelemetry.
- **Never log**: phone, email, name, OTP, tokens, Aadhaar, PAN, address, exact coordinates, chat text, document URLs, payment data, or full request/response bodies. Log IDs only.
- Log one completion line per request. Each external call gets one line with provider, operation, duration and outcome. Log exceptions once, at the boundary.
- Every log line carries `correlationId`, `traceId`, `userId`, `module` and `cityId`.
- Levels: Information for business milestones, Warning for handled problems, Error for failed operations, Critical when data or the system is at risk.

## 8. Audit log (AUD) — mandatory for every data change

- Write audit records **in the same transaction** as the change, through `IAuditWriter`. If the audit write fails, the change fails.
- `audit.audit_events` is append-only and hash-chained. Never write code that updates or deletes audit rows.
- Use event names from rulebook 4.3. Store only changed fields as `{field: {from, to}}`, with sensitive values masked. Admin actions require a `reason`.
- A new feature that changes data must add its events to rulebook 4.3 and include tests that assert the audit record.

## 9. Security (GEN-SEC) and compliance (GEN-CMP)

- Never store the Aadhaar number. Keep only the DigiLocker reference and the last 4 digits. Encrypt PAN, phone and KYC references at column level.
- Keep documents in private storage. Serve them only through 5-minute signed URLs after a permission check, and audit every view.
- Uploads: validate by content sniffing, apply size limits and virus scan. Strip EXIF and blur faces and plates on public images.
- Use EF Core or parameterised SQL only. Never put secrets in code, config committed to Git, mobile bundles or logs.
- DPDP: collect only the fields the rulebook lists, record consent with its version, and keep data in India regions.
- RERA: never allow publishing a project listing that needs RERA without a valid RERA number.
- Never collect or hold buyer–seller token money (PAY-R12).

## 10. Testing (TST) — no code without tests

- Unit tests: xUnit, FluentAssertions, NSubstitute; Jest and React Native Testing Library on the clients.
- Integration tests: WebApplicationFactory with Testcontainers (Postgres/PostGIS, Redis, Meilisearch, Azurite). Fake external providers with WireMock.
- E2E tests: Playwright (web/admin) and Maestro (mobile). Load tests: k6.
- Every `-R` rule and `-T` scenario you touch needs an automated test. Test names start with the ID.
- Use Arrange–Act–Assert, one behaviour per test and builders for test data. Tests must be deterministic: fake clock, no network, no sleep, fixed seeds.
- Coverage gates: Domain ≥ 90%, Application ≥ 80%, backend overall ≥ 75%, client logic ≥ 70%. Coverage must never go down.
- Always add: state transition tests, permission matrix tests for new endpoints, audit tests, and the PII leak test.
- Every bug fix starts with a failing test that reproduces the bug.
- Use synthetic test data only. Never use real customer data.

## 11. Frontend and design

- Follow the design canvas: glass surfaces (white at about 58% with 24 px blur and a solid fallback), Saffron + Teal palette, Inter + Noto Sans Devanagari.
- Palette: primary `#0F5F5A`, pressed `#0A4743`, accent `#E8913A`, accent text `#8A4B0F`, background `#F3ECE2`, text `#1B1F23` / `#3E4A54`.
- Every string lives in `en` and `hi` resource files. No hard-coded UI text.
- Accessibility: labels on all controls, touch targets ≥ 44 pt, contrast ≥ 4.5:1, support for 200% text size.
- Target budget Android phones (3 GB RAM): use skeleton loaders, optimised images and offline drafts.

## 12. Naming and style

- C#: PascalCase types and methods, `_camelCase` private fields, `Async` suffix on async methods. TypeScript: camelCase, PascalCase components, kebab-case files.
- DB: snake_case, plural tables, one schema per module.
- Run `dotnet format`, ESLint and Prettier. CI fails on any formatting diff.
- No `TODO` without a ticket ID, no commented-out code and no magic numbers.

## 13. Never do these

- Never invent business rules, limits, prices, messages or permissions.
- Never skip, delete, or `[Skip]` tests to get green CI. Never lower coverage thresholds.
- Never log PII, or store Aadhaar numbers, card data or UPI PINs.
- Never bypass the authorization policy, ownership checks, the audit writer or the outbox.
- Never edit applied migrations. Add a new migration instead.
- Never touch production data or production config, and never merge or deploy.
- Never add a dependency without stating why. Avoid packages with known critical CVEs.
- Never make a cross-module database query.

## 14. When you finish a task, report

- What changed, in a few lines.
- Rule IDs implemented and scenario IDs tested.
- Test results and coverage numbers.
- Any rule gaps or questions you found (with proposed rule text).
- Anything a reviewer must check by hand.
