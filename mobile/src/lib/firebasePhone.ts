// Module-scoped holder for the Firebase phone-auth confirmation object.
//
// Firebase's confirmation result returned by
// `signInWithPhoneNumber(getAuth(), phone)` holds a native handle and CANNOT be
// serialized through Expo Router params. We stash it here between the
// sign-in screen (which requests the SMS) and the verify-otp screen
// (which calls `.confirm(code)`).
//
// IMPORTANT: Firebase phone auth requires native modules (@react-native-firebase)
// and therefore DOES NOT run in Expo Go. Use an EAS dev build. See FIREBASE_SETUP.md.
import type { ConfirmationResult } from '@react-native-firebase/auth';

export type PhoneConfirmation = ConfirmationResult;

// Mutable, module-scoped. Set by sign-in, read+cleared by verify-otp.
export let pendingConfirmation: PhoneConfirmation | null = null;

export function setPendingConfirmation(confirmation: PhoneConfirmation | null): void {
  pendingConfirmation = confirmation;
}

export function clearPendingConfirmation(): void {
  pendingConfirmation = null;
}
