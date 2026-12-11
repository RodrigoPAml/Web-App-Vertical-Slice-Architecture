// Mirrors the back-end AdminLogs slices.

export const LogSeverity = { Info: 0, Warning: 1, Error: 2, Critical: 3 } as const
export type LogSeverity = (typeof LogSeverity)[keyof typeof LogSeverity]

export const LogType = { General: 1, Authentication: 2, Users: 3, Boards: 4, Tasks: 5 } as const
export type LogType = (typeof LogType)[keyof typeof LogType]

export const LogSubType = {
  None: 0,
  Created: 1,
  Updated: 2,
  Deleted: 3,
  Login: 4,
  UpdateMyAccount: 5,
  ForgotPasswordRequested: 6,
  PasswordReset: 7,
  UserAddedToBoard: 8,
  UserRemovedFromBoard: 9,
  TaskMoved: 10,
} as const
export type LogSubType = (typeof LogSubType)[keyof typeof LogSubType]

export interface AdminLog {
  id: number
  severity: LogSeverity
  type: LogType
  subType: LogSubType
  message: string
  responsibleId: string | null
  responsibleName: string | null
  affectedUserId: string | null
  affectedUserName: string | null
  affectedBoardId: number | null
  affectedBoardName: string | null
  affectedTaskId: number | null
  affectedTaskTitle: string | null
  ipAddress: string | null
  createdAt: string
  hasDetails: boolean
}

export interface AdminLogDetailItem {
  id: number
  details: string
  detailsDataType: string
}

export interface AdminLogDetail extends Omit<AdminLog, 'hasDetails'> {
  details: AdminLogDetailItem[]
}

export interface AdminLogsQuery {
  page?: number
  pageSize?: number
  search?: string
  severity?: LogSeverity
  type?: LogType
  subType?: LogSubType
  createdFrom?: string
  createdTo?: string
  sort?: number // 1 CreatedAtDesc, 2 CreatedAtAsc
}
