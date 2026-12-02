import { useEffect } from 'react';
import { Platform } from 'react-native';
import * as Notifications from 'expo-notifications';
import { apiClient } from '../api/client';
import { useAuthStore } from '../store/authStore';

// NTF-R02: push is one of the supported channels (InApp, Sms, Push)
// Foreground handler — show banner + play sound when a push arrives
Notifications.setNotificationHandler({
  handleNotification: async () => ({
    shouldShowBanner: true,
    shouldShowList: true,
    shouldPlaySound: true,
    shouldSetBadge: true,
  }),
});

/**
 * Registers the device's Expo push token with the backend once the user is
 * authenticated. Best-effort: silently no-ops if permission is denied or the
 * register call fails (push is non-critical — InApp always works).
 */
export function usePushNotifications() {
  const isAuthenticated = useAuthStore(s => s.isAuthenticated);

  useEffect(() => {
    if (!isAuthenticated) return;

    let cancelled = false;

    async function register() {
      try {
        const { status } = await Notifications.requestPermissionsAsync();
        if (status !== 'granted') return;

        const tokenData = await Notifications.getExpoPushTokenAsync();
        if (cancelled) return;

        const platform = Platform.OS === 'ios' ? 'ios' : 'android';
        await apiClient.post('/notifications/push/register', {
          token: tokenData.data,
          platform,
        });
      } catch {
        // Best-effort — never block the app on push registration
      }
    }

    register();
    return () => {
      cancelled = true;
    };
  }, [isAuthenticated]);
}
