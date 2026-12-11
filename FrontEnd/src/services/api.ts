import { API_BASE_URL } from '@/constants/api'
import type { ApiResponse } from '@/types/api'

export class ApiError extends Error {
  code: number
  constructor(message: string, code: number) {
    super(message)
    this.code = code
  }
}

/** Fired when the API answers 401 on a non-auth route (session expired). */
export const UNAUTHORIZED_EVENT = 'api:unauthorized'

type Params = Record<string, string | number | boolean | undefined | null>

function toQuery(params?: Params): string {
  if (!params) return ''
  const qs = new URLSearchParams()
  for (const [key, value] of Object.entries(params)) {
    if (value !== undefined && value !== null && value !== '') qs.set(key, String(value))
  }
  const s = qs.toString()
  return s ? `?${s}` : ''
}

async function request<T>(path: string, init: RequestInit = {}, params?: Params): Promise<T> {
  let res: Response
  try {
    res = await fetch(`${API_BASE_URL}${path}${toQuery(params)}`, {
      headers: { 'Content-Type': 'application/json' },
      credentials: 'include',
      ...init,
    })
  } catch {
    throw new ApiError('Could not reach the server.', 0)
  }

  if (res.status === 401 && !path.startsWith('/auth/login')) {
    window.dispatchEvent(new Event(UNAUTHORIZED_EVENT))
  }

  let body: ApiResponse<T> | null = null
  try {
    body = (await res.json()) as ApiResponse<T>
  } catch {
    /* empty or non-JSON body */
  }

  if (!res.ok || !body?.success) {
    throw new ApiError(body?.message || `Request failed (${res.status}).`, res.status)
  }
  return body.data as T
}

export const api = {
  get: <T>(path: string, params?: Params) => request<T>(path, {}, params),
  put: <T>(path: string, body?: unknown) =>
    request<T>(path, { method: 'PUT', body: body === undefined ? undefined : JSON.stringify(body) }),
  delete: <T>(path: string) => request<T>(path, { method: 'DELETE' }),
  post: <T>(path: string, body?: unknown) =>
    request<T>(path, { method: 'POST', body: body === undefined ? undefined : JSON.stringify(body) }),
}
