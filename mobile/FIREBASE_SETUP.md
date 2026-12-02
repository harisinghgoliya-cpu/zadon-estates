# Firebase Phone Auth — Mobile Setup

The mobile sign-in flow uses **Firebase Phone Authentication** (SMS OTP) via
`@react-native-firebase/app` + `@react-native-firebase/auth`.

> **IMPORTANT — does NOT run in Expo Go.**
> `@react-native-firebase/*` ships native modules, so you **cannot** test this in
> Expo Go. You must use a **custom EAS dev build** (`eas build --profile development`)
> or a local prebuild (`npx expo prebuild` + `npx expo run:android` / `run:ios`).

## How the flow works

1. `app/(auth)/sign-in.tsx` — user enters `+91` phone →
   `signInWithPhoneNumber(getAuth(), phone)` makes Firebase send the SMS
   (RNFirebase v27 uses the modular API — no default `auth()` export).
2. The returned `confirmation` object can't go through router params, so it's
   stashed in `src/lib/firebasePhone.ts` (module-scoped holder).
3. `app/(auth)/verify-otp.tsx` — user enters the 6-digit code →
   `confirmation.confirm(code)` verifies it → `user.getIdToken()` → we POST that
   Firebase ID token to the backend:
   ```
   POST /api/v1/identity/auth/firebase
     { firebaseIdToken, preferredLanguage }
   -> { accessToken, refreshToken, userId, isNewUser, status }
   ```
   The app JWT is then stored via `useAuthStore.setTokens(...)`.
   New users route to `(auth)/select-role`; existing users route to `(tabs)`.

## One-time Firebase console setup

1. Create (or open) the Firebase project.
2. **Authentication → Sign-in method → Phone → Enable.**
3. Add the apps using these exact identifiers (must match `app.json`):
   - Android package name: `com.zadontechnology.estates`
   - iOS bundle identifier: `com.zadontechnology.estates`
4. **Android:** add your app's SHA-1 / SHA-256 signing certificate fingerprints
   (required for Phone Auth / Play Integrity). For EAS, get them from the build
   credentials: `eas credentials`.
5. **iOS:** ensure APNs is configured (Phone Auth uses silent push for
   anti-abuse). Upload the APNs auth key under Project settings → Cloud Messaging.

## Add the real native config files (NOT committed)

Download from Firebase console → Project settings → Your apps:

- Android → `google-services.json` → save as `mobile/google-services.json`
- iOS → `GoogleService-Info.plist` → save as `mobile/GoogleService-Info.plist`

Both filenames are in `.gitignore` (they contain project API keys). The repo
only commits `*.example` placeholders:

```bash
cp google-services.json.example google-services.json            # then replace contents with the real download
cp GoogleService-Info.plist.example GoogleService-Info.plist    # then replace contents with the real download
```

> The committed placeholder/example files are **not valid** — the app will fail
> to initialize Firebase until you drop in the real downloads.

`app.json` already wires them:
```json
"ios":    { "googleServicesFile": "./GoogleService-Info.plist" }
"android":{ "googleServicesFile": "./google-services.json" }
```
and the config plugins:
```json
"plugins": [
  "@react-native-firebase/app",
  "@react-native-firebase/auth",
  ["expo-build-properties", { "ios": { "useFrameworks": "static" } }]
]
```

## Build & run (dev build required)

```bash
cd mobile

# EAS dev build (recommended)
eas build --profile development --platform android   # or: ios
# install the resulting .apk / dev-client, then:
npx expo start --dev-client

# OR local prebuild + run
npx expo prebuild
npx expo run:android      # or: npx expo run:ios
```

## Testing tips

- Add **test phone numbers** in Firebase console (Authentication → Sign-in
  method → Phone → "Phone numbers for testing") so you get a fixed OTP without
  spending real SMS and without hitting `auth/too-many-requests`.
- Error codes handled in `verify-otp.tsx`:
  `auth/invalid-verification-code` → invalid OTP,
  `auth/code-expired` / `auth/session-expired` → expired,
  `auth/too-many-requests` → rate-limited.

## Install note

Packages were installed with `--legacy-peer-deps` because of a pre-existing
peer-dependency conflict in `expo-router`'s bundled `@radix-ui/*` packages
(unrelated to Firebase). Use the same flag for future installs:
```bash
npx expo install <pkg> -- --legacy-peer-deps
```
