import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '@/context/AuthContext'
import { ROUTES } from '@/constants/routes'

// UI guard only: the API enforces admin access on every /admin endpoint.
export default function RequireAdmin() {
  const { user } = useAuth()
  if (!user?.isAdmin) return <Navigate to={ROUTES.BOARDS} replace />
  return <Outlet />
}
