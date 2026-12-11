import { useState } from 'react'
import { adminService } from '@/services/admin'
import { useAsync } from '@/hooks/useAsync'
import Input from '@/components/forms/Input'
import Select from '@/components/ui/Select'
import Modal from '@/components/ui/Modal'
import Pagination from '@/components/ui/Pagination'
import FilterPanel from '@/components/ui/FilterPanel'
import JsonView from '@/components/ui/JsonView'
import { EyeIcon } from '@/components/ui/icons'
import LoadingSpinner from '@/components/feedback/LoadingSpinner'
import ErrorMessage from '@/components/feedback/ErrorMessage'
import { formatDateTime, formatRelative } from '@/utils/formatters'
import type { HttpRequestLog } from '@/types/admin'

const PAGE_SIZE = 15
const METHODS = ['GET', 'POST', 'PUT', 'PATCH', 'DELETE']

const METHOD_STYLE: Record<string, string> = {
  GET: 'bg-blue-50 text-blue-700 ring-blue-200',
  POST: 'bg-emerald-50 text-emerald-700 ring-emerald-200',
  PUT: 'bg-amber-50 text-amber-800 ring-amber-200',
  PATCH: 'bg-orange-50 text-orange-700 ring-orange-200',
  DELETE: 'bg-red-50 text-red-700 ring-red-200',
}

function MethodPill({ method }: { method: string }) {
  return (
    <span className={`inline-block w-16 rounded-md px-2 py-0.5 text-center font-mono text-xs font-semibold ring-1 ring-inset ${METHOD_STYLE[method] ?? 'bg-slate-100 text-slate-700 ring-slate-300'}`}>
      {method}
    </span>
  )
}

function statusStyle(code: number) {
  if (code >= 500) return { pill: 'bg-red-50 text-red-700 ring-red-200', dot: 'bg-red-500' }
  if (code >= 400) return { pill: 'bg-amber-50 text-amber-800 ring-amber-200', dot: 'bg-amber-500' }
  if (code >= 300) return { pill: 'bg-blue-50 text-blue-700 ring-blue-200', dot: 'bg-blue-500' }
  return { pill: 'bg-emerald-50 text-emerald-700 ring-emerald-200', dot: 'bg-emerald-500' }
}

function StatusPill({ code }: { code: number }) {
  const s = statusStyle(code)
  return (
    <span className={`inline-flex items-center gap-1.5 rounded-full px-2.5 py-1 text-xs font-medium ring-1 ring-inset ${s.pill}`}>
      <span className={`h-1.5 w-1.5 rounded-full ${s.dot}`} aria-hidden="true" />
      {code}
    </span>
  )
}

const SLOW_MS = 1000

function Duration({ ms }: { ms: number }) {
  return <span className={ms >= SLOW_MS ? 'font-medium text-amber-700' : 'text-gray-600'}>{ms >= SLOW_MS ? `${(ms / 1000).toFixed(2)} s` : `${ms} ms`}</span>
}

// ---- details modal ----------------------------------------------------------------------------

function Field({ label, children }: { label: string; children: React.ReactNode }) {
  return (
    <div>
      <dt className="text-xs uppercase tracking-wide text-gray-400">{label}</dt>
      <dd className="mt-0.5 break-all text-sm text-gray-900">{children}</dd>
    </div>
  )
}

/** "?a=1&b=2" -> { a: "1", b: "2" } (repeated keys become arrays). */
function parseQuery(query: string | null): Record<string, string | string[]> | null {
  if (!query) return null
  const out: Record<string, string | string[]> = {}
  for (const [k, v] of new URLSearchParams(query)) {
    const current = out[k]
    out[k] = current === undefined ? v : Array.isArray(current) ? [...current, v] : [current, v]
  }
  return Object.keys(out).length > 0 ? out : null
}

function RequestDetailModal({ log, onClose }: { log: HttpRequestLog; onClose: () => void }) {
  const query = parseQuery(log.queryParams)

  return (
    <Modal title={`Request #${log.id}`} onClose={onClose} size="lg">
      <div className="space-y-5">
        <div className="flex flex-wrap items-center gap-3">
          <MethodPill method={log.method} />
          <StatusPill code={log.statusCode} />
          <span className="text-sm text-gray-500">{formatDateTime(log.createdAt)}</span>
        </div>

        <p className="break-all rounded-lg bg-gray-50 px-3 py-2 font-mono text-sm text-gray-900">
          {log.path}
          {log.queryParams && <span className="text-gray-400">{log.queryParams}</span>}
        </p>

        <dl className="grid grid-cols-2 gap-x-6 gap-y-4 rounded-lg bg-gray-50 p-4 sm:grid-cols-3">
          <Field label="Duration">
            <Duration ms={log.durationMs} />
          </Field>
          <Field label="User">{log.userEmail ?? 'Anonymous'}</Field>
          <Field label="IP address">{log.ip ?? '—'}</Field>
          <Field label="Origin">{log.origin ?? '—'}</Field>
          <Field label="User id">{log.userId ?? '—'}</Field>
        </dl>

        {query && (
          <div>
            <h3 className="mb-2 text-sm font-semibold text-gray-900">Query parameters</h3>
            <JsonView value={JSON.stringify(query)} />
          </div>
        )}

        {log.error && (
          <div>
            <h3 className="mb-2 text-sm font-semibold text-red-700">Error</h3>
            <pre className="max-h-80 overflow-auto whitespace-pre-wrap break-words rounded-lg bg-red-950 p-4 text-xs leading-relaxed text-red-100">
              {log.error}
            </pre>
          </div>
        )}
      </div>
    </Modal>
  )
}

// ---- page -------------------------------------------------------------------------------------

export default function AdminRequestsPage() {
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [method, setMethod] = useState('')
  const [statusCode, setStatusCode] = useState('')
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')
  const [sort, setSort] = useState('1')
  const [selected, setSelected] = useState<HttpRequestLog | null>(null)

  const { data, loading, error } = useAsync(
    () =>
      adminService.getHttpRequestLogs({
        page,
        pageSize: PAGE_SIZE,
        search: search || undefined,
        method: method || undefined,
        statusCode: statusCode ? Number(statusCode) : undefined,
        createdFrom: from || undefined,
        createdTo: to || undefined,
        sort: Number(sort),
      }),
    [page, search, method, statusCode, from, to, sort],
  )

  const filter = (set: (v: string) => void) => (v: string) => {
    set(v)
    setPage(1)
  }

  const activeCount = [search, method, statusCode, from, to].filter(Boolean).length

  function clear() {
    setSearch('')
    setMethod('')
    setStatusCode('')
    setFrom('')
    setTo('')
    setPage(1)
  }

  return (
    <div className="mx-auto max-w-7xl p-6">
      <div className="mb-5">
        <h1 className="text-2xl font-bold text-gray-900">HTTP requests</h1>
        <p className="text-sm text-gray-500">Every request the API received, with how it went.</p>
      </div>

      <FilterPanel activeCount={activeCount} onClear={clear}>
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-6">
          <Input label="Search" placeholder="Path or email" value={search} onChange={e => filter(setSearch)(e.target.value)} />
          <Select label="Method" value={method} onChange={e => filter(setMethod)(e.target.value)}>
            <option value="">All</option>
            {METHODS.map(m => <option key={m} value={m}>{m}</option>)}
          </Select>
          <Input label="Status" type="number" placeholder="200" value={statusCode} onChange={e => filter(setStatusCode)(e.target.value)} />
          <Input label="From" type="date" value={from} onChange={e => filter(setFrom)(e.target.value)} />
          <Input label="To" type="date" value={to} onChange={e => filter(setTo)(e.target.value)} />
          <Select label="Sort" value={sort} onChange={e => filter(setSort)(e.target.value)}>
            <option value="1">Newest first</option>
            <option value="2">Oldest first</option>
            <option value="3">Slowest first</option>
            <option value="4">Fastest first</option>
          </Select>
        </div>
      </FilterPanel>

      {error && <ErrorMessage message={error} />}
      {loading && !data ? (
        <LoadingSpinner />
      ) : (
        data && (
          <>
            <div className="overflow-hidden rounded-xl border border-gray-200 bg-white shadow-sm">
              <div className="overflow-x-auto">
                <table className="min-w-full text-left text-sm">
                  <thead className="border-b border-gray-200 bg-gray-50 text-xs uppercase tracking-wide text-gray-500">
                    <tr>
                      <th className="px-4 py-3 font-medium">Date</th>
                      <th className="px-4 py-3 font-medium">Request</th>
                      <th className="px-4 py-3 font-medium">Status</th>
                      <th className="px-4 py-3 font-medium">Duration</th>
                      <th className="px-4 py-3 font-medium">User</th>
                      <th className="w-14 px-4 py-3" />
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-100">
                    {data.items.map(r => (
                      <tr key={r.id} className="transition hover:bg-gray-50">
                        <td className="whitespace-nowrap px-4 py-3">
                          <p className="text-gray-900">{formatRelative(r.createdAt)}</p>
                          <p className="text-xs text-gray-400">{formatDateTime(r.createdAt)}</p>
                        </td>
                        <td className="max-w-md px-4 py-3">
                          <div className="flex items-center gap-3">
                            <MethodPill method={r.method} />
                            <span className="truncate font-mono text-xs text-gray-800" title={r.path + (r.queryParams ?? '')}>
                              {r.path}
                              {r.queryParams && <span className="text-gray-400">{r.queryParams}</span>}
                            </span>
                          </div>
                        </td>
                        <td className="px-4 py-3">
                          <StatusPill code={r.statusCode} />
                        </td>
                        <td className="whitespace-nowrap px-4 py-3">
                          <Duration ms={r.durationMs} />
                        </td>
                        <td className="px-4 py-3 text-gray-600">{r.userEmail ?? <span className="text-gray-400">Anonymous</span>}</td>
                        <td className="px-4 py-3 text-right">
                          <button
                            onClick={() => setSelected(r)}
                            aria-label={`View details of request ${r.id}`}
                            title="View details"
                            className="rounded-md p-1.5 text-gray-400 transition hover:bg-primary/10 hover:text-primary focus:outline-none focus:ring-2 focus:ring-primary/30"
                          >
                            <EyeIcon />
                          </button>
                        </td>
                      </tr>
                    ))}
                    {data.items.length === 0 && (
                      <tr>
                        <td colSpan={6} className="px-4 py-12 text-center text-gray-400">
                          No requests found{activeCount > 0 ? ' for these filters' : ''}.
                        </td>
                      </tr>
                    )}
                  </tbody>
                </table>
              </div>
            </div>
            <Pagination page={data.page} totalPages={data.totalPages} total={data.total} onChange={setPage} />
          </>
        )
      )}

      {selected && <RequestDetailModal log={selected} onClose={() => setSelected(null)} />}
    </div>
  )
}
