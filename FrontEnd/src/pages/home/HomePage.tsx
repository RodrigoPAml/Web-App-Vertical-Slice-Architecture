import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { useAuth } from '@/context/AuthContext'
import StatusBadge from '@/components/ui/StatusBadge'
import DonutChart from '@/components/charts/DonutChart'
import ColumnChart from '@/components/charts/ColumnChart'
import BarList from '@/components/charts/BarList'
import { ROUTES } from '@/constants/routes'
import { dashboardService } from '@/services/dashboard'
import { useAsync } from '@/hooks/useAsync'
import LoadingSpinner from '@/components/feedback/LoadingSpinner'
import ErrorMessage from '@/components/feedback/ErrorMessage'
import { formatRelative } from '@/utils/formatters'
import { getInitials } from '@/utils/user'

function greeting(): string {
  const h = new Date().getHours()
  if (h < 12) return 'Good morning'
  if (h < 18) return 'Good afternoon'
  return 'Good evening'
}

function Card({ title, children, action }: { title: string; children: ReactNode; action?: ReactNode }) {
  return (
    <section className="rounded-xl border border-gray-200 bg-white p-5 shadow-sm">
      <div className="mb-4 flex items-center justify-between">
        <h3 className="text-sm font-semibold text-gray-900">{title}</h3>
        {action}
      </div>
      {children}
    </section>
  )
}

function Stat({ label, value, tone, icon }: { label: string; value: number; tone: string; icon: ReactNode }) {
  return (
    <div className="flex items-center gap-4 rounded-xl border border-gray-200 bg-white p-4 shadow-sm">
      <span className={`flex h-11 w-11 shrink-0 items-center justify-center rounded-lg ${tone}`}>{icon}</span>
      <div>
        <p className="text-2xl font-bold leading-none text-gray-900">{value}</p>
        <p className="mt-1 text-sm text-gray-500">{label}</p>
      </div>
    </div>
  )
}

const svg = 'h-5 w-5'
const icons = {
  list: (
    <svg className={svg} fill="none" viewBox="0 0 24 24" strokeWidth={1.8} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="M8.25 6.75h12M8.25 12h12m-12 5.25h12M3.75 6.75h.007v.008H3.75V6.75Zm0 5.25h.007v.008H3.75V12Zm0 5.25h.007v.008H3.75v-.008Z" />
    </svg>
  ),
  bolt: (
    <svg className={svg} fill="none" viewBox="0 0 24 24" strokeWidth={1.8} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="m3.75 13.5 10.5-11.25L12 10.5h8.25L9.75 21.75 12 13.5H3.75Z" />
    </svg>
  ),
  check: (
    <svg className={svg} fill="none" viewBox="0 0 24 24" strokeWidth={1.8} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75 11.25 15 15 9.75M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Z" />
    </svg>
  ),
  board: (
    <svg className={svg} fill="none" viewBox="0 0 24 24" strokeWidth={1.8} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="M9 4.5v15M15 4.5v9M5.25 4.5h13.5a1.5 1.5 0 0 1 1.5 1.5v12a1.5 1.5 0 0 1-1.5 1.5H5.25a1.5 1.5 0 0 1-1.5-1.5V6a1.5 1.5 0 0 1 1.5-1.5Z" />
    </svg>
  ),
  shield: (
    <svg className="h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75 11.25 15 15 9.75m-3-7.036A11.959 11.959 0 0 1 3.598 6 11.99 11.99 0 0 0 3 9.749c0 5.592 3.824 10.29 9 11.623 5.176-1.332 9-6.03 9-11.622 0-1.31-.21-2.571-.598-3.751h-.152c-3.196 0-6.1-1.248-8.25-3.285Z" />
    </svg>
  ),
  user: (
    <svg className="h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor">
      <path strokeLinecap="round" strokeLinejoin="round" d="M15.75 6a3.75 3.75 0 1 1-7.5 0 3.75 3.75 0 0 1 7.5 0ZM4.5 20.118a7.5 7.5 0 0 1 15 0A17.933 17.933 0 0 1 12 21.75c-2.676 0-5.216-.584-7.5-1.632Z" />
    </svg>
  ),
}

// Categorical slots 1-5 of the reference palette, in fixed order (validated). "Other" is neutral.
const STEP_COLORS = ['#257de0', '#f47230', '#00b894', '#f2a600', '#ee7fac']
const OTHER_COLOR = '#9ca3af'

function weekday(date: string): string {
  const [y, m, d] = date.split('-').map(Number)
  return new Date(y, m - 1, d).toLocaleDateString(undefined, { weekday: 'short' })
}

function Empty({ children }: { children: string }) {
  return <p className="py-8 text-center text-sm text-gray-500">{children}</p>
}

export default function HomePage() {
  const { user } = useAuth()
  const { data, loading, error } = useAsync(() => dashboardService.get(), [])
  const firstName = user?.name.trim().split(/\s+/)[0] ?? ''
  const today = new Date().toLocaleDateString(undefined, { weekday: 'long', day: 'numeric', month: 'long' })

  const totals = data?.totals ?? { total: 0, inProgress: 0, done: 0, boards: 0 }
  const byStep = data?.byStep ?? []
  const totalTasks = byStep.reduce((sum, d) => sum + d.value, 0)
  const stepColors = byStep.map((d, i) => (d.label === 'Other' ? OTHER_COLOR : STEP_COLORS[i % STEP_COLORS.length]))
  const completed = (data?.completedPerDay ?? []).map(d => ({ label: weekday(d.date), value: d.value }))
  const hasCompleted = completed.some(d => d.value > 0)

  return (
    <div className="mx-auto max-w-6xl space-y-6 p-6">
      <section className="relative overflow-hidden rounded-2xl bg-gradient-to-br from-primary via-blue-700 to-indigo-900 p-6 text-white shadow-md sm:p-8">
        <div className="pointer-events-none absolute -right-16 -top-16 h-64 w-64 rounded-full bg-white/10" />
        <div className="pointer-events-none absolute -bottom-20 right-24 h-48 w-48 rounded-full bg-white/5" />

        <div className="relative flex flex-col gap-6 sm:flex-row sm:items-center sm:justify-between">
          <div className="flex items-center gap-5">
            <div className="flex h-16 w-16 shrink-0 items-center justify-center rounded-full bg-white/15 text-xl font-bold ring-4 ring-white/20">
              {getInitials(user?.name)}
            </div>
            <div>
              <p className="text-sm text-blue-100">{today}</p>
              <h1 className="text-2xl font-bold sm:text-3xl">
                {greeting()}, {firstName}!
              </h1>
              <p className="mt-2 flex flex-wrap items-center gap-2 text-sm text-blue-100">
                <span className="inline-flex items-center gap-1.5 rounded-full bg-white/15 px-2.5 py-1 font-medium text-white">
                  {user?.isAdmin ? icons.shield : icons.user}
                  {user?.isAdmin ? 'Administrator' : 'Member'}
                </span>
                <span>{user?.email}</span>
              </p>
            </div>
          </div>

          <div className="flex flex-col items-start gap-2 sm:items-end">
            <p className="text-sm text-blue-100">
              You have <span className="font-semibold text-white">{totals.inProgress} {totals.inProgress === 1 ? 'task' : 'tasks'}</span> in progress
            </p>
            <Link
              to={ROUTES.BOARDS}
              className="rounded-lg bg-white px-4 py-2 text-sm font-semibold text-primary shadow-sm transition hover:bg-blue-50"
            >
              Open my boards
            </Link>
          </div>
        </div>
      </section>

      <h2 className="text-lg font-semibold text-gray-900">{user?.isAdmin ? 'All tasks' : 'Your tasks'}</h2>

      {error && <ErrorMessage message={error} />}
      {loading && !data && <LoadingSpinner />}

      {data && (
        <>
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <Stat label="Tasks" value={totals.total} tone="bg-blue-100 text-blue-700" icon={icons.list} />
        <Stat label="In progress" value={totals.inProgress} tone="bg-orange-100 text-orange-700" icon={icons.bolt} />
        <Stat label="Done" value={totals.done} tone="bg-emerald-100 text-emerald-700" icon={icons.check} />
        <Stat label="Boards" value={totals.boards} tone="bg-violet-100 text-violet-700" icon={icons.board} />
      </div>

      <div className="grid gap-4 lg:grid-cols-5">
        <div className="lg:col-span-2">
          <Card title="Tasks by step">
            {totalTasks === 0 ? (
              <Empty>No tasks yet.</Empty>
            ) : (
              <DonutChart data={byStep} colors={stepColors} centerLabel={`${totalTasks} ${totalTasks === 1 ? 'task' : 'tasks'}`} />
            )}
          </Card>
        </div>
        <div className="lg:col-span-3">
          <Card title="Completed in the last 7 days">
            {hasCompleted ? <ColumnChart data={completed} color="#257de0" unit="completed" /> : <Empty>Nothing completed in the last 7 days.</Empty>}
          </Card>
        </div>
      </div>

      <div className="grid gap-4 lg:grid-cols-5">
        <div className="lg:col-span-2">
          <Card title="Open tasks by board">
            {data.byBoard.length === 0 ? <Empty>No open tasks.</Empty> : <BarList data={data.byBoard} color="#257de0" />}
          </Card>
        </div>
        <div className="lg:col-span-3">
          <Card
            title="Recent tasks"
            action={
              <Link to={ROUTES.BOARDS} className="text-sm text-primary hover:underline">
                View boards
              </Link>
            }
          >
            {data.recent.length === 0 ? (
              <Empty>Tasks will show up here.</Empty>
            ) : (
              <ul className="divide-y divide-gray-100">
                {data.recent.map(t => (
                  <li key={t.id}>
                    <Link to={ROUTES.board(t.boardId)} className="flex items-center justify-between gap-3 rounded py-2.5 hover:bg-gray-50">
                      <div className="min-w-0">
                        <p className="truncate text-sm font-medium text-gray-900">{t.title}</p>
                        <p className="text-xs text-gray-500">
                          {t.boardName} · {formatRelative(t.updatedAt)}
                        </p>
                      </div>
                      <StatusBadge name={t.stepName} />
                    </Link>
                  </li>
                ))}
              </ul>
            )}
          </Card>
        </div>
      </div>
        </>
      )}
    </div>
  )
}
