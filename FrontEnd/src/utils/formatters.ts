export function formatDateTime(value: string | null | undefined): string {
  if (!value) return '-'
  const d = new Date(value)
  return Number.isNaN(d.getTime()) ? value : d.toLocaleString()
}

/** "just now", "5 min ago", "3 h ago", "2 d ago"; falls back to the date after a week. */
export function formatRelative(value: string | null | undefined): string {
  if (!value) return '-'
  const d = new Date(value)
  if (Number.isNaN(d.getTime())) return value
  const seconds = Math.max(0, Math.floor((Date.now() - d.getTime()) / 1000))
  if (seconds < 60) return 'just now'
  const minutes = Math.floor(seconds / 60)
  if (minutes < 60) return `${minutes} min ago`
  const hours = Math.floor(minutes / 60)
  if (hours < 24) return `${hours} h ago`
  const days = Math.floor(hours / 24)
  if (days < 7) return `${days} d ago`
  return d.toLocaleDateString()
}

export type DueStatus = 'overdue' | 'today' | 'upcoming'

function parseDateOnly(value: string): Date {
  const [y, m, d] = value.split('-').map(Number)
  return new Date(y, m - 1, d)
}

/** Compares a "YYYY-MM-DD" due date with today, in the user's local time. */
export function getDueStatus(dueDate: string): DueStatus {
  const due = parseDateOnly(dueDate).getTime()
  const now = new Date()
  const today = new Date(now.getFullYear(), now.getMonth(), now.getDate()).getTime()
  if (due < today) return 'overdue'
  return due === today ? 'today' : 'upcoming'
}

/** "Dec 20", or "Dec 20, 2027" when it is not this year. */
export function formatDueDate(dueDate: string): string {
  const d = parseDateOnly(dueDate)
  const sameYear = d.getFullYear() === new Date().getFullYear()
  return d.toLocaleDateString(undefined, { day: 'numeric', month: 'short', ...(sameYear ? {} : { year: 'numeric' }) })
}
