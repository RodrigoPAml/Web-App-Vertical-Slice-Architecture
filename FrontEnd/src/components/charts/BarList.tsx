import type { ChartDatum } from '@/types/dashboard'

/** Horizontal bars: one row per category, value at the bar tip. */
export default function BarList({ data, color }: { data: ChartDatum[]; color: string }) {
  const max = Math.max(...data.map(d => d.value), 1)

  return (
    <ul className="space-y-3">
      {data.map(d => (
        <li key={d.label} className="grid grid-cols-[6rem_1fr_2rem] items-center gap-3 text-sm">
          <span className="truncate text-gray-600">{d.label}</span>
          <div className="h-2.5 rounded-full bg-gray-100">
            <div
              className="h-2.5 rounded-full"
              style={{ width: `${(d.value / max) * 100}%`, background: color }}
              title={`${d.label}: ${d.value}`}
            />
          </div>
          <span className="text-right font-semibold text-gray-900">{d.value}</span>
        </li>
      ))}
    </ul>
  )
}
