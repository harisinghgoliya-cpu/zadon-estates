# Zadon Estates — Engineering Rulebook & Test Plan

Dec 1, 2026 · @HariSingh

## 1. How to use this rulebook

Nothing gets built without a rule: every feature, field, state change, log line and test must trace to a rule ID in this document. If a rule is missing, the developer (human or Claude) stops, adds the rule here through a reviewed change, and only then writes code.

**Companion documents:** [Business & Technical Requirements](https://claude.ai/artifact/HhWuR7phVbBwesGvr81JE1) (what to build) · [Glass UI Screens](https://claude.ai/artifact/MpdPy7QJbJikZ6XTTEyNTs) (how it looks) · `CLAUDE.md` in every repo (how Claude must work).

### 1.1 Rule IDs

Every rule has a stable ID used in code comments, test names and PRs.

| Prefix | Area | Example |
| --- | --- | --- |
| GEN | Global engineering | GEN-API-03 |
| LOG | Logging | LOG-07 |
| AUD | Audit log | AUD-04 |
| PERM | Permissions | PERM-12 |
| IDN | Identity & KYC | IDN-R05, IDN-T12 |
| LST | Listings & media | LST-R14 |
| SRC | Search | SRC-T08 |
| LED | Leads, chat, visits | LED-R03 |
| VER | Verification & fraud | VER-R09 |
| PAY | Payments | PAY-T15 |
| NTF | Notifications | NTF-R02 |
| ADM | Admin & master data | ADM-R06 |
| SEC / PRF / L10N / OFF / A11Y | Cross-cutting tests | SEC-T04 |

`-R` = business rule, `-T` = test scenario. Test names reference the scenario ID, for example `LST_T07_Rejects_price_below_minimum`.

### 1.2 Rule priority (when rules conflict)

1. Law and compliance (DPDP, RERA, IT Act, RBI) — section 2.8 and module compliance rules.
2. Security rules (GEN-SEC).
3. This rulebook.
4. Requirements document.
5. Design canvas.
6. Developer judgment — only to fill a gap, and the gap must then be written back here.

### 1.3 Changing a rule

- Rules change only by a PR to this document, approved by the product owner and the tech lead.
- A changed rule gets a new version note: `LST-R14 (v2, 2027-01-10): max photos 20 → 25`.
- Tests for the old behaviour are updated in the same PR as the code change.

## 2. Global engineering rules

### 2.1 Architecture (GEN-ARC)

| ID | Rule |
| --- | --- |
| GEN-ARC-01 | Backend is a .NET 9 modular monolith. Modules: Identity, Listings, Search, Leads, Verification, Payments, Notifications, Admin. Each module = `Domain`, `Application`, `Infrastructure`, `Api` projects. |
| GEN-ARC-02 | Dependency direction: Api → Application → Domain. Infrastructure implements Application interfaces. Domain references nothing else. Enforced by an architecture test (NetArchTest). |
| GEN-ARC-03 | A module never reads another module's tables. Cross-module calls go through a public interface (`I<Module>Facade`) or an integration event. Enforced by architecture test + separate DB schemas (`identity.*`, `listings.*` …). |
| GEN-ARC-04 | Every write is a Command, every read is a Query (MediatR). One handler per file. Handlers contain no HTTP or EF-specific code. |
| GEN-ARC-05 | Validation happens in FluentValidation validators attached to commands, never inside controllers. |
| GEN-ARC-06 | Business rules live in the Domain (entities, value objects, domain services). Handlers orchestrate; they do not decide. |
| GEN-ARC-07 | Side effects (email, push, search indexing, image processing) run asynchronously through the outbox pattern + Service Bus. A request never waits on a third-party call except payment order creation and OTP send. |
| GEN-ARC-08 | All entities carry `Id` (UUID v7), `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `RowVersion` (optimistic concurrency), and where multi-city applies, `CityId`. |
| GEN-ARC-09 | Soft delete (`IsDeleted`, `DeletedAt`, `DeletedBy`) for business data. Hard delete only for DPDP erasure jobs (IDN-R14). |
| GEN-ARC-10 | Configuration (limits, prices, feature flags, city lists) comes from the Admin master data or app settings — never hard-coded numbers in handlers. |
| GEN-ARC-11 | Mobile and web clients contain no business rules other than input hints; the API is the source of truth for every rule. |

### 2.2 Naming and code style (GEN-NAM)

| ID | Rule |
| --- | --- |
| GEN-NAM-01 | C#: PascalCase types/methods, camelCase locals, `_camelCase` private fields, `Async` suffix on async methods. TypeScript: camelCase, PascalCase components, kebab-case file names. |
| GEN-NAM-02 | Commands: `VerbNounCommand` (`CreateListingCommand`). Queries: `GetNounQuery` / `SearchNounQuery`. Events: past tense (`ListingPublished`). |
| GEN-NAM-03 | Database: snake\_case tables and columns, plural table names, schema per module. |
| GEN-NAM-04 | No abbreviations except approved domain terms: `Kyc`, `Rera`, `Dlc`, `Otp`, `Gaj`, `Bigha`. |
| GEN-NAM-05 | Formatting is automatic: `dotnet format`, ESLint + Prettier. CI fails on any diff. |
| GEN-NAM-06 | No `TODO` without a ticket ID. No commented-out code. No magic numbers. |

### 2.3 API conventions (GEN-API)

| ID | Rule |
| --- | --- |
| GEN-API-01 | REST, JSON, base path `/api/v1/`. Resources plural (`/listings`, `/leads/{id}/messages`). |
| GEN-API-02 | Versioning in the URL. A breaking change = new version; the old version stays live for 6 months minimum (mobile apps update slowly). |
| GEN-API-03 | JSON is camelCase. Dates are ISO 8601 UTC (`2026-12-01T03:14:10Z`). Money is integer paise (`amountPaise: 3200000000`). IDs are UUID strings. |
| GEN-API-04 | Lists are paginated with cursor (`?cursor=&limit=`), default 20, max 50. Response: `{ items, nextCursor }`. |
| GEN-API-05 | Every mutating request accepts an `Idempotency-Key` header; payments and listing creation require it. Same key within 24 h returns the first response. |
| GEN-API-06 | Errors use RFC 7807 Problem Details: `{ type, title, status, code, detail, traceId, errors[] }`. `code` is from the error code table (2.4). |
| GEN-API-07 | Status codes: 200/201/204 success; 400 validation; 401 not signed in; 403 not allowed; 404 not found or not visible to caller; 409 conflict/state; 422 business rule; 429 rate limit; 500 never intentionally. |
| GEN-API-08 | Every endpoint is documented in OpenAPI with examples, required role and rate limit. Undocumented endpoints fail CI. |
| GEN-API-09 | Rate limits per user + per IP (defaults: 60 req/min reads, 20 req/min writes, OTP rules in IDN-R03). |
| GEN-API-10 | Responses never include another user's phone, email, KYC data or exact address unless a rule explicitly allows it (LED-R04). |

### 2.4 Error codes (GEN-ERR)

Format `MODULE_REASON`, stable forever, translated messages in Hindi and English on the client.

| Code | HTTP | Meaning |
| --- | --- | --- |
| COMMON\_VALIDATION\_FAILED | 400 | One or more fields invalid; details in `errors[]` |
| COMMON\_UNAUTHENTICATED | 401 | Missing/expired token |
| COMMON\_FORBIDDEN | 403 | Role or ownership check failed |
| COMMON\_NOT\_FOUND | 404 | Resource missing or hidden |
| COMMON\_CONFLICT\_VERSION | 409 | RowVersion mismatch (someone else saved first) |
| COMMON\_RATE\_LIMITED | 429 | Too many requests |
| IDN\_OTP\_INVALID / IDN\_OTP\_EXPIRED / IDN\_OTP\_LOCKED | 422 / 422 / 429 | OTP problems |
| IDN\_KYC\_REQUIRED | 422 | Action needs KYC (IDN-R08) |
| IDN\_RERA\_INVALID | 422 | RERA number format or lookup failed |
| LST\_INVALID\_STATE\_TRANSITION | 409 | Listing state change not allowed |
| LST\_QUOTA\_EXCEEDED | 422 | Plan listing limit reached |
| LST\_DUPLICATE\_SUSPECTED | 409 | Duplicate detection hit (LST-R20) |
| LST\_MEDIA\_REJECTED | 422 | File type/size/content failed |
| LED\_SELF\_CONTACT | 422 | User contacting own listing |
| LED\_BLOCKED | 403 | One party blocked the other |
| VER\_EVIDENCE\_MISSING | 422 | Verification step lacks required evidence |
| PAY\_SIGNATURE\_INVALID | 400 | Gateway webhook signature failed |
| PAY\_AMOUNT\_MISMATCH | 422 | Paid amount ≠ order amount |
| PAY\_ALREADY\_PROCESSED | 409 | Duplicate payment event |

New codes are added to this table in the same PR that introduces them.

### 2.5 Validation, units, money and time (GEN-VAL)

| ID | Rule |
| --- | --- |
| GEN-VAL-01 | All text inputs are trimmed, Unicode-normalised (NFC), and length-checked on the server. HTML is stripped from all user text. |
| GEN-VAL-02 | Phone numbers stored in E.164 (`+91XXXXXXXXXX`); only Indian mobiles (`+91` followed by 6–9 and 9 more digits) at launch. |
| GEN-VAL-03 | Money stored as `bigint` paise. Display in Indian format (₹ 32,00,000 / ₹ 32 Lakh / ₹ 1.2 Cr). Never use floating point for money. |
| GEN-VAL-04 | Area stored in square metres as `decimal(14,4)`; the original unit and value the user typed are stored too. Conversions: 1 gaj = 1 sq yd = 0.83612736 sq m; 1 sq ft = 0.09290304 sq m; 1 acre = 4046.8564224 sq m. Bigha and biswa are configured per district in master data (they differ by region) — never hard-coded. |
| GEN-VAL-05 | All timestamps stored in UTC; displayed in Asia/Kolkata. Business dates (expiry, visit date) are computed in Asia/Kolkata. |
| GEN-VAL-06 | Geo points stored as PostGIS `geography(Point, 4326)`. Points must fall inside the city's boundary polygon. |
| GEN-VAL-07 | Enum values are stored as strings, never integers. |

### 2.6 Localisation (GEN-L10N)

| ID | Rule |
| --- | --- |
| GEN-L10N-01 | Every user-facing string lives in resource files (`en`, `hi`); no hard-coded UI text. CI fails if a key is missing in either language. |
| GEN-L10N-02 | Master data (cities, colonies, property types) has `name_en` and `name_hi`. |
| GEN-L10N-03 | Search accepts Hindi, English and Hinglish spellings (SRC-R03). |
| GEN-L10N-04 | Numbers can be shown in Indian grouping; dates as `1 Dec 2026` / `1 दिसंबर 2026`. |

### 2.7 Security (GEN-SEC)

| ID | Rule |
| --- | --- |
| GEN-SEC-01 | Every endpoint is deny-by-default: it must declare a policy (`[Authorize(Policy=...)]`) or `[AllowAnonymous]` with a reason comment. Architecture test enforces this. |
| GEN-SEC-02 | Ownership is checked in the handler for every resource access (user can only edit own listing, see own leads). |
| GEN-SEC-03 | Access tokens: JWT, 15 min life. Refresh tokens: 30 days, rotating, stored hashed, revoked on logout. Max 5 active devices per user; signing in on a 6th revokes the oldest. |
| GEN-SEC-04 | Secrets only in Azure Key Vault / CI secrets. Never in code, config files in Git, mobile bundles or logs. Secret scanning in CI. |
| GEN-SEC-05 | Sensitive fields (PAN, phone, KYC references, bank details) encrypted at column level; Aadhaar number is never stored — only the DigiLocker reference and last 4 digits. |
| GEN-SEC-06 | Documents (patta, registry, KYC) are stored in a private container; access only by signed URL valid 5 min, issued after a permission check, and every access is audited (AUD). |
| GEN-SEC-07 | Uploads: allow-list of MIME types checked by content sniffing, not extension; max sizes per type; virus scan before the file becomes visible. |
| GEN-SEC-08 | All SQL through EF Core / parameters. Raw SQL needs tech-lead approval and a test. |
| GEN-SEC-09 | CORS allows only Zadon Estates domains. Security headers (HSTS, CSP, X-Content-Type-Options) on all web responses. |
| GEN-SEC-10 | Dependencies scanned (Dependabot + `dotnet list package --vulnerable`, `npm audit`); critical CVEs block release. |

### 2.8 Compliance (GEN-CMP)

| ID | Rule |
| --- | --- |
| GEN-CMP-01 | DPDP: collect only fields listed in this rulebook; each field has a purpose. Consent is recorded with version and timestamp (IDN-R11). |
| GEN-CMP-02 | Data stays in Azure India regions. Third parties receive only the minimum data needed (e.g. SMS provider gets phone + template, nothing else). |
| GEN-CMP-03 | RERA: a listing in a project that needs RERA registration cannot be published without a valid RERA number (LST-R09). RERA number and QR are shown on the listing. |
| GEN-CMP-04 | IT Act: grievance officer contact is visible in the app; takedown requests acted on within the legal timeline and audited. |
| GEN-CMP-05 | Disclaimers shown wherever DLC rates, price estimates or verification levels appear: informational, not a legal guarantee. |

## 3. Logging standard (LOG)

Logs are for operating the system (debugging, alerts, performance). They are not the audit trail (section 4) and must never contain personal data.

### 3.1 Rules

| ID | Rule |
| --- | --- |
| LOG-01 | Structured logging only (Serilog on .NET, pino on Node/Next.js, a shared logger wrapper on mobile). Message templates with named properties — never string concatenation. |
| LOG-02 | Every log entry is exported via OpenTelemetry to Application Insights; traces and logs share `traceId`. |
| LOG-03 | Every request gets a `correlationId` (from header `X-Correlation-Id` or generated). It is returned in the response, passed to Service Bus messages and outbound HTTP calls. |
| LOG-04 | Never log: phone numbers, emails, names, OTPs, tokens, passwords, Aadhaar/PAN, addresses, exact coordinates, chat message text, document URLs, payment card or UPI data, full request/response bodies. Use IDs instead (`userId`, `listingId`). A redaction enricher masks known patterns as a safety net, and a unit test feeds sample PII and asserts it is masked. |
| LOG-05 | Log levels are used exactly as in 3.2. Production minimum level = Information; Debug only via a time-limited feature flag. |
| LOG-06 | Every handled request logs one completion line: method, route template (not raw URL), status, duration ms, userId (if any), role, cityId. |
| LOG-07 | Every external call (SMS, WhatsApp, payment gateway, maps, KYC, AI) logs provider, operation, duration, outcome, provider reference — no payload. |
| LOG-08 | Every exception is logged once, at the boundary (global exception middleware / message handler), with stack trace. Handlers do not catch-and-log-and-rethrow. |
| LOG-09 | Background jobs log start, end, items processed, failures, duration. |
| LOG-10 | Mobile app: crashes and non-fatal errors to Crashlytics/Sentry with app version, OS, device model, screen name; no PII; user identified by `userId` only. |
| LOG-11 | Retention: 30 days hot in App Insights, 90 days in archive storage, then deleted. |
| LOG-12 | Alerts (to on-call via email/WhatsApp/Teams): error rate > 2% for 5 min, p95 latency > 1 s for 10 min, any payment webhook failure, OTP provider failure rate > 10%, job failure, health check down 2 min. |

### 3.2 Log levels

| Level | Use for | Example |
| --- | --- | --- |
| Trace | Never in production | — |
| Debug | Diagnostic detail, off in prod by default | Search query plan chosen |
| Information | Normal business milestones | `Listing {ListingId} published by {UserId}` |
| Warning | Unexpected but handled; user may be affected | OTP provider fallback used; retry 2 of 3 |
| Error | Operation failed; needs a look | Payment webhook could not be matched to an order |
| Critical | System or data at risk | Database unreachable; audit write failed |

### 3.3 Required fields on every log entry

`timestamp` (UTC) · `level` · `messageTemplate` · `service` · `environment` · `version` (git SHA) · `correlationId` · `traceId` · `spanId` · `userId` (or `anonymous`) · `module` · `cityId` (when known).

## 4. Audit log specification (AUD)

The audit log is the legal record of who did what to which data, and when. It is separate from technical logs, kept longer, and can never be edited.

### 4.1 Rules

| ID | Rule |
| --- | --- |
| AUD-01 | Audit records are written in the same database transaction as the change they describe (via an `IAuditWriter` called from the domain event dispatcher). If the audit write fails, the business change fails. |
| AUD-02 | The `audit.audit_events` table is append-only: the application DB user has INSERT and SELECT only — no UPDATE or DELETE. Enforced by DB grants and a test. |
| AUD-03 | Each record carries `prev_hash` and `hash` (SHA-256 of the record + previous hash) to make tampering detectable. A nightly job verifies the chain and raises a Critical alert on a break. |
| AUD-04 | Before/after values are stored as JSON diffs of changed fields only. Sensitive fields are stored masked (`PAN: ****1234F`). |
| AUD-05 | Audit records are readable only by Super Admin and Compliance roles via the admin panel (filter by actor, entity, action, date). Reading the audit log is itself audited. |
| AUD-06 | Retention: 8 years (covers tax/legal record needs), archived to immutable (WORM) blob storage after 1 year. DPDP erasure replaces personal identifiers with a pseudonym but keeps the event. |
| AUD-07 | A new feature that changes data or exposes sensitive data must add its events to 4.3 in the same PR. Missing audit = PR rejected. |

### 4.2 Audit record schema

| Field | Type | Notes |
| --- | --- | --- |
| id | uuid v7 | Time-ordered |
| occurred\_at | timestamptz | UTC |
| actor\_id | uuid / null | Null for system jobs |
| actor\_type | text | user, admin, verifier, system, webhook |
| actor\_role | text | Role at the time of action |
| action | text | From 4.3, e.g. `LISTING_PUBLISHED` |
| entity\_type | text | listing, user, lead, payment… |
| entity\_id | uuid |  |
| city\_id | uuid / null |  |
| changes | jsonb | `{ field: { from, to } }`, masked per AUD-04 |
| reason | text / null | Required for admin actions (reject, suspend, refund) |
| ip\_hash | text | SHA-256 of IP + daily salt |
| device\_id | text / null | App installation ID |
| correlation\_id | text | Links to technical logs |
| prev\_hash, hash | text | AUD-03 |

### 4.3 Events that must be audited

| Area | Events |
| --- | --- |
| Identity | USER\_REGISTERED, USER\_SIGNED\_IN, USER\_SIGNED\_OUT\_ALL, ROLE\_ADDED, ROLE\_REMOVED, PROFILE\_UPDATED, CONSENT\_GIVEN, CONSENT\_WITHDRAWN, KYC\_SUBMITTED, KYC\_APPROVED, KYC\_REJECTED, RERA\_VERIFIED, ACCOUNT\_SUSPENDED, ACCOUNT\_REINSTATED, ACCOUNT\_DELETION\_REQUESTED, ACCOUNT\_ERASED, DATA\_EXPORTED |
| Listings | LISTING\_CREATED, LISTING\_SUBMITTED, LISTING\_PUBLISHED, LISTING\_REJECTED, LISTING\_EDITED (price changes always), LISTING\_PAUSED, LISTING\_SOLD, LISTING\_EXPIRED, LISTING\_RENEWED, LISTING\_REMOVED\_BY\_ADMIN, LISTING\_BOOSTED |
| Documents | DOCUMENT\_UPLOADED, DOCUMENT\_VIEWED (who opened it), DOCUMENT\_DELETED |
| Leads | CONTACT\_REVEALED (phone shown to buyer), LEAD\_ASSIGNED, USER\_BLOCKED, CHAT\_REPORTED |
| Verification | VERIFICATION\_REQUESTED, VERIFICATION\_ASSIGNED, VISIT\_CHECKED\_IN, VERIFICATION\_APPROVED, VERIFICATION\_REJECTED, FRAUD\_FLAG\_RAISED, FRAUD\_FLAG\_CLEARED |
| Payments | ORDER\_CREATED, PAYMENT\_CAPTURED, PAYMENT\_FAILED, REFUND\_INITIATED, REFUND\_COMPLETED, SUBSCRIPTION\_STARTED, SUBSCRIPTION\_RENEWED, SUBSCRIPTION\_CANCELLED, INVOICE\_ISSUED, COUPON\_APPLIED |
| Admin | ADMIN\_SIGNED\_IN, MASTER\_DATA\_CHANGED, DLC\_RATE\_CHANGED, PRICE\_PLAN\_CHANGED, FEATURE\_FLAG\_CHANGED, ADMIN\_ROLE\_GRANTED, ADMIN\_ROLE\_REVOKED, AUDIT\_LOG\_VIEWED, DATA\_EXPORT\_RUN, TAKEDOWN\_ACTIONED |

## 5. Roles and permissions (PERM)

### 5.1 Roles

| Role | Who | How it is granted |
| --- | --- | --- |
| Guest | Not signed in | Default |
| Buyer | Any signed-in user | On sign-up |
| Owner | User who lists own property | On first listing |
| Agent | Broker / dealer | Self-select + KYC + RERA (IDN-R09) |
| Builder | Developer / colonizer | Self-select + KYC + company docs |
| Field Verifier | Zadon staff doing site visits | Admin grants |
| Legal Executive | Zadon staff checking documents | Admin grants |
| Support | Customer support | Admin grants |
| City Admin | Manages one city | Super Admin grants, scoped to `cityId` |
| Super Admin | Platform owner | Founder only; max 3 people |
| Compliance | Audit + grievance | Super Admin grants |

PERM-01: one user can hold several customer roles (Buyer + Owner + Agent). Staff roles are only on staff accounts with company email and mandatory 2FA. PERM-02: every permission check uses the policy names in 5.2; no role-name checks scattered in code.

### 5.2 Permission matrix

Y = allowed · Own = only own records · City = only own city · — = not allowed

| Action | Guest | Buyer | Owner | Agent | Builder | Verifier | Legal | Support | City Admin | Super Admin |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Browse/search listings | Y | Y | Y | Y | Y | Y | Y | Y | Y | Y |
| View contact (masked call/chat) | — | Y | Y | Y | Y | — | — | — | — | — |
| Save listing, alerts | — | Y | Y | Y | Y | — | — | — | — | — |
| Create listing | — | — | Own | Own | Own | — | — | — | — | — |
| Edit/pause/mark sold | — | — | Own | Own | Own | — | — | — | City | Y |
| Approve/reject listing | — | — | — | — | — | — | — | — | City | Y |
| Upload property documents | — | — | Own | Own | Own | — | — | — | — | — |
| View property documents | — | — | Own | Own | Own | Assigned | Assigned | — | City | Y |
| Lead inbox / CRM | — | — | Own | Own | Own | — | — | — | — | — |
| Perform site verification | — | — | — | — | — | Assigned | — | — | — | — |
| Approve document verification | — | — | — | — | — | — | Assigned | — | City | Y |
| Buy boost / subscription | — | — | Own | Own | Own | — | — | — | — | — |
| Issue refund | — | — | — | — | — | — | — | — | City (≤ ₹5,000) | Y |
| View user profile (masked) | — | — | — | — | — | — | — | Y | City | Y |
| View KYC details | — | — | — | — | — | — | Y | — | City | Y |
| Suspend user | — | — | — | — | — | — | — | — | City | Y |
| Edit master data / DLC rates | — | — | — | — | — | — | — | — | City | Y |
| Edit price plans, feature flags | — | — | — | — | — | — | — | — | — | Y |
| View audit log | — | — | — | — | — | — | — | — | — | Y (+ Compliance) |
| Grant staff roles | — | — | — | — | — | — | — | — | — | Y |

"Assigned" = only records the task queue assigned to that staff member. PERM-03: every row of this matrix has an automated authorization test (allowed role succeeds, every other role gets 403/404).

## 6. Module: Identity & KYC (IDN)

### 6.1 Business rules

| ID | Rule |
| --- | --- |
| IDN-R01 | Sign-in is by phone OTP (primary) or Google/Apple (must still verify a phone before contacting or listing). |
| IDN-R02 | OTP: 6 digits, valid 5 min, single use, stored hashed. |
| IDN-R03 | OTP limits: max 3 sends per phone per 15 min, 10 per day; max 5 wrong attempts per OTP, then that phone is locked 30 min (IDN\_OTP\_LOCKED). Resend button enabled after 30 s. |
| IDN-R04 | A phone number belongs to exactly one account. Changing phone needs OTP on both old and new number (or support-assisted with KYC). |
| IDN-R05 | Profile: name 2–60 chars (letters, spaces, `.` `'`), optional email (verified by link), preferred language `hi`/`en`, home city. |
| IDN-R06 | Agent/Builder profile: business name, office address, service cities (≥ 1), logo (optional), RERA number (Agent mandatory; Builder per project). |
| IDN-R07 | KYC via DigiLocker (Aadhaar) + PAN verification. Name match score between Aadhaar, PAN and profile ≥ 80% (fuzzy), else manual review by Legal. |
| IDN-R08 | KYC is required before: becoming Agent/Builder, any paid purchase above ₹5,000, requesting document verification, and listing more than 2 properties as an Owner. |
| IDN-R09 | RERA agent number format checked by regex from master data (state-specific). Agent status = `Pending RERA check` until Legal confirms on the Raj-RERA portal; until then listings show "RERA check pending". |
| IDN-R10 | Sessions: max 5 devices (GEN-SEC-03). "Sign out of all devices" available in settings. |
| IDN-R11 | Consent screen shown at sign-up (privacy notice version, purposes: account, contact sharing, marketing (optional)). Consent records are immutable; withdrawal stops the related processing within 24 h. |
| IDN-R12 | Suspended users cannot sign in; their listings are hidden; open chats show "user unavailable". |
| IDN-R13 | Account deletion request: 7-day cooling period (user can cancel), then erasure job. Active paid subscriptions must be cancelled first. |
| IDN-R14 | Erasure: personal data removed or pseudonymised; listings removed; invoices kept (legal requirement) with name retained only on the invoice record; audit kept with pseudonym (AUD-06). |
| IDN-R15 | Data export (DPDP right to access): JSON + PDF of profile, listings, leads, payments within 72 h. |

### 6.2 KYC states

| From | Event | To | Who |
| --- | --- | --- | --- |
| NotStarted | User submits DigiLocker + PAN | Submitted | User |
| Submitted | Auto-match ≥ 80% | Approved | System |
| Submitted | Auto-match < 80% or provider error | ManualReview | System |
| ManualReview | Legal approves | Approved | Legal Executive |
| ManualReview | Legal rejects (reason required) | Rejected | Legal Executive |
| Rejected | User resubmits (max 3 times / 30 days) | Submitted | User |
| Approved | Fraud confirmed / documents revoked | Revoked | City Admin / Super Admin |

GEN-STATE-01 (applies to every state table in this rulebook): a transition not listed is rejected with 409 `<MODULE>_INVALID_STATE_TRANSITION` (e.g. `IDN_INVALID_STATE_TRANSITION`), nothing is changed, and a Warning is logged. Every listed transition is audited and has at least one test.

### 6.3 Test scenarios

| ID | Scenario | Type | Expected result |
| --- | --- | --- | --- |
| IDN-T01 | Valid Indian mobile requests OTP | Positive | 200, SMS queued, OTP hash stored, expires in 5 min |
| IDN-T02 | Non-Indian number / 9-digit number / letters | Negative | 400 COMMON\_VALIDATION\_FAILED |
| IDN-T03 | 4th OTP request within 15 min | Negative | 429 COMMON\_RATE\_LIMITED |
| IDN-T04 | Correct OTP within 5 min | Positive | Tokens issued, USER\_SIGNED\_IN audited |
| IDN-T05 | Correct OTP after 5 min | Negative | 422 IDN\_OTP\_EXPIRED |
| IDN-T06 | Same OTP used twice | Negative | Second call 422 IDN\_OTP\_INVALID |
| IDN-T07 | 5 wrong OTPs | Negative | Locked 30 min, 429 IDN\_OTP\_LOCKED, Warning log without phone |
| IDN-T08 | Refresh token reused after rotation | Security | All sessions of that device revoked, 401 |
| IDN-T09 | Sign-in on 6th device | Edge | Oldest device session revoked |
| IDN-T10 | Name with Hindi script (हरि सिंह) | Positive | Saved, displayed correctly |
| IDN-T11 | Name with `<script>` or emoji-only | Negative | 400 |
| IDN-T12 | KYC names match 92% | Positive | Approved automatically, KYC\_APPROVED audited |
| IDN-T13 | KYC names match 60% | Edge | ManualReview; Legal queue item created |
| IDN-T14 | DigiLocker timeout | Integration | ManualReview or retry prompt; no partial data saved |
| IDN-T15 | Owner tries 3rd listing without KYC | Negative | 422 IDN\_KYC\_REQUIRED |
| IDN-T16 | Agent without RERA number | Negative | 400 on agent upgrade |
| IDN-T17 | Aadhaar number appears anywhere in DB, logs or API | Security | Never; only reference + last 4 (scan test) |
| IDN-T18 | Suspended user signs in | Negative | 403, listings hidden from search |
| IDN-T19 | Deletion requested then cancelled on day 5 | Edge | Account active, nothing erased |
| IDN-T20 | Deletion completes on day 7 | Positive | PII erased, invoices kept, audit pseudonymised |
| IDN-T21 | Data export request | Positive | Files ready ≤ 72 h, DATA\_EXPORTED audited |
| IDN-T22 | Consent withdrawn for marketing | Positive | No marketing messages after 24 h; transactional still sent |
| IDN-T23 | Two parallel profile updates | Concurrency | One succeeds, other 409 COMMON\_CONFLICT\_VERSION |

## 7. Module: Listings & Media (LST)

### 7.1 Business rules — creating a listing

| ID | Rule |
| --- | --- |
| LST-R01 | Listing types: Plot, Flat, House, Villa, BuilderFloor, AgriculturalLand, CommercialLand, IndustrialLand, Shop, Office, Warehouse (commercial types behind feature flag in MVP). Purpose: Sale (MVP), Rent (P2). |
| LST-R02 | Required for all: type, purpose, city, locality (from master data), map pin inside city boundary, area value + unit, total price, posted-by type (Owner/Agent/Builder), at least 3 photos, title (auto-generated, editable 10–80 chars), description 30–2,000 chars. |
| LST-R03 | Plot fields: length × width (optional), facing (N/S/E/W/NE/NW/SE/SW), corner (bool), road width ft (5–200), boundary wall (bool), approval authority (Nagar Parishad / UIT / JDA / Gram Panchayat / RIICO / Not approved), patta type, gated colony (bool). |
| LST-R04 | Flat/House fields: BHK 1–10, bathrooms 1–10, floor / total floors (floor ≤ total), furnishing, age (new/under construction/years), possession date (required if under construction), parking count, carpet and/or built-up area. |
| LST-R05 | Agricultural land fields: khasra number(s), area in bigha/biswa/acre, irrigation source, road access (bool + width), land-use status (Agricultural / 90A converted / In process), tehsil, village. |
| LST-R06 | Area limits (in sq m, converted): Plot 20–50,000; Flat 15–2,000; Land 100–5,000,000. Outside limits → 400 with field error. |
| LST-R07 | Price limits: ₹50,000 to ₹500 crore. Computed price per unit (per gaj for plots, per sq ft for flats, per bigha for land) is stored and shown. |
| LST-R08 | Price sanity: if price per unit < 30% or > 300% of the locality median (when ≥ 10 data points exist), listing goes to manual review with flag `PRICE_OUTLIER`; user is told "price looks unusual, our team will check". |
| LST-R09 | RERA: Builder listings in a project with plotted/apartment area > 500 sq m or > 8 units need a RERA project number (regex + Legal check). Without it the listing cannot be submitted. |
| LST-R10 | Contact preference: chat only / chat + masked call / chat + call + WhatsApp. Real phone number is never in the listing payload. |
| LST-R11 | Description and title are scanned: phone numbers, emails, URLs and abusive words are removed/blocked (stops bypassing masked contact). |

### 7.2 Business rules — media

| ID | Rule |
| --- | --- |
| LST-R12 | Photos: JPEG/PNG/HEIC/WebP, 3–20 per listing, each ≤ 15 MB, min 800 × 600 px. Videos: MP4/MOV, max 2, each ≤ 100 MB and ≤ 2 min. |
| LST-R13 | Processing pipeline (async): virus scan → strip EXIF (keep capture time + GPS only in private metadata) → face and number-plate blur → resize (320, 640, 1280, 1920 px) → WebP/AVIF → watermark → perceptual hash (for duplicates). |
| LST-R14 | A listing cannot be published until all its media finished processing successfully. Failed items are shown to the user with a reason. |
| LST-R15 | Media order is user-defined; first photo = cover. Cover must be an exterior/plot photo (AI check is advisory only, never blocks). |
| LST-R16 | Documents (patta, registry, jamabandi, layout approval, NOC): PDF/JPEG/PNG, ≤ 20 MB each, private storage, never public (GEN-SEC-06). |

### 7.3 Business rules — lifecycle and limits

| ID | Rule |
| --- | --- |
| LST-R17 | Listing lifecycle follows the state table in 7.4 only. |
| LST-R18 | A live listing expires 60 days after publish or last renewal; reminders at 7 and 1 day before. Renewal is free and resets the 60 days. |
| LST-R19 | Quotas: Owner 3 live listings (free); Agent/Builder by plan (master data). Exceeding → 422 LST\_QUOTA\_EXCEEDED. |
| LST-R20 | Duplicate detection before submit: same city + location within 30 m + area within ±5% + same type, or ≥ 3 photos with matching perceptual hash → 409 LST\_DUPLICATE\_SUSPECTED; user may proceed with a declaration, listing goes to review. |
| LST-R21 | Edits to a Live listing: price, description, photos and contact preference apply immediately (re-scanned); changes to type, location or area send it back to InReview. Every price change is stored in price history (shown as "price reduced" badge on decrease). |
| LST-R22 | Mark as Sold requires choosing: sold via Zadon Estates / sold elsewhere / withdrawn. Sold listings stay visible 7 days with a "Sold" ribbon, then archive. |
| LST-R23 | Admin removal requires a reason code (fraud, duplicate, wrong info, legal request, policy) and notifies the owner. |
| LST-R24 | Views are counted once per user/device per listing per 24 h. |

### 7.4 Listing states

| From | Event | To | Who |
| --- | --- | --- | --- |
| — | Save draft | Draft | Owner/Agent/Builder |
| Draft | Submit (all LST-R02–R16 pass) | InReview | Owner/Agent/Builder |
| Draft | Delete | Deleted | Owner/Agent/Builder |
| InReview | Auto-approve (trusted user, no flags) or reviewer approves | Live | System / City Admin |
| InReview | Reviewer rejects (reason code) | Rejected | City Admin |
| Rejected | Edit and resubmit | InReview | Owner/Agent/Builder |
| Live | Pause | Paused | Owner/Agent/Builder |
| Paused | Resume (within expiry) | Live | Owner/Agent/Builder |
| Live | Major edit (LST-R21) | InReview | Owner/Agent/Builder |
| Live / Paused | Expiry date reached | Expired | System |
| Expired | Renew | InReview (if > 90 days old) / Live | Owner/Agent/Builder |
| Live / Paused | Mark sold | Sold | Owner/Agent/Builder |
| Sold | 7 days pass | Archived | System |
| Any except Deleted | Admin removal | Removed | City Admin / Super Admin |

Trusted user (for auto-approve) = KYC approved, ≥ 3 previously approved listings, no fraud flags in 90 days.

### 7.5 Test scenarios

| ID | Scenario | Type | Expected result |
| --- | --- | --- | --- |
| LST-T01 | Create plot listing with all required fields | Positive | Draft created, LISTING\_CREATED audited |
| LST-T02 | Submit without photos | Negative | 400, field error `media` |
| LST-T03 | Submit with 2 photos | Boundary | 400 (min 3) |
| LST-T04 | Submit with 20 photos / 21 photos | Boundary | 20 accepted, 21 rejected |
| LST-T05 | 200 gaj entered → stored sq m | Unit | 167.2255 sq m; displayed back as 200 gaj |
| LST-T06 | Bigha conversion for Sikar district | Unit | Uses master-data factor, not a constant |
| LST-T07 | Price ₹49,999 / ₹50,000 | Boundary | Rejected / accepted |
| LST-T08 | Price per gaj 20% of locality median | Business | Goes to InReview with PRICE\_OUTLIER flag |
| LST-T09 | Map pin outside Sikar boundary | Negative | 400, field error `location` |
| LST-T10 | Flat with floor 5 of total 4 | Negative | 400 |
| LST-T11 | Under-construction flat without possession date | Negative | 400 |
| LST-T12 | Builder project without RERA number | Compliance | Submit blocked, 422 |
| LST-T13 | Description contains phone number "98290 12345" | Security | Number removed/blocked; user warned |
| LST-T14 | Upload .exe renamed to .jpg | Security | Rejected by content sniffing, LST\_MEDIA\_REJECTED |
| LST-T15 | Photo with face and car plate | Media | Published version blurred; original never public |
| LST-T16 | EXIF GPS in uploaded photo | Privacy | Removed from public file |
| LST-T17 | Submit while one photo still processing | State | Blocked until processing done |
| LST-T18 | Owner creates 4th live listing | Negative | 422 LST\_QUOTA\_EXCEEDED |
| LST-T19 | Same plot posted by second agent (30 m, ±3% area) | Duplicate | 409 LST\_DUPLICATE\_SUSPECTED |
| LST-T20 | Price decreased on live listing | Positive | Live immediately, price history row, "price reduced" badge, saved-search users notified |
| LST-T21 | Location changed on live listing | State | Back to InReview |
| LST-T22 | Pause → resume | State | Live again, expiry unchanged |
| LST-T23 | Every transition in 7.4 | State | Allowed ones succeed + audited |
| LST-T24 | Transitions not in 7.4 (e.g. Draft → Sold) | State | 409 LST\_INVALID\_STATE\_TRANSITION |
| LST-T25 | Expiry job at day 60 | Job | Status Expired, notification sent, hidden from search |
| LST-T26 | Another user edits my listing via API | Security | 404 (not 403, to avoid revealing existence) |
| LST-T27 | Listing JSON for buyer | Privacy | No phone, no exact owner address, no document URLs |
| LST-T28 | Two tabs edit same listing | Concurrency | Second save 409 COMMON\_CONFLICT\_VERSION |
| LST-T29 | Same view by same user twice in 24 h | Business | Counted once |
| LST-T30 | Create with same Idempotency-Key twice | Reliability | One listing created, same response returned |

## 8. Module: Search & Discovery (SRC)

### 8.1 Business rules

| ID | Rule |
| --- | --- |
| SRC-R01 | Only listings in state Live (and Sold within 7 days, shown last with ribbon) are searchable. Listings of suspended users are excluded. |
| SRC-R02 | Index is updated from listing events through the outbox within 60 s of a change (publish, edit, pause, sold, expiry, removal). A nightly full re-sync job repairs drift. |
| SRC-R03 | Text search covers title, locality, landmark and colony names in Hindi, English and Hinglish transliteration (synonym table in master data: "Piprali" = "Piparali" = "पिपराली"). Typo tolerance: 1 typo for 5–8 letters, 2 for 9+. |
| SRC-R04 | Filters: type, purpose, price min/max, area min/max (any unit), BHK, facing, approval authority, verification level ≥ X, posted-by, RERA registered, furnishing, possession status, posted within (1/7/30 days). |
| SRC-R05 | Sort options: Relevance (default), Newest, Price low→high, Price high→low, Price per unit, Distance (needs location), Verified first. |
| SRC-R06 | Relevance ranking = text match + verification level boost + freshness boost + boost/featured (labelled "Featured") − penalty for reported listings. Paid boost never puts a listing above a filter the user set and is always labelled. |
| SRC-R07 | Map search: bounding box or user-drawn polygon (max 50 points); clusters when > 50 pins in view; pins show short price (₹32 L). |
| SRC-R08 | Geo radius search 0.5–25 km around a point. |
| SRC-R09 | Saved search: max 20 per user; alert frequency instant / daily digest; alerts only for listings that became Live after the search was saved; no repeat alert for the same listing. |
| SRC-R10 | Recently viewed: last 30 listings per user, stored on device + server. |
| SRC-R11 | Search API is anonymous-friendly but rate-limited (60/min per IP); scraping patterns (sequential pagination > 50 pages, many IPs same token) are blocked. |
| SRC-R12 | Zero-result searches are logged (query text is not PII; still no user ID attached) to improve synonyms. |

### 8.2 Test scenarios

| ID | Scenario | Type | Expected result |
| --- | --- | --- | --- |
| SRC-T01 | Search "piprali road plot" | Positive | Plots in Piprali Road locality returned |
| SRC-T02 | Search "पिपराली" (Hindi) | L10N | Same results as SRC-T01 |
| SRC-T03 | Search "piparali" (typo/variant) | Positive | Same results |
| SRC-T04 | Price filter ₹20–40 L | Positive | Only listings within range, inclusive |
| SRC-T05 | Area filter 150–300 gaj on a listing stored in sq ft | Unit | Converted correctly, included |
| SRC-T06 | Listing paused | Index | Disappears from results within 60 s |
| SRC-T07 | Listing published | Index | Appears within 60 s |
| SRC-T08 | Search service down | Resilience | Graceful error, app shows retry, no 500 page |
| SRC-T09 | Boosted listing outside price filter | Business | Not shown |
| SRC-T10 | Boosted listing in results | Business | Shows "Featured" label |
| SRC-T11 | Draw polygon on map | Positive | Only listings inside polygon |
| SRC-T12 | Polygon with 51 points | Negative | 400 |
| SRC-T13 | 1,000 listings in viewport | Performance | Clustered, response p95 < 300 ms |
| SRC-T14 | Saved search, new matching listing goes live | Positive | One alert (instant) / in digest (daily) |
| SRC-T15 | Same listing edited after alert | Edge | No second alert |
| SRC-T16 | Saved search #21 | Boundary | 422 |
| SRC-T17 | Bot paginates 60 pages in 1 min | Security | Blocked/429 |
| SRC-T18 | Suspended user's listing | Business | Not in results |
| SRC-T19 | Sort by price per unit with mixed units | Unit | Correct order using normalised value |
| SRC-T20 | Nightly re-sync after manual DB fix | Job | Index matches DB; differences logged |

## 9. Module: Leads, Chat & Site visits (LED)

### 9.1 Business rules

| ID | Rule |
| --- | --- |
| LED-R01 | A lead is created the first time a signed-in buyer contacts a listing (chat, call, WhatsApp, visit request). One lead per buyer per listing; later contacts attach to the same lead. |
| LED-R02 | A user cannot contact their own listing (LED\_SELF\_CONTACT). |
| LED-R03 | Buyer contact limits: max 30 new leads per day per buyer (anti-spam); exceeding requires phone re-verification. |
| LED-R04 | Phone numbers are never shown directly. Calls go through masked numbers (cloud telephony) valid for the lead for 30 days. A seller may choose to reveal their real number to a specific buyer; that action is audited (CONTACT\_REVEALED). |
| LED-R05 | WhatsApp contact opens a click-to-chat with a pre-filled message containing the listing link; it is logged as a lead event, but the number is only exposed if the seller enabled WhatsApp in contact preference. |
| LED-R06 | Chat: text (1–2,000 chars), photos (≤ 10 MB), PDF (≤ 10 MB), location pin. Messages stored encrypted at rest; delivered via SignalR, fallback push. |
| LED-R07 | Chat moderation: phone numbers and links in the first 3 messages are masked; abusive words blocked; users can report and block. A blocked user cannot message, call or see the blocker's new listings. |
| LED-R08 | Lead status flow per 9.2; only the seller side (owner/agent/builder or their team member) changes status. |
| LED-R09 | Agent team: leads can be assigned to a team member of the same organisation; assignment is audited. |
| LED-R10 | Site visit: buyer picks a slot from the seller's availability (default 9:00–19:00 IST, 1 h slots); seller confirms within 24 h or it auto-expires. Reminders 24 h and 2 h before. Max 3 pending visit requests per buyer per listing. |
| LED-R11 | Visit check-in: buyer or seller taps "I'm here" within 300 m of the listing pin; after the visit both can rate the experience (1–5) — only verified-visit ratings count toward agent rating. |
| LED-R12 | Offer (P1): buyer can submit a non-binding offer amount; seller accepts/counters/declines; the UI states clearly it is not a legal agreement. |
| LED-R13 | Chats and leads are retained 2 years after last activity, then deleted (unless under a fraud or legal hold). |

### 9.2 Lead and site-visit states

| Object | From | Event | To |
| --- | --- | --- | --- |
| Lead | — | First contact | New |
| Lead | New | Seller replies/calls | Contacted |
| Lead | Contacted | Visit confirmed | VisitScheduled |
| Lead | VisitScheduled | Visit checked in | Visited |
| Lead | Visited / Contacted | Offer or price discussion | Negotiation |
| Lead | Any open | Seller marks won | Won |
| Lead | Any open | Seller marks lost (reason) or 60 days no activity | Lost |
| Visit | — | Buyer requests | Requested |
| Visit | Requested | Seller confirms | Confirmed |
| Visit | Requested | 24 h no response | Expired |
| Visit | Requested / Confirmed | Either cancels | Cancelled |
| Visit | Confirmed | Check-in | Completed |
| Visit | Confirmed | Slot end + 2 h, no check-in | NoShow |

### 9.3 Test scenarios

| ID | Scenario | Type | Expected result |
| --- | --- | --- | --- |
| LED-T01 | Buyer chats on a listing first time | Positive | Lead New created, seller notified |
| LED-T02 | Same buyer calls same listing later | Business | Same lead, event added |
| LED-T03 | Seller contacts own listing | Negative | 422 LED\_SELF\_CONTACT |
| LED-T04 | Guest taps Call | Auth | Sign-in prompt, no number shown |
| LED-T05 | Masked call connects | Integration | Call bridged; neither real number visible |
| LED-T06 | Masked number used after 30 days | Edge | Call not connected, message played |
| LED-T07 | Seller reveals number to buyer | Positive | Number shown to that buyer only; CONTACT\_REVEALED audited |
| LED-T08 | Message "call me 98290 12345" as 1st message | Moderation | Number masked |
| LED-T09 | Blocked buyer sends message | Negative | 403 LED\_BLOCKED |
| LED-T10 | 31st new lead in a day | Abuse | Re-verification required |
| LED-T11 | Message 2,001 chars | Boundary | 400 |
| LED-T12 | Receiver offline | Delivery | Push notification sent; message delivered on reconnect, in order |
| LED-T13 | Visit request, no response in 24 h | Job | Expired; buyer notified |
| LED-T14 | Check-in 250 m vs 400 m from pin | Geo | Allowed / rejected |
| LED-T15 | Rating without completed visit | Negative | Not counted in agent rating |
| LED-T16 | 4th pending visit request same listing | Boundary | 422 |
| LED-T17 | Agent assigns lead to team member in another org | Security | 403 |
| LED-T18 | Buyer reads another buyer's chat by ID | Security | 404 |
| LED-T19 | Lead with no activity for 60 days | Job | Lost (auto) |
| LED-T20 | Chat text appears in logs | Privacy | Never (log scan test) |

## 10. Module: Verification & Fraud (VER)

### 10.1 Verification levels

| Level | Badge text | Requirements (all of the previous level plus) |
| --- | --- | --- |
| L0 Basic | — | Phone verified, no fraud flags |
| L1 ID verified | "ID verified" | Poster KYC Approved; for agents RERA confirmed |
| L2 Documents verified | "Docs verified" | Title document (registry / patta / jamabandi) name matches poster or authorised owner; area and location match listing within tolerance (VER-R04); layout approval for colony plots |
| L3 Site verified | "Site verified" | Field visit with geo-fenced check-in, ≥ 8 timestamped photos, checklist complete, owner/agent present |
| L4 Title report (paid) | "Title report" | Empanelled lawyer's report uploaded: ownership chain 30 years where available, encumbrance, mutation, litigation search |

### 10.2 Business rules

| ID | Rule |
| --- | --- |
| VER-R01 | Verification is requested by the poster (free for L1–L3 in launch offer; price from master data later). L4 is paid and needs KYC. |
| VER-R02 | Tasks are assigned round-robin to verifiers in the listing's city, balanced by open count. SLA: L2 within 48 h, L3 within 72 h of request (business hours). SLA breach alerts City Admin. |
| VER-R03 | The verifier who checks a listing must not have any relation to the poster (declared conflict list); the system blocks assignment if the verifier's own phone/KYC links to the poster or listing. |
| VER-R04 | Document match tolerance: owner name fuzzy score ≥ 85%; area difference ≤ 5%; location in same ward/village. Outside tolerance → Rejected with reason or ManualReview by second Legal Executive. |
| VER-R05 | Field visit: check-in only within 100 m of the listing pin; photos must be captured in-app (no gallery upload), carry server-signed timestamp + GPS; visit cannot be completed in < 10 min after check-in. |
| VER-R06 | Checklist (L3): plot boundary visible, road width measured, access road type, nearby landmarks confirmed, encroachment visible (Y/N), construction status, matches listing photos (Y/N). Any "No" on critical items (location, existence, photos match) = reject. |
| VER-R07 | A verification level is stamped with date and verifier ID; it expires after 180 days or on a major edit (LST-R21), dropping the badge to the highest still-valid level. |
| VER-R08 | Fraud signals (each scores points; ≥ 60 = auto-hide + review): price < 30% of median (30), photos found on another listing/agent (40), > 5 listings in 1 h from new account (25), phone/device linked to suspended account (60), many reports (≥ 3 unique users) (40), location jump > 100 km between listings in 1 day (20). |
| VER-R09 | Reports by users: reasons (fake, sold, wrong price, wrong location, fraud, abusive). 3 unique reports auto-pauses the listing pending review within 24 h. |
| VER-R10 | Verification never states "legal guarantee". Badge info sheet shows exactly what was checked, when, and the disclaimer (GEN-CMP-05). |

### 10.3 Verification task states

| From | Event | To |
| --- | --- | --- |
| — | Poster requests | Requested |
| Requested | Auto/Manual assignment | Assigned |
| Assigned | Verifier starts (documents) or checks in (site) | InProgress |
| InProgress | Evidence + checklist complete, approve | Approved |
| InProgress | Reject with reason | Rejected |
| InProgress | Needs more info from poster | OnHold |
| OnHold | Poster responds | InProgress |
| OnHold | 7 days no response | Cancelled |
| Approved | 180 days or major edit | Expired |
| Assigned / InProgress | Reassigned by City Admin | Assigned |

### 10.4 Test scenarios

| ID | Scenario | Type | Expected result |
| --- | --- | --- | --- |
| VER-T01 | L2 request with matching patta | Positive | Approved, badge "Docs verified", audited |
| VER-T02 | Patta name match 70% | Negative | ManualReview / Rejected with reason |
| VER-T03 | Area differs 8% | Negative | Rejected (VER-R04) |
| VER-T04 | Verifier checks in 150 m from pin | Geo | Rejected check-in |
| VER-T05 | Verifier uploads gallery photo | Security | Not allowed (camera only) |
| VER-T06 | Visit completed 6 min after check-in | Business | Blocked VER\_EVIDENCE\_MISSING |
| VER-T07 | Verifier assigned to own relative's listing (linked phone) | Conflict | Assignment blocked |
| VER-T08 | SLA 48 h passes | Job | City Admin alerted |
| VER-T09 | Listing location edited after L3 | Business | L3 expires, badge falls to L2 if still valid |
| VER-T10 | 181 days after L3 | Job | L3 expired |
| VER-T11 | Fraud score 65 | Fraud | Listing auto-hidden, review task created, FRAUD\_FLAG\_RAISED |
| VER-T12 | 3 unique users report listing | Fraud | Listing paused |
| VER-T13 | Same user reports 3 times | Edge | Counts as 1 |
| VER-T14 | Verifier offline in field | Offline | Evidence cached, synced later with original timestamps; server rejects tampered timestamps |
| VER-T15 | Buyer opens badge info | UX | Shows what was checked, date, disclaimer |

## 11. Module: Payments & Subscriptions (PAY)

### 11.1 Business rules

| ID | Rule |
| --- | --- |
| PAY-R01 | Products (master data, never hard-coded): Listing boost (7/15/30 days), Premium listing, Agent plans (monthly/quarterly/yearly), Lead packs, Verification L4, Legal services. Prices include GST; invoice shows GST split. |
| PAY-R02 | Gateway: Razorpay (primary). Flow: create order on server → client checkout → server verifies signature → webhook confirms capture → entitlement granted. Entitlement is granted only after server-side verification, never from client callback alone. |
| PAY-R03 | Every order has an internal ID, gateway order ID, amount in paise, currency INR, product, user, status, idempotency key. Paid amount must equal order amount (PAY\_AMOUNT\_MISMATCH). |
| PAY-R04 | Webhooks: signature verified (PAY\_SIGNATURE\_INVALID otherwise), processed idempotently by gateway event ID, stored raw (encrypted) for 1 year. |
| PAY-R05 | Reconciliation job every hour: orders in Pending > 30 min are checked with gateway API; nightly full reconciliation with settlement report; mismatches alert finance. |
| PAY-R06 | Subscriptions via UPI AutoPay / card e-mandate. Renewal reminder 3 days before (RBI pre-debit notice is sent by gateway); failed renewal → 3 retries over 5 days → plan downgraded, listings over quota paused (not deleted). |
| PAY-R07 | Plan change: upgrade immediate with pro-rated charge; downgrade at end of current period. |
| PAY-R08 | Refunds: full refund if boost not yet started or service not delivered; otherwise pro-rata as per published refund policy. City Admin up to ₹5,000, above that Super Admin. Reason mandatory; refund via gateway only, to original method. |
| PAY-R09 | GST invoice generated for every captured payment: sequential invoice number per financial year (`ZE/2026-27/000001`), company GSTIN, buyer GSTIN if provided, HSN/SAC code, place of supply. Invoices are immutable; corrections via credit note. |
| PAY-R10 | Coupons: code, % or flat, max discount, min order, validity dates, usage limit total and per user, applicable products. One coupon per order. |
| PAY-R11 | We never store card numbers, UPI PINs or bank details. Only gateway tokens/references. |
| PAY-R12 | Phase 1: Zadon Estates never collects or holds token/booking money between buyer and seller. Any such feature needs legal approval and a new rule set. |

### 11.2 Order states

| From | Event | To |
| --- | --- | --- |
| — | Order created | Created |
| Created | Checkout opened | Pending |
| Pending | Signature verified + webhook captured | Paid |
| Pending | Gateway failure / user cancels | Failed |
| Pending | 30 min, gateway says not paid | Expired |
| Paid | Entitlement granted | Fulfilled |
| Fulfilled | Refund initiated | RefundPending |
| RefundPending | Gateway confirms | Refunded / PartiallyRefunded |

### 11.3 Test scenarios

| ID | Scenario | Type | Expected result |
| --- | --- | --- | --- |
| PAY-T01 | Buy 7-day boost with UPI (test mode) | Positive | Paid → Fulfilled, boost active, invoice issued, audited |
| PAY-T02 | Client says success but no webhook / signature | Security | No entitlement until server verification |
| PAY-T03 | Webhook with wrong signature | Security | 400 PAY\_SIGNATURE\_INVALID, Error log, nothing changed |
| PAY-T04 | Same webhook delivered 3 times | Idempotency | Processed once |
| PAY-T05 | Paid amount ₹1 less than order | Negative | PAY\_AMOUNT\_MISMATCH, alert finance |
| PAY-T06 | User closes checkout | Negative | Pending → Expired after 30 min |
| PAY-T07 | Payment captured but app crashed | Recovery | Reconciliation job fulfils order within 1 h |
| PAY-T08 | Coupon expired / usage limit reached | Negative | Rejected with reason |
| PAY-T09 | Coupon 50% with max ₹200 on ₹999 | Calculation | Discount ₹200 |
| PAY-T10 | GST split on ₹999 inclusive at 18% | Calculation | Taxable ₹846.61, GST ₹152.39 (paise rounding rule: round half up on tax, base = total − tax) |
| PAY-T11 | Invoice numbers across 1 April | Business | New FY series starts at 000001 |
| PAY-T12 | Subscription renewal fails 3 times | Business | Plan downgraded, extra listings paused |
| PAY-T13 | Upgrade mid-cycle | Calculation | Correct pro-rata charge |
| PAY-T14 | City Admin refunds ₹6,000 | Permission | 403 |
| PAY-T15 | Refund on boost already 50% used | Business | Pro-rata amount per policy |
| PAY-T16 | Card number appears in DB/logs | Security | Never (scan test) |
| PAY-T17 | Two simultaneous orders same idempotency key | Concurrency | One order |

## 12. Module: Notifications (NTF)

### 12.1 Business rules

| ID | Rule |
| --- | --- |
| NTF-R01 | Channels: in-app inbox, push (FCM/APNs), SMS, WhatsApp, email. Each notification type declares allowed channels and a default (12.2). |
| NTF-R02 | Types are Transactional (OTP, payment, lead received, visit, verification, security) or Marketing (offers, tips, new-in-area digests). Marketing needs marketing consent (IDN-R11); transactional does not. |
| NTF-R03 | Users can turn off any non-critical channel per type. OTP, payment receipts and security alerts cannot be turned off. |
| NTF-R04 | Quiet hours 21:00–08:00 IST for push/WhatsApp/SMS except OTP, security and visit reminders within 2 h. Queued messages send at 08:00. |
| NTF-R05 | Frequency caps: marketing max 1 per day and 3 per week per user; saved-search instant alerts max 10 per day (then switch to digest). |
| NTF-R06 | All SMS use DLT-registered templates; all WhatsApp business-initiated messages use approved templates. Template IDs live in master data. |
| NTF-R07 | Every notification is rendered in the user's language (`hi`/`en`) from templates with variables; no free text from code. |
| NTF-R08 | Delivery is async via the outbox; retries 3 times with exponential backoff; on channel failure fall back (WhatsApp → SMS for transactional). |
| NTF-R09 | Each send stores: type, channel, template, status (Queued/Sent/Delivered/Failed/Read), provider ID, timestamps — not the rendered personal content (kept 90 days for support only for in-app inbox). |
| NTF-R10 | Deep links in notifications open the right screen; links use app links/universal links with signed short tokens, never raw IDs of other users. |

### 12.2 Notification catalogue (MVP)

| Type | Trigger | Default channels |
| --- | --- | --- |
| OTP | Sign-in | SMS |
| LEAD\_NEW | Buyer contacts listing | Push, WhatsApp, in-app |
| CHAT\_MESSAGE | New message while not in chat | Push |
| VISIT\_REQUESTED / CONFIRMED / REMINDER | LED-R10 | Push, WhatsApp |
| LISTING\_APPROVED / REJECTED | State change | Push, in-app |
| LISTING\_EXPIRING | 7 days and 1 day before | Push, WhatsApp |
| SAVED\_SEARCH\_MATCH | SRC-R09 | Push (instant) or daily digest |
| PRICE\_DROP | Saved listing price decreased | Push |
| VERIFICATION\_UPDATE | Status change | Push, in-app |
| PAYMENT\_SUCCESS / FAILED / INVOICE | Payment events | Push, email, in-app |
| SUBSCRIPTION\_RENEWAL | 3 days before | Push, WhatsApp, email |
| SECURITY\_NEW\_DEVICE | Sign-in on new device | Push, SMS |

### 12.3 Test scenarios

| ID | Scenario | Type | Expected result |
| --- | --- | --- | --- |
| NTF-T01 | Lead created at 14:00 | Positive | Push + WhatsApp within 30 s |
| NTF-T02 | Lead created at 23:00 | Quiet hours | Push queued till 08:00; in-app immediate |
| NTF-T03 | OTP at 23:00 | Exception | Sent immediately |
| NTF-T04 | User turned off WhatsApp for leads | Preference | Only push + in-app |
| NTF-T05 | User tries to disable payment receipts | Negative | Not allowed |
| NTF-T06 | Marketing to user without consent | Compliance | Not sent, logged as suppressed |
| NTF-T07 | 2nd marketing message same day | Cap | Suppressed |
| NTF-T08 | 11th instant saved-search alert | Cap | Moved to digest |
| NTF-T09 | WhatsApp provider down for transactional | Fallback | SMS sent |
| NTF-T10 | Hindi user receives template | L10N | Hindi text, correct variables, no broken encoding |
| NTF-T11 | Template variable missing | Negative | Not sent; Error log; alert |
| NTF-T12 | Deep link opened by another user | Security | Opens nothing private; shows sign-in / not allowed |

## 13. Module: Admin & Master data (ADM)

### 13.1 Business rules

| ID | Rule |
| --- | --- |
| ADM-R01 | Admin panel is a separate web app on its own domain, reachable only with staff accounts, mandatory 2FA (TOTP), IP allow-list optional per role, session timeout 30 min idle. |
| ADM-R02 | Every admin write action requires a reason field when it affects a user (reject, suspend, remove, refund) and is audited. |
| ADM-R03 | Destructive or high-impact actions (suspend Agent with > 10 live listings, bulk removal, refund > ₹5,000, DLC rate change) need confirmation dialog + second approver (maker–checker) for Super Admin-level items. |
| ADM-R04 | Master data managed in admin: states, districts, cities (with boundary polygon), wards/villages, localities/colonies (geo + Hindi/English names + synonyms), landmarks, property types and their field sets, unit conversion factors per district (bigha, biswa), approval authorities, DLC rates, reason codes, plans and prices, coupons, notification templates, feature flags. |
| ADM-R05 | Master data changes are versioned with effective-from date; old versions kept; listings keep a reference to the version used (e.g. DLC rate on a given date). |
| ADM-R06 | DLC rates: entered per district/zone/category with effective date and source note ("e-Panjiyan, checked on …"). Shown to users with that date and disclaimer. |
| ADM-R07 | Adding a new city = data only: city record, boundary polygon, localities, unit factors, DLC rates, at least one City Admin, feature flag `city.<id>.enabled`. No code deployment. |
| ADM-R08 | Moderation queues (listings in review, reports, fraud flags, KYC manual review, verification tasks) show SLA timers and are filtered by the staff member's city and assignment. |
| ADM-R09 | Admin data exports (CSV) are limited to the requester's permissions, mask PII by default, and are audited (DATA\_EXPORT\_RUN). Unmasked export needs Super Admin. |
| ADM-R10 | Support agents see masked phone (`+91 98xxxx2345`) and can trigger an OTP-verified call-back; they cannot see KYC data. |
| ADM-R11 | Feature flags: every new feature ships behind a flag, with percentage rollout and city targeting. |

### 13.2 Test scenarios

| ID | Scenario | Type | Expected result |
| --- | --- | --- | --- |
| ADM-T01 | Staff login without 2FA | Security | Blocked |
| ADM-T02 | Customer account opens admin URL | Security | 403 / no data |
| ADM-T03 | City Admin (Sikar) opens a Jhunjhunu listing | Permission | 404 |
| ADM-T04 | Reject listing without reason | Negative | 400 |
| ADM-T05 | Refund ₹7,000 by Super Admin | Maker–checker | Pending until second approver |
| ADM-T06 | Change Sikar DLC rate effective next month | Versioning | Old rate shown till date, new after; DLC\_RATE\_CHANGED audited |
| ADM-T07 | Add synonym "Piparali" | Master data | Search uses it within 5 min |
| ADM-T08 | Enable new city Jhunjhunu by data only | Scale | City appears in app, no deploy |
| ADM-T09 | Change bigha factor for a district | Master data | New listings use new factor; old listings keep stored sq m |
| ADM-T10 | Export users CSV as City Admin | Privacy | PII masked; DATA\_EXPORT\_RUN audited |
| ADM-T11 | Session idle 31 min | Security | Signed out |
| ADM-T12 | Support views user profile | Privacy | Masked phone; no KYC |
| ADM-T13 | View audit log | Audit | AUDIT\_LOG\_VIEWED recorded |
| ADM-T14 | Feature flag 10% rollout | Release | About 10% of users see the feature, sticky per user |

## 14. Testing strategy (TST)

### 14.1 Test layers

| Layer | Tools | What it covers | Runs |
| --- | --- | --- | --- |
| Unit | xUnit + FluentAssertions + NSubstitute; Jest + React Native Testing Library | Domain entities, value objects, state machines, validators, calculators (units, money, GST), mappers, UI components | Every commit |
| Architecture | NetArchTest | GEN-ARC-02/03, GEN-SEC-01 | Every commit |
| Integration | xUnit + WebApplicationFactory + Testcontainers (PostgreSQL/PostGIS, Redis, Meilisearch, Azurite) | Handlers end-to-end with real DB, EF mappings, queries, outbox, audit writes, permission matrix | Every PR |
| Contract | OpenAPI diff + Pact (mobile/web ↔ API) | No accidental breaking API change | Every PR |
| External fakes | WireMock for Razorpay, MSG91, WhatsApp, DigiLocker, telephony, maps | Provider success, failure, timeout, bad signature | Every PR |
| E2E web | Playwright | Critical journeys on web + admin | Nightly + before release |
| E2E mobile | Maestro | Critical journeys on Android + iOS | Nightly + before release |
| Performance | k6 | Search, listing detail, chat, payment webhook under load | Weekly + before release |
| Security | OWASP ZAP (DAST), CodeQL/Semgrep (SAST), secret scan, dependency scan; yearly external pen test | OWASP Top 10, mobile top 10 | Every PR (SAST) / weekly (DAST) |
| Accessibility | axe (web), RN accessibility checks, manual TalkBack/VoiceOver | A11Y scenarios | Every PR (auto) / release (manual) |

### 14.2 Rules

| ID | Rule |
| --- | --- |
| TST-01 | No production code without tests in the same PR. Every business rule (`-R`) has at least one unit or integration test; every scenario (`-T`) in this document is automated unless marked manual. |
| TST-02 | Test name format: `<ScenarioId>_<Behaviour>` (e.g. `LST_T24_Draft_to_Sold_is_rejected`) or `<RuleId>_<Behaviour>` for rule tests. A coverage script maps IDs in this document to tests and fails CI when an ID has no test. |
| TST-03 | Arrange–Act–Assert structure; one behaviour per test; no logic (loops/ifs) in tests; use test data builders (`ListingBuilder.APlot().InSikar().Build()`). |
| TST-04 | Coverage gates (line + branch): Domain ≥ 90%, Application ≥ 80%, overall backend ≥ 75%, mobile/web logic ≥ 70%. Coverage may never drop in a PR. Mutation testing (Stryker) on Domain monthly, score ≥ 60%. |
| TST-05 | Tests are deterministic: no real time (use `TimeProvider` / fake clock), no real network, no random without fixed seed, no sleep. Flaky test = fixed or quarantined within 2 days with a ticket. |
| TST-06 | Every state table has a full transition test: all allowed transitions succeed; a generated test tries every disallowed pair and expects `_INVALID_STATE_TRANSITION`. |
| TST-07 | Every row of the permission matrix (5.2) has an authorization test for each role. |
| TST-08 | Every audited event in 4.3 has a test asserting the audit record and its masked fields. |
| TST-09 | PII leak tests: run the full integration suite with a log sink and DB scanner; fail if any phone, email, PAN, OTP, Aadhaar-pattern or chat text appears in logs, or Aadhaar/card patterns appear in DB. |
| TST-10 | Test data: synthetic only (generated Indian names, fake phones in reserved test ranges, fake PAN format). Never copy production data to lower environments. |
| TST-11 | Each bug fix starts with a failing test that reproduces it. |
| TST-12 | Migrations are tested: apply on empty DB and on a copy of the previous schema with seed data; rollback script tested for each release. |

### 14.3 Critical E2E journeys (must pass before every release)

1. New user signs up with OTP in Hindi → searches "Piprali plot" → opens a listing → chats with seller.
2. Owner posts a plot with photos and patta → listing approved → appears in search.
3. Agent buys a plan with UPI (test mode) → invoice received → posts 10 listings.
4. Buyer books site visit → seller confirms → reminder → check-in → rating.
5. Field verifier completes L3 visit offline → syncs → listing shows "Site verified".
6. Admin rejects a fraudulent listing → owner notified → audit entry visible.
7. Saved search → new matching listing → alert → deep link opens listing.
8. User requests account deletion → cancels → requests again → erased after 7 days.

### 14.4 Performance targets (k6)

| Endpoint / flow | Load | Target |
| --- | --- | --- |
| Search (text + filters) | 200 req/s | p95 < 300 ms, errors < 0.1% |
| Listing detail | 300 req/s | p95 < 250 ms |
| Map bounding-box search | 100 req/s | p95 < 400 ms |
| Chat send/receive | 2,000 concurrent connections | delivery p95 < 1 s |
| Payment webhook | 50 req/s burst | p95 < 500 ms, zero duplicates |
| Media upload (10 MB) | 20 concurrent | upload ack < 3 s on 4G profile |

## 15. Cross-cutting test scenarios

### 15.1 Security (SEC)

| ID | Scenario | Expected result |
| --- | --- | --- |
| SEC-T01 | Call each endpoint without token | 401 except declared anonymous endpoints |
| SEC-T02 | Change IDs in URL to another user's resource (IDOR) | 404 |
| SEC-T03 | Expired / tampered JWT | 401 |
| SEC-T04 | SQL injection strings in all text and filter params | Treated as text; no error leak |
| SEC-T05 | XSS payload in listing description / chat / name | Stored safe; rendered as text on web and admin |
| SEC-T06 | Mass assignment (send `status: Live`, `role: Admin` in create body) | Ignored; server-controlled fields unchanged |
| SEC-T07 | Brute-force OTP / admin login | Rate-limited and locked per rules |
| SEC-T08 | Signed document URL reused after 5 min | 403 |
| SEC-T09 | Upload SVG with script / polyglot file | Rejected |
| SEC-T10 | Error responses in production | No stack traces, SQL, file paths or secrets |
| SEC-T11 | Mobile app bundle | No API secrets; certificate pinning on API calls; root/jailbreak warning |
| SEC-T12 | CORS from unknown origin | Blocked |
| SEC-T13 | Security headers on web | HSTS, CSP, X-Frame-Options/frame-ancestors, nosniff present |
| SEC-T14 | Scraping: 1,000 listing detail calls/min from one token | Throttled and flagged |

### 15.2 Performance and reliability (PRF)

| ID | Scenario | Expected result |
| --- | --- | --- |
| PRF-T01 | Targets in 14.4 | Met |
| PRF-T02 | App cold start on 3 GB RAM Android | < 2.5 s |
| PRF-T03 | Listing feed scroll with 100 cards | No dropped frames > 5% on mid-range device |
| PRF-T04 | Database failover | API recovers < 60 s, no data loss for committed writes |
| PRF-T05 | Service Bus down 10 min | Outbox keeps events; all delivered after recovery, in order per entity |
| PRF-T06 | Third-party SMS provider down | Fallback provider used for OTP |
| PRF-T07 | Restore from backup drill | Restore completes within RTO 4 h, data within RPO 15 min |

### 15.3 Localisation (L10N)

| ID | Scenario | Expected result |
| --- | --- | --- |
| L10N-T01 | Switch app to Hindi | Every screen fully Hindi; no English keys showing |
| L10N-T02 | Long Hindi strings | No clipping/overlap on 360 px wide screen |
| L10N-T03 | Prices in lakh/crore | ₹ 32 Lakh, ₹ 1.2 Cr, ₹ 32,00,000 formats correct in both languages |
| L10N-T04 | Dates and times | IST, Indian formats |
| L10N-T05 | Hindi voice search | Transcribed and searched correctly for top 50 locality names |
| L10N-T06 | Missing translation key in PR | CI fails |

### 15.4 Offline and network (OFF)

| ID | Scenario | Expected result |
| --- | --- | --- |
| OFF-T01 | Open saved listings with no network | Shown from cache with "offline" banner |
| OFF-T02 | Post-property wizard loses network mid-way | Draft kept locally; resumes; no duplicate on retry (idempotency) |
| OFF-T03 | Slow 3G profile | Skeleton loaders; images progressive; no blocking spinners > 3 s without message |
| OFF-T04 | Chat message sent offline | Queued with clock icon, sent on reconnect, order preserved |
| OFF-T05 | Verifier app full day offline | All evidence synced later; conflicts reported |

### 15.5 Accessibility (A11Y)

| ID | Scenario | Expected result |
| --- | --- | --- |
| A11Y-T01 | TalkBack / VoiceOver on home, search, detail, post | Every control announced with a label |
| A11Y-T02 | Text size 200% | Layouts reflow, nothing cut |
| A11Y-T03 | Contrast on glass surfaces | ≥ 4.5:1 text; solid fallback when blur unavailable |
| A11Y-T04 | Touch targets | ≥ 44 × 44 pt |
| A11Y-T05 | Colour-only meaning (status chips) | Also has text/icon |

### 15.6 Device and platform matrix

| Platform | Minimum | Test devices |
| --- | --- | --- |
| Android | 9 (API 28) | One budget (3 GB RAM), one mid-range, one recent flagship; Android 9, 12, latest |
| iOS | 15 | iPhone SE (small), one recent iPhone |
| Web | Last 2 versions of Chrome, Safari, Edge, Firefox; Chrome on Android | 360 px, 768 px, 1280 px, 1920 px widths |

## 16. Definition of Done and checklists

### 16.1 Definition of Done (every story)

A story is done only when all of these are true:

1. Every behaviour traces to a rule ID; new rules were added to this rulebook in the same PR.
2. Unit + integration tests written for every rule and scenario touched; coverage gates (TST-04) pass.
3. Permission checks and authorization tests for every new endpoint (PERM-03).
4. Audit events added for every data change (AUD-07) with tests (TST-08).
5. Logs follow section 3; PII leak test passes (TST-09).
6. Errors use codes from 2.4; new codes added to the table.
7. OpenAPI updated with examples; contract tests pass.
8. UI matches the design canvas, works in Hindi and English, passes accessibility checks.
9. Feature flag in place; migration + rollback tested.
10. Reviewed by one engineer (two for payments, auth, KYC, audit); QA-tested on a budget Android phone.
11. Deployed to staging; critical E2E journeys still green.

### 16.2 Pull request checklist (copy into PR template)

- [ ] Rule IDs covered: `____`
- [ ] Tests added/updated, named with scenario IDs
- [ ] No business rule in controllers, UI or SQL scripts
- [ ] Authorization policy declared on every new endpoint
- [ ] Audit events + log lines added; no PII in logs
- [ ] Error codes from the table; Hindi + English messages
- [ ] No secrets, no hard-coded limits/prices/cities
- [ ] Migration reversible; tested on seed data
- [ ] OpenAPI + rulebook updated
- [ ] Screenshots (en + hi) for UI changes

### 16.3 Release checklist

- [ ] All CI gates green (tests, coverage, SAST, dependency scan, architecture tests)
- [ ] Critical E2E journeys (14.3) passed on Android, iOS, web, admin
- [ ] k6 performance run within targets (14.4)
- [ ] DB backup taken; rollback plan written
- [ ] Feature flags set for staged rollout (5% → 25% → 100%)
- [ ] Release notes in Hindi + English; store listings updated
- [ ] Monitoring dashboards and alerts (LOG-12) checked
- [ ] Product owner sign-off

### 16.4 Working with Claude

- Claude reads `CLAUDE.md` and this rulebook before any task, and works in small PRs (one story or less).
- Every Claude PR lists the rule IDs it implements and the scenario IDs it tests.
- If Claude finds a gap or a conflict in the rules, it stops and proposes the rule change instead of guessing.
- Human review is mandatory before merge; Claude never merges its own PR or deploys to production.
