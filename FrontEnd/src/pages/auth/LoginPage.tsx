import { useForm } from 'react-hook-form'
import { Navigate, useNavigate } from 'react-router-dom'
import { useAuth } from '@/context/AuthContext'
import Input from '@/components/forms/Input'
import Button from '@/components/ui/Button'
import Logo from '@/components/ui/Logo'
import { useToast } from '@/context/ToastContext'
import { ROUTES } from '@/constants/routes'
import type { LoginRequest } from '@/types/auth'

export default function LoginPage() {
  const { user, loading, login } = useAuth()
  const navigate = useNavigate()
  const toast = useToast()
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginRequest>()

  if (!loading && user) return <Navigate to={ROUTES.HOME} replace />

  async function onSubmit(values: LoginRequest) {
    try {
      await login(values)
      navigate(ROUTES.HOME, { replace: true })
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not sign in.')
    }
  }

  return (
    <div className="grid min-h-screen lg:grid-cols-2">
      <aside className="relative hidden flex-col justify-between overflow-hidden bg-gradient-to-br from-primary via-blue-700 to-indigo-900 p-12 text-white lg:flex">
        <div className="flex items-center gap-3">
          <span className="rounded-xl bg-white p-1">
            <Logo className="h-9 w-9" />
          </span>
          <span className="text-lg font-semibold">Tasks Manager</span>
        </div>

        <div className="relative z-10 max-w-md">
          <h2 className="text-4xl font-bold leading-tight">Organize your work, one board at a time.</h2>
          <p className="mt-4 text-blue-100">Plan steps, track tasks and keep your team in sync.</p>
        </div>

        <div className="pointer-events-none absolute -bottom-24 -right-24 h-80 w-80 rounded-full bg-white/10" />
        <div className="pointer-events-none absolute -right-8 top-24 h-40 w-40 rounded-full bg-white/5" />
      </aside>

      <main className="flex items-center justify-center bg-gray-50 px-6 py-12">
        <form onSubmit={handleSubmit(onSubmit)} className="flex w-full max-w-sm flex-col gap-5">
          <div className="flex items-center gap-3 lg:hidden">
            <Logo />
            <span className="text-lg font-semibold text-gray-900">Tasks Manager</span>
          </div>

          <div>
            <h1 className="text-2xl font-bold text-gray-900">Welcome back</h1>
            <p className="mt-1 text-sm text-gray-500">Sign in to access your boards.</p>
          </div>

          <Input
            id="email"
            type="email"
            label="Email"
            placeholder="you@example.com"
            autoComplete="username"
            autoFocus
            required
            error={errors.email?.message}
            {...register('email', { required: 'Email is required.' })}
          />
          <Input
            id="password"
            type="password"
            label="Password"
            placeholder="Your password"
            autoComplete="current-password"
            required
            error={errors.password?.message}
            {...register('password', { required: 'Password is required.' })}
          />

          <Button type="submit" size="lg" disabled={isSubmitting} className="w-full">
            {isSubmitting ? 'Signing in...' : 'Sign in'}
          </Button>
        </form>
      </main>
    </div>
  )
}
