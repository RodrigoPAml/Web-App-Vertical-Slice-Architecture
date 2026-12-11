import { useState } from 'react'
import type { ChartDatum } from '@/types/dashboard'

interface ColumnChartProps {
  data: ChartDatum[]
  color: string
  unit: string
}

const W = 420
const H = 180
const PAD = { top: 22, right: 8, bottom: 26, left: 28 }
const BAR_MAX = 24

function niceMax(v: number): number {
  if (v <= 4) return 4
  return Math.ceil(v / 2) * 2
}

export default function ColumnChart({ data, color, unit }: ColumnChartProps) {
  const [hover, setHover] = useState<number | null>(null)
  const max = niceMax(Math.max(...data.map(d => d.value), 1))
  const plotW = W - PAD.left - PAD.right
  const plotH = H - PAD.top - PAD.bottom
  const slot = plotW / data.length
  const barW = Math.min(BAR_MAX, slot * 0.6)
  const ticks = [0, max / 2, max]
  const y = (v: number) => PAD.top + plotH - (v / max) * plotH

  return (
    <svg viewBox={`0 0 ${W} ${H}`} className="w-full" role="img" aria-label={`${unit} per day`}>
      {ticks.map(t => (
        <g key={t}>
          <line x1={PAD.left} x2={W - PAD.right} y1={y(t)} y2={y(t)} stroke="#e5e7eb" strokeWidth="1" />
          <text x={PAD.left - 6} y={y(t) + 3} textAnchor="end" className="fill-gray-500 text-[10px]">
            {t}
          </text>
        </g>
      ))}

      {data.map((d, i) => {
        const cx = PAD.left + slot * i + slot / 2
        const h = (d.value / max) * plotH
        const x = cx - barW / 2
        const top = y(d.value)
        const r = Math.min(4, barW / 2, h)
        const isHover = hover === i
        return (
          <g key={d.label} onMouseEnter={() => setHover(i)} onMouseLeave={() => setHover(null)}>
            {/* Wider invisible hit area than the mark itself. */}
            <rect x={cx - slot / 2} y={PAD.top} width={slot} height={plotH} fill="transparent" />
            {h > 0 && (
              // 4px rounded data end, square at the baseline.
              <path
                d={`M ${x} ${top + h} V ${top + r} Q ${x} ${top} ${x + r} ${top} H ${x + barW - r} Q ${x + barW} ${top} ${x + barW} ${top + r} V ${top + h} Z`}
                fill={color}
                opacity={hover === null || isHover ? 1 : 0.45}
              />
            )}
            {isHover && (
              <text x={cx} y={top - 6} textAnchor="middle" className="fill-gray-900 text-[11px] font-semibold">
                {d.value}
              </text>
            )}
            <text x={cx} y={H - 8} textAnchor="middle" className="fill-gray-500 text-[10px]">
              {d.label}
            </text>
            <title>{`${d.label}: ${d.value} ${unit}`}</title>
          </g>
        )
      })}
    </svg>
  )
}
