import { useState, type ReactNode } from 'react'

interface FilterPanelProps {
  /** How many filters are applied, shown on the toggle. */
  activeCount: number
  onClear: () => void
  children: ReactNode
}

const funnel = (
  <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" strokeWidth={1.8} stroke="currentColor" aria-hidden="true">
    <path strokeLinecap="round" strokeLinejoin="round" d="M12 3c2.755 0 5.455.232 8.083.678.533.09.917.556.917 1.096v1.044a2.25 2.25 0 0 1-.659 1.591l-5.432 5.432a2.25 2.25 0 0 0-.659 1.591v2.927a2.25 2.25 0 0 1-1.244 2.013L9.75 21v-6.568a2.25 2.25 0 0 0-.659-1.591L3.659 7.409A2.25 2.25 0 0 1 3 5.818V4.774c0-.54.384-1.006.917-1.096A48.32 48.32 0 0 1 12 3Z" />
  </svg>
)

/** A "Filters" button that shows and hides the filter controls. Starts open only if filters are already applied. */
export default function FilterPanel({ activeCount, onClear, children }: FilterPanelProps) {
  const [open, setOpen] = useState(activeCount > 0)

  return (
    <div className="mb-4">
      <div className="flex items-center gap-2">
        <button
          type="button"
          onClick={() => setOpen(o => !o)}
          aria-expanded={open}
          className="inline-flex items-center gap-2 rounded-lg border border-gray-300 bg-white px-3 py-2 text-sm font-medium text-gray-700 shadow-sm transition hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-primary/30"
        >
          {funnel}
          Filters
          {activeCount > 0 && (
            <span className="rounded-full bg-primary px-1.5 text-xs font-semibold leading-5 text-white">{activeCount}</span>
          )}
          <svg
            className={`h-4 w-4 text-gray-400 transition-transform ${open ? 'rotate-180' : ''}`}
            fill="none"
            viewBox="0 0 24 24"
            strokeWidth={2}
            stroke="currentColor"
            aria-hidden="true"
          >
            <path strokeLinecap="round" strokeLinejoin="round" d="m19.5 8.25-7.5 7.5-7.5-7.5" />
          </svg>
        </button>
        {activeCount > 0 && (
          <button type="button" onClick={onClear} className="text-sm text-primary hover:underline">
            Clear filters
          </button>
        )}
      </div>

      {/* Height animates between 0 and the content height without measuring it. */}
      <div className={`grid transition-[grid-template-rows] duration-200 ${open ? 'grid-rows-[1fr]' : 'grid-rows-[0fr]'}`}>
        <div className="overflow-hidden">
          <div className="mt-3 rounded-xl border border-gray-200 bg-white p-4 shadow-sm">{children}</div>
        </div>
      </div>
    </div>
  )
}
