// NTF module types
export type NotificationChannel = 'InApp' | 'Push' | 'SMS' | 'WhatsApp' | 'Email';

export type NotificationType =
  | 'OTP'
  | 'LEAD_NEW' | 'CHAT_MESSAGE'
  | 'VISIT_REQUESTED' | 'VISIT_CONFIRMED' | 'VISIT_REMINDER'
  | 'LISTING_APPROVED' | 'LISTING_REJECTED' | 'LISTING_EXPIRING'
  | 'SAVED_SEARCH_MATCH' | 'PRICE_DROP'
  | 'VERIFICATION_UPDATE'
  | 'PAYMENT_SUCCESS' | 'PAYMENT_FAILED' | 'INVOICE'
  | 'SUBSCRIPTION_RENEWAL'
  | 'SECURITY_NEW_DEVICE';

export interface NotificationItem {
  id: string;
  type: NotificationType;
  titleEn: string;
  titleHi: string;
  bodyEn: string;
  bodyHi: string;
  deepLink?: string;
  isRead: boolean;
  createdAt: string;
}
