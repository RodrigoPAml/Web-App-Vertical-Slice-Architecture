// Mirrors the back-end AdminUsers slices.

import type { UserProfile } from '../auth'

export interface AdminUser {
  id: string
  name: string
  email: string
  active: boolean
  profile: UserProfile
  boardCount: number
  createdAt: string
  updatedAt: string
  createdByName: string | null
  updatedByName: string | null
}

export interface AdminUsersQuery {
  page?: number
  pageSize?: number
  search?: string
  active?: boolean
  profile?: UserProfile
  sort?: number // 1 NameAsc, 2 NameDesc, 3 EmailAsc, 4 EmailDesc
}

export interface CreateUserRequest {
  name: string
  email: string
  password: string
  profile: UserProfile
  active: boolean
}

export interface UpdateUserRequest {
  name: string
  email: string
  profile: UserProfile
  active: boolean
  newPassword?: string // only sent to reset the password
}
