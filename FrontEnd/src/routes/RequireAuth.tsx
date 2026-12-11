import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '@/context/AuthContext'
import LoadingSpinner from '@/components/feedback/LoadingSpinner'
import { ROUTES } from '@/constants/routes'

export default function RequireAuth() {
  const { user, loading } = useAuth()

  if (loading) return <LoadingSpinner className="min-h-screen" />
  if (!user) return <Navigate to={ROUTES.LOGIN} replace />
  return <Outlet />
}
