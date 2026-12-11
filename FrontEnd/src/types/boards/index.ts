// Mirrors the back-end Boards and Tasks slices (<Slice>.Models.cs).

import type { UserProfile } from '../auth'

export const BoardAccessLevel = { Read: 0, Write: 1 } as const
export type BoardAccessLevel = (typeof BoardAccessLevel)[keyof typeof BoardAccessLevel]

export interface BoardOption {
  id: number
  name: string
  description: string | null
  accessLevel: BoardAccessLevel
  taskCount: number
}

export interface CreateBoardRequest {
  name: string
  description?: string
}

export interface TaskFields {
  title: string
  description?: string
  assigneeId?: string | null
  /** "YYYY-MM-DD" */
  dueDate?: string | null
}

export interface CreateTaskRequest extends TaskFields {
  stepId: number
}

/** A user who can see a board, so can be picked as a task assignee. */
/** A system user plus the access they were explicitly given on one board (null = none). */
export interface BoardAccessUser {
  userId: string
  name: string
  email: string
  profile: UserProfile
  accessLevel: BoardAccessLevel | null
}

export interface BoardMember {
  id: string
  name: string
  email: string
}

export interface BoardTask {
  id: number
  title: string
  description: string | null
  assigneeId: string | null
  assigneeName: string | null
  /** "YYYY-MM-DD" */
  dueDate: string | null
  createdAt: string
  updatedAt: string
}

export interface BoardStep {
  id: number
  name: string
  order: number
  tasks: BoardTask[]
}

export interface BoardTasks {
  id: number
  name: string
  description: string | null
  accessLevel: BoardAccessLevel
  steps: BoardStep[]
}
