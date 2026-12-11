// Mirrors the back-end AdminHttpRequestLogs slices.

export interface HttpRequestLog {
  id: number
  method: string
  path: string
  queryParams: string | null
  userEmail: string | null
  userId: string | null
  statusCode: number
  durationMs: number
  ip: string | null
  origin: string | null
  error: string | null
  createdAt: string
}

export interface HttpRequestLogsQuery {
  page?: number
  pageSize?: number
  search?: string
  method?: string
  statusCode?: number
  createdFrom?: string
  createdTo?: string
  sort?: number // 1 CreatedAtDesc, 2 CreatedAtAsc, 3 DurationMsDesc, 4 DurationMsAsc
}
