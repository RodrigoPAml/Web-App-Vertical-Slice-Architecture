import { LogSeverity, LogSubType, LogType } from '@/types/admin'

export const severityLabels: Record<LogSeverity, string> = {
  [LogSeverity.Info]: 'Info',
  [LogSeverity.Warning]: 'Warning',
  [LogSeverity.Error]: 'Error',
  [LogSeverity.Critical]: 'Critical',
}

export const logTypeLabels: Record<LogType, string> = {
  [LogType.General]: 'General',
  [LogType.Authentication]: 'Authentication',
  [LogType.Users]: 'Users',
  [LogType.Boards]: 'Boards',
  [LogType.Tasks]: 'Tasks',
}

export const logSubTypeLabels: Record<LogSubType, string> = {
  [LogSubType.None]: 'None',
  [LogSubType.Created]: 'Created',
  [LogSubType.Updated]: 'Updated',
  [LogSubType.Deleted]: 'Deleted',
  [LogSubType.Login]: 'Login',
  [LogSubType.UpdateMyAccount]: 'Update my account',
  [LogSubType.ForgotPasswordRequested]: 'Forgot password requested',
  [LogSubType.PasswordReset]: 'Password reset',
  [LogSubType.UserAddedToBoard]: 'User added to board',
  [LogSubType.UserRemovedFromBoard]: 'User removed from board',
  [LogSubType.TaskMoved]: 'Task moved',
}

export function optionsOf(labels: Record<number, string>): { value: number; label: string }[] {
  return Object.entries(labels).map(([value, label]) => ({ value: Number(value), label }))
}
