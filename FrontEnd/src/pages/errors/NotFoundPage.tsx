import { Link } from 'react-router-dom'
import { ROUTES } from '@/constants/routes'

export default function NotFoundPage() {
  return (
    <div className="flex min-h-screen flex-col items-center justify-center gap-3">
      <h1 className="text-2xl font-bold">Page not found</h1>
      <Link to={ROUTES.HOME} className="text-sm text-primary underline">
        Go back home
      </Link>
    </div>
  )
}
