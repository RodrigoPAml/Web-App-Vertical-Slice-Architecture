import { useCallback, useEffect, useState } from 'react'

interface AsyncState<T> {
  data: T | null
  loading: boolean
  error: string | null
  reload: () => void
}

interface Settled<T> {
  key: string
  data: T | null
  error: string | null
}

/** Runs `fetcher` on mount and whenever `deps` change (deps must be serializable). Stale responses are ignored. */
export function useAsync<T>(fetcher: () => Promise<T>, deps: unknown[]): AsyncState<T> {
  const [tick, setTick] = useState(0)
  const [settled, setSettled] = useState<Settled<T> | null>(null)
  const key = JSON.stringify([deps, tick])

  useEffect(() => {
    let cancelled = false
    fetcher()
      .then(data => !cancelled && setSettled({ key, data, error: null }))
      .catch((e: unknown) => {
        if (!cancelled) setSettled({ key, data: null, error: e instanceof Error ? e.message : 'Something went wrong.' })
      })
    return () => {
      cancelled = true
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [key])

  const reload = useCallback(() => setTick(t => t + 1), [])
  const current = settled?.key === key
  return {
    // Keep showing the previous data while a new request is in flight.
    data: settled?.data ?? null,
    loading: !current,
    error: current ? settled.error : null,
    reload,
  }
}
