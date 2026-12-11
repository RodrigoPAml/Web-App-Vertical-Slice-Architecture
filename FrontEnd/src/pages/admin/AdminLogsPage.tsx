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
import { logSubTypeLabels, logTypeLabels, optionsOf, severityLabels } from '@/utils/labels'
import { getInitials } from '@/utils/user'
import { LogSeverity } from '@/types/admin'
import type { AdminLogDetailItem, LogSubType, LogType } from '@/types/admin'

const PAGE_SIZE = 10

const severityStyle: Record<LogSeverity, { pill: string; dot: string }> = {
  [LogSeverity.Info]: { pill: 'bg-blue-50 text-blue-700 ring-blue-200', dot: 'bg-blue-500' },
  [LogSeverity.Warning]: { pill: 'bg-amber-50 text-amber-800 ring-amber-200', dot: 'bg-amber-500' },
  [LogSeverity.Error]: { pill: 'bg-red-50 text-red-700 ring-red-200', dot: 'bg-red-500' },
  [LogSeverity.Critical]: { pill: 'bg-red-600 text-white ring-red-700', dot: 'bg-white' },
}

function SeverityPill({ severity }: { severity: LogSeverity }) {
  const s = severityStyle[severity]
  return (
    <span className={`inline-flex items-center gap-1.5 rounded-full px-2.5 py-1 text-xs font-medium ring-1 ring-inset ${s.pill}`}>
      <span className={`h-1.5 w-1.5 rounded-full ${s.dot}`} aria-hidden="true" />
      {severityLabels[severity]}
    </span>
  )
}

// ---- details modal ----------------------------------------------------------------------------

interface FieldChange {
  friendly_name?: string
  status?: string
  old_value?: unknown
  new_value?: unknown
}

const show = (v: unknown) => (v === undefined || v === null || v === '' ? '—' : typeof v === 'object' ? JSON.stringify(v) : String(v))

/** Field-level changes (type "LogFieldChange") as a table; null when the item isn't of that shape. */
function parseChanges(item: AdminLogDetailItem): FieldChange[] | null {
  if (item.detailsDataType !== 'LogFieldChange') return null
  try {
    const parsed: unknown = JSON.parse(item.details)
    if (!parsed || typeof parsed !== 'object') return null
    return Object.values(parsed as Record<string, FieldChange>)
  } catch {
    return null
  }
}

function ChangesTable({ changes }: { changes: FieldChange[] }) {
  return (
    <div className="overflow-x-auto rounded-lg border border-gray-200">
      <table className="min-w-full text-left text-sm">
        <thead className="bg-gray-50 text-xs uppercase text-gray-500">
          <tr>
            <th className="px-3 py-2">Field</th>
            <th className="px-3 py-2">Before</th>
            <th className="px-3 py-2">After</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-gray-100">
          {changes.map((c, i) => (
            <tr key={i}>
              <td className="px-3 py-2 font-medium text-gray-900">{c.friendly_name ?? '—'}</td>
              <td className="px-3 py-2 text-gray-500">{c.status === 'insert' ? '—' : show(c.old_value)}</td>
              <td className="px-3 py-2 text-gray-900">{show(c.new_value)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

function Field({ label, children }: { label: string; children: React.ReactNode }) {
  return (
    <div>
      <dt className="text-xs uppercase tracking-wide text-gray-400">{label}</dt>
      <dd className="mt-0.5 text-sm text-gray-900">{children}</dd>
    </div>
  )
}

function LogDetailModal({ id, onClose }: { id: number; onClose: () => void }) {
  const { data, loading, error } = useAsync(() => adminService.getLog(id), [id])

  return (
    <Modal title={`Log #${id}`} onClose={onClose} size="lg">
      {loading && !data && <LoadingSpinner />}
      {error && <ErrorMessage message={error} />}
      {data && (
        <div className="space-y-5">
          <div className="flex flex-wrap items-center gap-3">
            <SeverityPill severity={data.severity} />
            <span className="text-sm text-gray-500">{formatDateTime(data.createdAt)}</span>
          </div>
          <p className="text-base font-medium text-gray-900">{data.message}</p>

          <dl className="grid grid-cols-2 gap-x-6 gap-y-4 rounded-lg bg-gray-50 p-4 sm:grid-cols-3">
            <Field label="Type">
              {logTypeLabels[data.type]} · {logSubTypeLabels[data.subType]}
            </Field>
            <Field label="Responsible">{data.responsibleName ?? '—'}</Field>
            <Field label="IP address">{data.ipAddress ?? '—'}</Field>
            <Field label="Affected user">{data.affectedUserName ?? '—'}</Field>
            <Field label="Affected board">{data.affectedBoardName ?? '—'}</Field>
            <Field label="Affected task">{data.affectedTaskTitle ?? '—'}</Field>
          </dl>

          {data.details.length > 0 ? (
            data.details.map(item => {
              const changes = parseChanges(item)
              return (
                <section key={item.id} className="space-y-3">
                  {changes && (
                    <div>
                      <h3 className="mb-2 text-sm font-semibold text-gray-900">Changes</h3>
                      <ChangesTable changes={changes} />
                    </div>
                  )}
                  <div>
                    <h3 className="mb-2 flex items-center gap-2 text-sm font-semibold text-gray-900">
                      JSON
                      <span className="rounded bg-gray-100 px-1.5 py-0.5 text-xs font-normal text-gray-500">{item.detailsDataType}</span>
                    </h3>
                    <JsonView value={item.details} />
                  </div>
                </section>
              )
            })
          ) : (
            <p className="text-sm text-gray-500">This log has no extra details.</p>
          )}
        </div>
      )}
    </Modal>
  )
}

// ---- page -------------------------------------------------------------------------------------

export default function AdminLogsPage() {
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [severity, setSeverity] = useState('')
  const [type, setType] = useState('')
  const [subType, setSubType] = useState('')
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')
  const [sort, setSort] = useState('1')
  const [openId, setOpenId] = useState<number | null>(null)

  const num = <T extends number>(v: string) => (v === '' ? undefined : (Number(v) as T))

  const { data, loading, error } = useAsync(
    () =>
      adminService.getLogs({
        page,
        pageSize: PAGE_SIZE,
        search: search || undefined,
        severity: num<LogSeverity>(severity),
        type: num<LogType>(type),
        subType: num<LogSubType>(subType),
        createdFrom: from || undefined,
        createdTo: to || undefined,
        sort: Number(sort),
      }),
    [page, search, severity, type, subType, from, to, sort],
  )

  const filter = (set: (v: string) => void) => (v: string) => {
    set(v)
    setPage(1)
  }

  const activeCount = [search, severity, type, subType, from, to].filter(Boolean).length

  function clear() {
    setSearch('')
    setSeverity('')
    setType('')
    setSubType('')
    setFrom('')
    setTo('')
    setPage(1)
  }

  return (
    <div className="mx-auto max-w-6xl p-6">
      <div className="mb-5">
        <h1 className="text-2xl font-bold text-gray-900">Logs</h1>
        <p className="text-sm text-gray-500">Everything that happened in the system, newest first.</p>
      </div>

      <FilterPanel activeCount={activeCount} onClear={clear}>
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
          <Input label="Search" placeholder="Message" value={search} onChange={e => filter(setSearch)(e.target.value)} />
          <Select label="Severity" value={severity} onChange={e => filter(setSeverity)(e.target.value)}>
            <option value="">All</option>
            {optionsOf(severityLabels).map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </Select>
          <Select label="Type" value={type} onChange={e => filter(setType)(e.target.value)}>
            <option value="">All</option>
            {optionsOf(logTypeLabels).map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </Select>
          <Select label="Sub type" value={subType} onChange={e => filter(setSubType)(e.target.value)}>
            <option value="">All</option>
            {optionsOf(logSubTypeLabels).map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </Select>
          <Input label="From" type="date" value={from} onChange={e => filter(setFrom)(e.target.value)} />
          <Input label="To" type="date" value={to} onChange={e => filter(setTo)(e.target.value)} />
          <Select label="Sort" value={sort} onChange={e => filter(setSort)(e.target.value)}>
            <option value="1">Newest first</option>
            <option value="2">Oldest first</option>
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
                      <th className="px-4 py-3 font-medium">Severity</th>
                      <th className="px-4 py-3 font-medium">Event</th>
                      <th className="px-4 py-3 font-medium">Responsible</th>
                      <th className="w-14 px-4 py-3" />
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-100">
                    {data.items.map(l => (
                      <tr key={l.id} className="transition hover:bg-gray-50">
                        <td className="whitespace-nowrap px-4 py-3">
                          <p className="text-gray-900">{formatRelative(l.createdAt)}</p>
                          <p className="text-xs text-gray-400">{formatDateTime(l.createdAt)}</p>
                        </td>
                        <td className="px-4 py-3">
                          <SeverityPill severity={l.severity} />
                        </td>
                        <td className="max-w-md px-4 py-3">
                          <p className="truncate text-gray-900" title={l.message}>{l.message}</p>
                          <p className="text-xs text-gray-400">
                            {logTypeLabels[l.type]} · {logSubTypeLabels[l.subType]}
                          </p>
                        </td>
                        <td className="px-4 py-3">
                          {l.responsibleName ? (
                            <span className="flex items-center gap-2 text-gray-700">
                              <span className="flex h-7 w-7 shrink-0 items-center justify-center rounded-full bg-primary text-[10px] font-semibold text-white">
                                {getInitials(l.responsibleName)}
                              </span>
                              {l.responsibleName}
                            </span>
                          ) : (
                            <span className="text-gray-400">System</span>
                          )}
                        </td>
                        <td className="px-4 py-3 text-right">
                          <button
                            onClick={() => setOpenId(l.id)}
                            aria-label={`View details of log ${l.id}`}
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
                        <td colSpan={5} className="px-4 py-12 text-center text-gray-400">
                          No logs found{activeCount > 0 ? ' for these filters' : ''}.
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

      {openId !== null && <LogDetailModal id={openId} onClose={() => setOpenId(null)} />}
    </div>
  )
}
