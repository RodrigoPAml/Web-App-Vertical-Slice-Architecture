import { api } from './api'
import type { LoginRequest, Me, UpdateMyAccountRequest } from '@/types/auth'

export const authService = {
  login: (credentials: LoginRequest) => api.post<boolean>('/auth/login', credentials),
  logout: () => api.post<boolean>('/auth/logout'),
  me: () => api.get<Me>('/auth/me'),
  updateMyAccount: (data: UpdateMyAccountRequest) => api.put<boolean>('/auth/me', data),
}
