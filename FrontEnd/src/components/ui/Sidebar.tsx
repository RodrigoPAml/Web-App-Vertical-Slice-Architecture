import { useState, type ReactNode } from 'react'
import { NavLink, useLocation } from 'react-router-dom'
import { useAuth } from '@/context/AuthContext'
import { ROUTES } from '@/constants/routes'

interface SidebarProps {
  /** Desktop: shrinks to an icon rail. */
  collapsed: boolean
  /** Mobile: whether the overlay drawer is shown. */
  mobileOpen: boolean
  onExpand: () => void
  onNavigate: () => void
}

const icon = 'h-5 w-5 shrink-0'

const HomeIcon = (
  <svg className={icon} fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor" aria-hidden="true">
    <path strokeLinecap="round" strokeLinejoin="round" d="m2.25 12 8.954-8.955a1.126 1.126 0 0 1 1.591 0L21.75 12M4.5 9.75v10.125c0 .621.504 1.125 1.125 1.125H9.75v-4.875c0-.621.504-1.125 1.125-1.125h2.25c.621 0 1.125.504 1.125 1.125V21h4.125c.621 0 1.125-.504 1.125-1.125V9.75M8.25 21h8.25" />
  </svg>
)

const BoardsIcon = (
  <svg className={icon} fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor" aria-hidden="true">
    <path strokeLinecap="round" strokeLinejoin="round" d="M9 4.5v15M15 4.5v9M5.25 4.5h13.5a1.5 1.5 0 0 1 1.5 1.5v12a1.5 1.5 0 0 1-1.5 1.5H5.25a1.5 1.5 0 0 1-1.5-1.5V6a1.5 1.5 0 0 1 1.5-1.5Z" />
  </svg>
)

const AdminIcon = (
  <svg className={icon} fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor" aria-hidden="true">
    <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75 11.25 15 15 9.75m-3-7.036A11.959 11.959 0 0 1 3.598 6 11.99 11.99 0 0 0 3 9.749c0 5.592 3.824 10.29 9 11.623 5.176-1.332 9-6.03 9-11.622 0-1.31-.21-2.571-.598-3.751h-.152c-3.196 0-6.1-1.248-8.25-3.285Z" />
  </svg>
)

const smallIcon = 'h-4 w-4 shrink-0'

const UsersIcon = (
  <svg className={smallIcon} fill="none" viewBox="0 0 24 24" strokeWidth={1.7} stroke="currentColor" aria-hidden="true">
    <path strokeLinecap="round" strokeLinejoin="round" d="M15 19.128a9.38 9.38 0 0 0 2.625.372 9.337 9.337 0 0 0 4.121-.952 4.125 4.125 0 0 0-7.533-2.493M15 19.128v-.003c0-1.113-.285-2.16-.786-3.07M15 19.128v.106A12.318 12.318 0 0 1 8.624 21c-2.331 0-4.512-.645-6.374-1.766l-.001-.109a6.375 6.375 0 0 1 11.964-3.07M12 6.375a3.375 3.375 0 1 1-6.75 0 3.375 3.375 0 0 1 6.75 0Zm8.25 2.25a2.625 2.625 0 1 1-5.25 0 2.625 2.625 0 0 1 5.25 0Z" />
  </svg>
)

const LogsIcon = (
  <svg className={smallIcon} fill="none" viewBox="0 0 24 24" strokeWidth={1.7} stroke="currentColor" aria-hidden="true">
    <path strokeLinecap="round" strokeLinejoin="round" d="M19.5 14.25v-2.625a3.375 3.375 0 0 0-3.375-3.375h-1.5A1.125 1.125 0 0 1 13.5 7.125v-1.5a3.375 3.375 0 0 0-3.375-3.375H8.25m0 12.75h7.5m-7.5 3H12M10.5 2.25H5.625c-.621 0-1.125.504-1.125 1.125v17.25c0 .621.504 1.125 1.125 1.125h12.75c.621 0 1.125-.504 1.125-1.125V11.25a9 9 0 0 0-9-9Z" />
  </svg>
)

const RequestsIcon = (
  <svg className={smallIcon} fill="none" viewBox="0 0 24 24" strokeWidth={1.7} stroke="currentColor" aria-hidden="true">
    <path strokeLinecap="round" strokeLinejoin="round" d="M7.5 21 3 16.5m0 0L7.5 12M3 16.5h13.5m0-13.5L21 7.5m0 0L16.5 12M21 7.5H7.5" />
  </svg>
)

const Chevron = ({ open }: { open: boolean }) => (
  <svg
    className={`h-4 w-4 shrink-0 transition-transform ${open ? 'rotate-90' : ''}`}
    fill="none"
    viewBox="0 0 24 24"
    strokeWidth={2}
    stroke="currentColor"
    aria-hidden="true"
  >
    <path strokeLinecap="round" strokeLinejoin="round" d="m8.25 4.5 7.5 7.5-7.5 7.5" />
  </svg>
)

const base = 'flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium transition-colors'
const active = 'bg-white text-primary shadow-sm'
const idle = 'text-gray-600 hover:bg-slate-200 hover:text-gray-900'

export default function Sidebar({ collapsed, mobileOpen, onExpand, onNavigate }: SidebarProps) {
  const { user } = useAuth()
  const { pathname } = useLocation()
  const inAdmin = pathname.startsWith('/admin')
  const [adminOpen, setAdminOpen] = useState(inAdmin)

  // The rail only exists on desktop; on mobile the drawer is always full width.
  const rail = collapsed
  const label = (text: string): ReactNode => <span className={rail ? 'md:hidden' : ''}>{text}</span>

  const leaf = ({ isActive }: { isActive: boolean }) =>
    `${base} ${isActive ? active : idle} ${rail ? 'md:justify-center md:px-0' : ''}`
  const child = ({ isActive }: { isActive: boolean }) =>
    `flex items-center gap-2.5 rounded-md px-3 py-1.5 text-sm transition-colors ${isActive ? 'bg-white font-medium text-primary shadow-sm' : 'text-gray-600 hover:bg-slate-200 hover:text-gray-900'}`

  function toggleAdmin() {
    // In the rail there is no room for children: expand the bar and open the group.
    if (rail) onExpand()
    setAdminOpen(o => (rail ? true : !o))
  }

  return (
    <aside
      className={`${mobileOpen ? 'flex' : 'hidden'} absolute inset-y-0 left-0 z-30 w-60 shrink-0 flex-col gap-1 border-r border-slate-300 bg-slate-100 p-3 transition-[width] md:static md:flex ${
        rail ? 'md:w-16' : 'md:w-60'
      }`}
    >
      <nav aria-label="Main" className="flex flex-col gap-1">
        <NavLink to={ROUTES.HOME} end className={leaf} onClick={onNavigate} title="Home">
          {HomeIcon}
          {label('Home')}
        </NavLink>

        <NavLink to={ROUTES.BOARDS} className={leaf} onClick={onNavigate} title="My boards">
          {BoardsIcon}
          {label('My boards')}
        </NavLink>

        {user?.isAdmin && (
          <div>
            <button
              type="button"
              onClick={toggleAdmin}
              aria-expanded={adminOpen && !rail}
              title="Admin"
              className={`${base} w-full ${inAdmin ? 'text-primary' : idle} ${rail ? 'md:justify-center md:px-0' : ''}`}
            >
              {AdminIcon}
              <span className={`flex-1 text-left ${rail ? 'md:hidden' : ''}`}>Admin</span>
              <span className={rail ? 'md:hidden' : ''}>
                <Chevron open={adminOpen} />
              </span>
            </button>

            {adminOpen && (
              <div className={`ml-5 mt-1 flex flex-col gap-0.5 border-l border-gray-200 pl-3 ${rail ? 'md:hidden' : ''}`}>
                <NavLink to={ROUTES.ADMIN.USERS} className={child} onClick={onNavigate}>
                  {UsersIcon}
                  Users
                </NavLink>
                <NavLink to={ROUTES.ADMIN.LOGS} className={child} onClick={onNavigate}>
                  {LogsIcon}
                  Logs
                </NavLink>
                <NavLink to={ROUTES.ADMIN.REQUESTS} className={child} onClick={onNavigate}>
                  {RequestsIcon}
                  HTTP requests
                </NavLink>
              </div>
            )}
          </div>
        )}
      </nav>
    </aside>
  )
}
