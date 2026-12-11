import { api } from './api'
import type { BoardAccessLevel, BoardAccessUser, BoardMember, BoardOption, BoardTask, BoardTasks, CreateBoardRequest, CreateTaskRequest, TaskFields } from '@/types/boards'

export const boardsService = {
  getMine: () => api.get<BoardOption[]>('/boards'),
  create: (data: CreateBoardRequest) => api.post<BoardOption>('/boards', data),
  update: (boardId: number, data: CreateBoardRequest) => api.put<boolean>(`/boards/${boardId}`, data),
  remove: (boardId: number) => api.delete<boolean>(`/boards/${boardId}`),
  createStep: (boardId: number, name: string) =>
    api.post<{ id: number; name: string; order: number }>(`/boards/${boardId}/steps`, { name }),
  renameStep: (boardId: number, stepId: number, name: string) =>
    api.put<boolean>(`/boards/${boardId}/steps/${stepId}`, { name }),
  deleteStep: (boardId: number, stepId: number) => api.delete<boolean>(`/boards/${boardId}/steps/${stepId}`),
  /** `stepIds` must contain every step of the board, in the new order. */
  reorderSteps: (boardId: number, stepIds: number[]) =>
    api.put<boolean>(`/boards/${boardId}/steps/order`, { stepIds }),
  createTask: (boardId: number, data: CreateTaskRequest) =>
    api.post<BoardTask & { stepId: number }>(`/boards/${boardId}/tasks`, data),
  getAccess: (boardId: number) => api.get<BoardAccessUser[]>(`/boards/${boardId}/access`),
  /** `null` removes the user's access. */
  setAccess: (boardId: number, userId: string, accessLevel: BoardAccessLevel | null) =>
    api.put<boolean>(`/boards/${boardId}/access/${userId}`, { accessLevel }),
  getMembers: (boardId: number) => api.get<BoardMember[]>(`/boards/${boardId}/members`),
  updateTask: (boardId: number, taskId: number, data: TaskFields) =>
    api.put<boolean>(`/boards/${boardId}/tasks/${taskId}`, data),
  /** `index` is the position in the target step (0 = top); omit it to put the task at the end. */
  moveTask: (boardId: number, taskId: number, stepId: number, index?: number) =>
    api.put<boolean>(`/boards/${boardId}/tasks/${taskId}/step`, { stepId, index }),
  deleteTask: (boardId: number, taskId: number) => api.delete<boolean>(`/boards/${boardId}/tasks/${taskId}`),
  getTasks: (boardId: number) => api.get<BoardTasks>(`/boards/${boardId}/tasks`),
}
