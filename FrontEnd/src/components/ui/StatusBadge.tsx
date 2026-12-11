// Step names are free text, so the color comes from typical names first, then from a hash of the name
// (the same name always gets the same color).

const TONES = {
  green: { pill: 'bg-emerald-50 text-emerald-700 ring-emerald-200', dot: 'bg-emerald-500' },
  blue: { pill: 'bg-blue-50 text-blue-700 ring-blue-200', dot: 'bg-blue-500' },
  slate: { pill: 'bg-slate-100 text-slate-700 ring-slate-300', dot: 'bg-slate-400' },
  purple: { pill: 'bg-violet-50 text-violet-700 ring-violet-200', dot: 'bg-violet-500' },
  amber: { pill: 'bg-amber-50 text-amber-800 ring-amber-200', dot: 'bg-amber-500' },
  teal: { pill: 'bg-teal-50 text-teal-700 ring-teal-200', dot: 'bg-teal-500' },
  rose: { pill: 'bg-rose-50 text-rose-700 ring-rose-200', dot: 'bg-rose-500' },
  orange: { pill: 'bg-orange-50 text-orange-700 ring-orange-200', dot: 'bg-orange-500' },
} as const

type Tone = keyof typeof TONES

const KNOWN: [Tone, string[]][] = [
  ['green', ['done', 'completed', 'complete', 'finished', 'closed']],
  ['blue', ['in progress', 'in-progress', 'doing', 'wip', 'ongoing']],
  ['slate', ['to do', 'todo', 'to-do', 'backlog', 'new', 'open']],
  ['purple', ['review', 'in review', 'testing', 'qa']],
  ['amber', ['blocked', 'on hold', 'waiting', 'paused']],
]
const FALLBACK: Tone[] = ['teal', 'rose', 'orange', 'purple', 'blue']

function toneOf(name: string): Tone {
  const key = name.trim().toLowerCase()
  const known = KNOWN.find(([, names]) => names.includes(key))
  if (known) return known[0]
  let hash = 0
  for (const ch of key) hash = (hash * 31 + ch.charCodeAt(0)) >>> 0
  return FALLBACK[hash % FALLBACK.length]
}

export default function StatusBadge({ name }: { name: string }) {
  const tone = TONES[toneOf(name)]
  return (
    <span className={`inline-flex shrink-0 items-center gap-1.5 rounded-full px-2.5 py-1 text-xs font-medium ring-1 ring-inset ${tone.pill}`}>
      <span className={`h-1.5 w-1.5 rounded-full ${tone.dot}`} aria-hidden="true" />
      {name}
    </span>
  )
}
