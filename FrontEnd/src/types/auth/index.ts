// Mirrors the back-end Authentication slices (<Slice>.Models.cs).

export const UserProfile = { Normal: 0, Admin: 1 } as const
export type UserProfile = (typeof UserProfile)[keyof typeof UserProfile]

export interface LoginRequest {
  email: string
  password: string
}

export interface Me {
  id: string
  name: string
  email: string
  profile: UserProfile
  isAdmin: boolean
}

export interface UpdateMyAccountRequest {
  name: string
  // Only sent when changing the password.
  currentPassword?: string
  newPassword?: string
}
