// Mirrors the back-end Dashboard slice.

export interface ChartDatum {
  label: string
  value: number
}

export interface DashboardTask {
  id: number
  title: string
  boardId: number
  boardName: string
  stepName: string
  updatedAt: string
}

/** Tasks in the boards the user can see: every board for an admin, otherwise only the boards they have access to. */
export interface Dashboard {
  totals: { total: number; inProgress: number; done: number; boards: number }
  byStep: ChartDatum[]
  /** Last 7 days (UTC), oldest first. `date` is "YYYY-MM-DD". */
  completedPerDay: { date: string; value: number }[]
  byBoard: ChartDatum[]
  recent: DashboardTask[]
}
