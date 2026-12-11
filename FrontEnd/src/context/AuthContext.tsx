import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react'
import { authService } from '@/services/auth'
import { UNAUTHORIZED_EVENT } from '@/services/api'
import type { LoginRequest, Me, UpdateMyAccountRequest } from '@/types/auth'

interface AuthState {
  user: Me | null
  loading: boolean
  login: (credentials: LoginRequest) => Promise<void>
  logout: () => Promise<void>
  updateAccount: (data: UpdateMyAccountRequest) => Promise<void>
}

const AuthContext = createContext<AuthState | null>(null)

export function useAuth(): AuthState {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used inside AuthProvider')
  return ctx
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<Me | null>(null)
  const [loading, setLoading] = useState(true)

  // The auth cookie is HttpOnly, so the only way to know if there is a session is to ask the API.
  useEffect(() => {
    authService
      .me()
      .then(setUser)
      .catch(() => setUser(null))
      .finally(() => setLoading(false))
  }, [])

  useEffect(() => {
    const onUnauthorized = () => setUser(null)
    window.addEventListener(UNAUTHORIZED_EVENT, onUnauthorized)
    return () => window.removeEventListener(UNAUTHORIZED_EVENT, onUnauthorized)
  }, [])

  const login = useCallback(async (credentials: LoginRequest) => {
    await authService.login(credentials)
    setUser(await authService.me())
  }, [])

  const logout = useCallback(async () => {
    try {
      await authService.logout()
    } finally {
      setUser(null)
    }
  }, [])

  const updateAccount = useCallback(async (data: UpdateMyAccountRequest) => {
    await authService.updateMyAccount(data)
    setUser(await authService.me())
  }, [])

  const value = useMemo(
    () => ({ user, loading, login, logout, updateAccount }),
    [user, loading, login, logout, updateAccount],
  )
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
