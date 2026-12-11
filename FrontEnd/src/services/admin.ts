import { api } from './api'
import type { PagedResponse } from '@/types/api'
import type { AdminLog, AdminLogDetail, AdminLogsQuery, AdminUser, AdminUsersQuery, CreateUserRequest, UpdateUserRequest, HttpRequestLog, HttpRequestLogsQuery } from '@/types/admin'

export const adminService = {
  getUsers: (q: AdminUsersQuery) => api.get<PagedResponse<AdminUser>>('/admin/users', { ...q }),
  createUser: (body: CreateUserRequest) => api.post<{ id: string }>('/admin/users', body),
  updateUser: (id: string, body: UpdateUserRequest) => api.put<boolean>(`/admin/users/${id}`, body),
  deleteUser: (id: string) => api.delete<boolean>(`/admin/users/${id}`),
  getLogs: (q: AdminLogsQuery) => api.get<PagedResponse<AdminLog>>('/admin/logs', { ...q }),
  getLog: (id: number) => api.get<AdminLogDetail>(`/admin/logs/${id}`),
  getHttpRequestLogs: (q: HttpRequestLogsQuery) =>
    api.get<PagedResponse<HttpRequestLog>>('/admin/http-request-logs', { ...q }),
}
