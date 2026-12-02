import { create } from 'zustand';
import * as SecureStore from 'expo-secure-store';

interface AuthState {
  accessToken: string | null;
  userId: string | null;
  isAuthenticated: boolean;
  setTokens: (accessToken: string, refreshToken: string, userId: string) => Promise<void>;
  signOut: () => Promise<void>;
  restoreSession: () => Promise<void>;
}

export const useAuthStore = create<AuthState>((set) => ({
  accessToken: null,
  userId: null,
  isAuthenticated: false,

  setTokens: async (accessToken, refreshToken, userId) => {
    await SecureStore.setItemAsync('refresh_token', refreshToken);
    await SecureStore.setItemAsync('user_id', userId);
    set({ accessToken, userId, isAuthenticated: true });
  },

  signOut: async () => {
    await SecureStore.deleteItemAsync('refresh_token');
    await SecureStore.deleteItemAsync('user_id');
    set({ accessToken: null, userId: null, isAuthenticated: false });
  },

  restoreSession: async () => {
    const userId = await SecureStore.getItemAsync('user_id');
    if (userId) set({ userId, isAuthenticated: true });
  },
}));
