// User roles (rulebook 5.1)
export type UserRole =
  | 'Buyer' | 'Owner' | 'Agent' | 'Builder'
  | 'FieldVerifier' | 'LegalExecutive' | 'Support'
  | 'CityAdmin' | 'SuperAdmin' | 'Compliance';

// KYC states (rulebook 6.2)
export type KycStatus =
  | 'NotStarted' | 'Submitted' | 'ManualReview'
  | 'Approved' | 'Rejected' | 'Revoked';

export interface AuthTokens {
  accessToken: string;
  refreshToken: string;
  expiresAt: string; // ISO 8601 UTC
}

export interface UserProfile {
  id: string;
  name: string;
  preferredLanguage: 'hi' | 'en';
  homeCityId: string;
  roles: UserRole[];
  kycStatus: KycStatus;
  isPhoneVerified: boolean;
  isEmailVerified: boolean;
  avatarUrl?: string;
}

// API request types
export interface RequestOtpRequest { phone: string; }
export interface VerifyOtpRequest { phone: string; otp: string; }
export interface UpdateProfileRequest {
  name?: string;
  preferredLanguage?: 'hi' | 'en';
  homeCityId?: string;
}
