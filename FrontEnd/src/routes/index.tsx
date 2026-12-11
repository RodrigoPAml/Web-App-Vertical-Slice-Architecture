import { createBrowserRouter } from 'react-router-dom'
import RootLayout from '@/layouts/RootLayout'
import RequireAuth from '@/routes/RequireAuth'
import RequireAdmin from '@/routes/RequireAdmin'
import LoginPage from '@/pages/auth/LoginPage'
import HomePage from '@/pages/home/HomePage'
import BoardsListPage from '@/pages/boards/BoardsListPage'
import BoardPage from '@/pages/boards/BoardPage'
import AdminUsersPage from '@/pages/admin/AdminUsersPage'
import AdminLogsPage from '@/pages/admin/AdminLogsPage'
import AdminRequestsPage from '@/pages/admin/AdminRequestsPage'
import ProfilePage from '@/pages/profile/ProfilePage'
import NotFoundPage from '@/pages/errors/NotFoundPage'
import { ROUTES } from '@/constants/routes'

const router = createBrowserRouter([
  { path: ROUTES.LOGIN, element: <LoginPage /> },
  {
    element: <RequireAuth />,
    children: [
      {
        element: <RootLayout />,
        children: [
          { index: true, element: <HomePage /> },
          { path: ROUTES.BOARDS, element: <BoardsListPage /> },
          { path: `${ROUTES.BOARDS}/:boardId`, element: <BoardPage /> },
          { path: ROUTES.PROFILE, element: <ProfilePage /> },
          {
            element: <RequireAdmin />,
            children: [
              { path: ROUTES.ADMIN.USERS, element: <AdminUsersPage /> },
              { path: ROUTES.ADMIN.LOGS, element: <AdminLogsPage /> },
              { path: ROUTES.ADMIN.REQUESTS, element: <AdminRequestsPage /> },
            ],
          },
        ],
      },
    ],
  },
  { path: '*', element: <NotFoundPage /> },
])

export default router
