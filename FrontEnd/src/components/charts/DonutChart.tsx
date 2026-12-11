import { useState } from 'react'
import type { ChartDatum } from '@/types/dashboard'

interface DonutChartProps {
  data: ChartDatum[]
  /** CSS colors, one per slice, assigned in fixed order. */
  colors: string[]
  centerLabel: string
}

// r = 100 / (2π) makes the circumference exactly 100, so dash lengths are percentages.
const R = 15.9155
const GAP = 1.2

export default function DonutChart({ data, colors, centerLabel }: DonutChartProps) {
  const [hover, setHover] = useState<number | null>(null)
  const total = data.reduce((sum, d) => sum + d.value, 0)
  let offset = 0

  const active = hover === null ? null : data[hover]

  return (
    <div className="flex flex-col items-center gap-5 sm:flex-row">
      <div className="relative h-40 w-40 shrink-0">
        <svg viewBox="0 0 42 42" className="h-full w-full -rotate-90" role="img" aria-label={centerLabel}>
          <circle cx="21" cy="21" r={R} fill="none" stroke="#eef1f6" strokeWidth="5" />
          {total > 0 &&
            data.map((d, i) => {
              const len = (d.value / total) * 100
              const dash = Math.max(len - GAP, 0)
              const el = (
                <circle
                  key={d.label}
                  cx="21"
                  cy="21"
                  r={R}
                  fill="none"
                  stroke={colors[i]}
                  strokeWidth={hover === i ? 6 : 5}
                  strokeDasharray={`${dash} ${100 - dash}`}
                  strokeDashoffset={-offset}
                  className="cursor-pointer transition-all"
                  onMouseEnter={() => setHover(i)}
                  onMouseLeave={() => setHover(null)}
                >
                  <title>{`${d.label}: ${d.value}`}</title>
                </circle>
              )
              offset += len
              return el
            })}
        </svg>
        <div className="pointer-events-none absolute inset-0 flex flex-col items-center justify-center text-center">
          <span className="text-3xl font-bold text-gray-900">{active ? active.value : total}</span>
          <span className="max-w-[6rem] truncate text-xs text-gray-500">{active ? active.label : centerLabel}</span>
        </div>
      </div>

      <ul className="w-full space-y-2">
        {data.map((d, i) => (
          <li
            key={d.label}
            onMouseEnter={() => setHover(i)}
            onMouseLeave={() => setHover(null)}
            className="flex items-center justify-between gap-3 text-sm"
          >
            <span className="flex items-center gap-2 text-gray-600">
              <span className="h-2.5 w-2.5 rounded-full" style={{ background: colors[i] }} />
              {d.label}
            </span>
            <span className="font-semibold text-gray-900">{d.value}</span>
          </li>
        ))}
      </ul>
    </div>
  )
}
