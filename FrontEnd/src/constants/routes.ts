export const ROUTES = {
  HOME: '/',
  LOGIN: '/login',
  BOARDS: '/boards',
  PROFILE: '/profile',
  board: (id: number | string) => `/boards/${id}`,
  ADMIN: {
    USERS: '/admin/users',
    LOGS: '/admin/logs',
    REQUESTS: '/admin/requests',
  },
} as const
