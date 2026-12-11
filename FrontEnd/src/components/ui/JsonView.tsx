import { useState } from 'react'

const TOKEN = /("(?:\\.|[^"\\])*")(\s*:)?|\b(true|false|null)\b|-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?/g

/** Pretty-printed, syntax-colored JSON. Rendered as React nodes (never as HTML). */
function highlight(json: string) {
  const parts: React.ReactNode[] = []
  let last = 0
  let key = 0
  for (const m of json.matchAll(TOKEN)) {
    const start = m.index
    if (start > last) parts.push(json.slice(last, start))
    const [text, str, colon, literal] = m
    let cls = 'text-amber-300' // number
    if (str) cls = colon ? 'text-sky-300' : 'text-emerald-300'
    else if (literal) cls = literal === 'null' ? 'text-gray-400' : 'text-violet-300'
    if (str && colon) {
      parts.push(<span key={key++} className={cls}>{str}</span>, colon)
    } else {
      parts.push(<span key={key++} className={cls}>{text}</span>)
    }
    last = start + text.length
  }
  if (last < json.length) parts.push(json.slice(last))
  return parts
}

/** Re-indents a JSON string; anything that isn't valid JSON is shown as it came. */
function formatJson(raw: string): { text: string; valid: boolean } {
  try {
    return { text: JSON.stringify(JSON.parse(raw), null, 2), valid: true }
  } catch {
    return { text: raw, valid: false }
  }
}

export default function JsonView({ value }: { value: string }) {
  const { text, valid } = formatJson(value)
  const [copied, setCopied] = useState(false)

  async function copy() {
    try {
      await navigator.clipboard.writeText(text)
      setCopied(true)
      window.setTimeout(() => setCopied(false), 1500)
    } catch {
      /* clipboard not available (e.g. insecure context) */
    }
  }

  return (
    <div className="relative overflow-hidden rounded-lg bg-slate-900">
      <button
        type="button"
        onClick={() => void copy()}
        className="absolute right-2 top-2 rounded bg-white/10 px-2 py-1 text-xs text-slate-200 transition hover:bg-white/20"
      >
        {copied ? 'Copied' : 'Copy'}
      </button>
      <pre className="max-h-80 overflow-auto p-4 pr-16 text-xs leading-relaxed text-slate-100">
        <code>{valid ? highlight(text) : text}</code>
      </pre>
    </div>
  )
}
