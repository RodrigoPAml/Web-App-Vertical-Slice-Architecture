import { api } from './api'
import type { Dashboard } from '@/types/dashboard'

export const dashboardService = {
  get: () => api.get<Dashboard>('/dashboard'),
}
