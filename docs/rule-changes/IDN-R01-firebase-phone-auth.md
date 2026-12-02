# Proposed Rule Change: Firebase Phone Auth (IDN-R01..R03, new IDN-R14)

Status: PROPOSED (needs human approval before the rulebook is updated).
Module: Identity
Related code: `feat/idn-otp-profiles-sprint1` — `SignInWithFirebase` command + `IFirebaseTokenVerifier`.

## Why

We are replacing backend-generated/SMS-sent OTP with **Firebase Phone Auth**. Firebase
delivers and verifies the SMS OTP on the client. The client then holds a signed Firebase
**ID token**, which it sends to our backend. The backend verifies that token and issues
**our own** app session (JWT access token + rotating refresh token). The existing
JWT/refresh-token system is unchanged and still owns the app session (GEN-SEC-03).

The legacy OTP path (`RequestOtp` / `VerifyOtp`, IDN-R01..R03 as written) stays in place and
green; Firebase is an additional, parallel sign-in path, not a removal.

## Rule deltas

### IDN-R01 — OTP generation & delivery
- WAS: backend generates a 6-digit OTP and sends it via SMS (MSG91/console).
- NOW (Firebase path): OTP delivery **and** verification happen via Firebase Phone Auth on the
  client. The backend does **not** generate, store, or SMS-send the OTP on this path. It instead
  verifies the Firebase ID token and issues the app session.

### IDN-R02 — OTP expiry / single-use
- WAS: backend enforces 5-minute expiry and single-use of the OTP hash.
- NOW (Firebase path): OTP lifetime/single-use is enforced by Firebase. The backend trusts the
  short-lived Firebase ID token's own `exp` claim (verified under IDN-R14).

### IDN-R03 — Rate-limit / lockout
- WAS: backend rate-limits OTP sends (3 / 15 min, 10 / day) and locks after 5 wrong attempts.
- NOW (Firebase path): send rate-limiting + attempt lockout are handled by Firebase (reCAPTCHA /
  App Check + Firebase abuse protection). The backend SHOULD keep a lightweight rate-limit on the
  **token-exchange** endpoint (`POST /api/v1/identity/auth/firebase`) to bound replay/abuse.
  - Status in this slice: **follow-up** — not yet added. The existing `OtpSendLog` is keyed to the
    OTP-send flow and does not map cleanly to token-exchange; wiring a per-IP / per-phone-hash
    exchange limiter is tracked as a follow-up to avoid blocking this slice. See "Follow-ups".

### IDN-R14 (NEW, proposed) — Firebase ID token verification
> The backend MUST verify the Firebase ID token's **signature**, **audience (Firebase project
> id)**, and **expiry** before trusting the `phone_number` claim. A token that fails verification
> is rejected with HTTP 401 `IDN_FIREBASE_TOKEN_INVALID`. A verified token without a
> `phone_number` claim is rejected with HTTP 422 `IDN_FIREBASE_NO_PHONE`.

Implemented by `IFirebaseTokenVerifier`:
- `FirebaseAdminTokenVerifier` (production, `Firebase:Provider=Admin`) — uses the Firebase Admin
  SDK `VerifyIdTokenAsync` (signature + audience + expiry) against a `FirebaseApp` initialised
  once from service-account credentials.
- `DevFirebaseTokenVerifier` (local dev, `Firebase:Provider=Dev`, default) — accepts a token of
  the form `dev:+919XXXXXXXXX` so local E2E can run without real Firebase credentials; any other
  value throws `IDN_FIREBASE_TOKEN_INVALID`.

## New error codes (add to rulebook error table)
| Code | HTTP | Meaning |
|------|------|---------|
| `IDN_FIREBASE_TOKEN_INVALID` | 401 | Firebase ID token failed signature/audience/expiry verification |
| `IDN_FIREBASE_NO_PHONE` | 422 | Verified Firebase token has no `phone_number` claim |

## New audit event (add to rulebook 4.3)
| Event | Entity | Notes |
|-------|--------|-------|
| `identity.signed_in_firebase` | User | Written in the same transaction as the sign-in (AUD-06). Stores `userId` and `isNewUser` only — never phone, token, or Firebase UID (LOG-04). |

## Logging / PII (LOG-04)
Verifiers and the handler log provider + operation + outcome + user id only. They never log the
phone number, the Firebase ID token, or the Firebase UID.

## Follow-ups (not blocking this slice)
1. **Token-exchange rate limit** (IDN-R03 revised) — add a per-IP / per-phone-hash limiter on
   `POST /api/v1/identity/auth/firebase`.
2. **Consent capture on the Firebase path** (IDN-R11) — `User.Register` requires a
   `consentVersion`; the legacy OTP path passes a real value, but the Firebase command currently
   has no consent field and stores `string.Empty`. Decide whether the client must pass a consent
   version on first Firebase sign-in, and add it to the command + validator.
