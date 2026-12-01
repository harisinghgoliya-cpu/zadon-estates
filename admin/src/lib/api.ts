import axios from 'axios';

const API_URL =
  process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:5001/api/v1';

export const adminApi = axios.create({ baseURL: API_URL });

if (typeof window !== 'undefined') {
  adminApi.interceptors.request.use((config) => {
    const token = localStorage.getItem('admin_access_token');
    if (token) config.headers.Authorization = `Bearer ${token}`;
    return config;
  });

  adminApi.interceptors.response.use(
    (r) => r,
    (err) => {
      if (err.response?.status === 401) {
        localStorage.removeItem('admin_access_token');
        window.location.href = '/login';
      }
      return Promise.reject(err);
    },
  );
}

// ── Auth ────────────────────────────────────────────────────────────────────

export interface SendOtpResponse {
  message: string;
}

export interface VerifyOtpResponse {
  accessToken: string;
  refreshToken?: string;
  user: {
    id: string;
    phone: string;
    name: string;
    role: string;
  };
}

export const authApi = {
  sendOtp: (phone: string) =>
    adminApi.post<SendOtpResponse>('/identity/auth/send-otp', { phone }),

  verifyOtp: (phone: string, otp: string) =>
    adminApi.post<VerifyOtpResponse>('/identity/auth/verify-otp', {
      phone,
      otp,
    }),
};

// ── Dashboard ───────────────────────────────────────────────────────────────

export interface DashboardStats {
  pendingListings: number;
  pendingKyc: number;
  activeListings: number;
  totalUsers: number;
}

export const dashboardApi = {
  getStats: () => adminApi.get<DashboardStats>('/admin/dashboard/stats'),
};

// ── Listings ────────────────────────────────────────────────────────────────

export interface PendingListing {
  id: string;
  title: string;
  propertyType: string;
  priceInPaise: number;
  submittedAt: string;
  postedByName: string;
  cityName: string;
}

export interface PendingListingsPage {
  items: PendingListing[];
  nextCursor?: string;
  hasMore: boolean;
}

export const listingsApi = {
  getPending: (cursor?: string) =>
    adminApi.get<PendingListingsPage>('/admin/listings/pending', {
      params: cursor ? { cursor } : undefined,
    }),

  approve: (id: string, reason: string) =>
    adminApi.post(`/admin/listings/${id}/approve`, { reason }),

  reject: (id: string, reason: string) =>
    adminApi.post(`/admin/listings/${id}/reject`, { reason }),
};

// ── Master Data ─────────────────────────────────────────────────────────────

export interface City {
  id: string;
  name: string;
  nameHi: string;
  lat: number;
  lng: number;
  pinCodePrefix: string;
  isActive: boolean;
}

export interface Locality {
  id: string;
  cityId: string;
  name: string;
  nameHi: string;
  lat: number;
  lng: number;
  isActive: boolean;
}

export interface CreateCityBody {
  name: string;
  nameHi: string;
  lat: number;
  lng: number;
  pinCodePrefix: string;
}

export interface CreateLocalityBody {
  cityId: string;
  name: string;
  nameHi: string;
  lat: number;
  lng: number;
}

export const masterDataApi = {
  getCities: () => adminApi.get<City[]>('/master-data/cities'),
  getLocalities: (cityId: string) =>
    adminApi.get<Locality[]>(`/master-data/cities/${cityId}/localities`),
  createCity: (body: CreateCityBody) =>
    adminApi.post<City>('/admin/master-data/cities', body),
  createLocality: (body: CreateLocalityBody) =>
    adminApi.post<Locality>('/admin/master-data/localities', body),
};
