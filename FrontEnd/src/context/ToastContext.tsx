import { createContext, useCallback, useContext, useEffect, useMemo, useRef, useState, type ReactNode } from 'react'

type ToastKind = 'success' | 'error' | 'info'

interface Toast {
  id: number
  kind: ToastKind
  message: string
}

interface ToastApi {
  success: (message: string) => void
  error: (message: string) => void
  info: (message: string) => void
}

const ToastContext = createContext<ToastApi | null>(null)

export function useToast(): ToastApi {
  const ctx = useContext(ToastContext)
  if (!ctx) throw new Error('useToast must be used inside ToastProvider')
  return ctx
}

const DURATION_MS: Record<ToastKind, number> = { success: 4000, info: 4000, error: 7000 }

const styles: Record<ToastKind, { bar: string; icon: string; path: string }> = {
  success: { bar: 'bg-green-500', icon: 'text-green-600', path: 'M9 12.75 11.25 15 15 9.75M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Z' },
  error: { bar: 'bg-red-500', icon: 'text-red-600', path: 'M12 9v3.75m9-.75a9 9 0 1 1-18 0 9 9 0 0 1 18 0Zm-9 3.75h.008v.008H12v-.008Z' },
  info: { bar: 'bg-blue-500', icon: 'text-blue-600', path: 'm11.25 11.25.041-.02a.75.75 0 0 1 1.063.852l-.708 2.836a.75.75 0 0 0 1.063.853l.041-.021M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Zm-9-3.75h.008v.008H12V8.25Z' },
}

function ToastItem({ toast, onClose }: { toast: Toast; onClose: (id: number) => void }) {
  const s = styles[toast.kind]

  useEffect(() => {
    const t = window.setTimeout(() => onClose(toast.id), DURATION_MS[toast.kind])
    return () => window.clearTimeout(t)
  }, [toast.id, toast.kind, onClose])

  return (
    <div
      role={toast.kind === 'error' ? 'alert' : 'status'}
      className="toast-in pointer-events-auto flex w-80 max-w-[calc(100vw-2rem)] items-start gap-3 overflow-hidden rounded-lg border border-gray-200 bg-white py-3 pl-0 pr-3 shadow-lg"
    >
      <span className={`self-stretch w-1 shrink-0 ${s.bar}`} />
      <svg className={`mt-0.5 h-5 w-5 shrink-0 ${s.icon}`} fill="none" viewBox="0 0 24 24" strokeWidth={1.8} stroke="currentColor" aria-hidden="true">
        <path strokeLinecap="round" strokeLinejoin="round" d={s.path} />
      </svg>
      <p className="min-w-0 flex-1 break-words text-sm text-gray-800">{toast.message}</p>
      <button onClick={() => onClose(toast.id)} aria-label="Dismiss" className="rounded p-0.5 text-gray-400 hover:bg-gray-100 hover:text-gray-600">
        ✕
      </button>
    </div>
  )
}

export function ToastProvider({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<Toast[]>([])
  const nextId = useRef(1)

  const close = useCallback((id: number) => setToasts(list => list.filter(t => t.id !== id)), [])

  const push = useCallback((kind: ToastKind, message: string) => {
    setToasts(list => [...list.slice(-3), { id: nextId.current++, kind, message }])
  }, [])

  const api = useMemo<ToastApi>(
    () => ({
      success: m => push('success', m),
      error: m => push('error', m),
      info: m => push('info', m),
    }),
    [push],
  )

  return (
    <ToastContext.Provider value={api}>
      {children}
      <div className="pointer-events-none fixed bottom-4 right-4 z-[60] flex flex-col gap-2">
        {toasts.map(t => (
          <ToastItem key={t.id} toast={t} onClose={close} />
        ))}
      </div>
    </ToastContext.Provider>
  )
}
