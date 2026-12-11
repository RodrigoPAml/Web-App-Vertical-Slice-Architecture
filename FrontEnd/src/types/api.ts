export interface ApiResponse<T> {
  data: T | null
  message: string | null
  success: boolean
  code: number
}

export interface PagedResponse<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
  totalPages: number
}
