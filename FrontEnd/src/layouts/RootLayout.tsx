import { useState } from 'react'
import { Outlet } from 'react-router-dom'
import Sidebar from '@/components/ui/Sidebar'
import Logo from '@/components/ui/Logo'
import UserMenu from '@/components/ui/UserMenu'

const COLLAPSED_KEY = 'sidebar_collapsed'

export default function RootLayout() {
  const [mobileOpen, setMobileOpen] = useState(false)
  const [collapsed, setCollapsed] = useState(() => localStorage.getItem(COLLAPSED_KEY) === '1')

  function setCollapsedPersisted(value: boolean) {
    setCollapsed(value)
    localStorage.setItem(COLLAPSED_KEY, value ? '1' : '0')
  }

  function toggleSidebar() {
    // Desktop collapses to a rail; mobile opens/closes the drawer.
    if (window.matchMedia('(min-width: 768px)').matches) setCollapsedPersisted(!collapsed)
    else setMobileOpen(o => !o)
  }

  const closeMobile = () => setMobileOpen(false)

  return (
    <div className="flex h-screen flex-col">
      <header className="flex h-14 shrink-0 items-center gap-3 border-b border-gray-300 bg-white px-4 shadow-sm">
        <button
          onClick={toggleSidebar}
          aria-label="Toggle menu"
          className="rounded-md p-1.5 text-gray-600 hover:bg-gray-100"
        >
          <svg className="h-5 w-5" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor">
            <path strokeLinecap="round" strokeLinejoin="round" d="M3.75 6.75h16.5M3.75 12h16.5M3.75 17.25h16.5" />
          </svg>
        </button>
        <Logo className="h-8 w-8" />
        <span className="text-base font-semibold text-gray-900">Tasks Manager</span>
        <div className="ml-auto">
          <UserMenu />
        </div>
      </header>

      <div className="relative flex min-h-0 flex-1">
        {mobileOpen && <div className="fixed inset-0 z-20 bg-black/30 md:hidden" onClick={closeMobile} />}
        <Sidebar
          collapsed={collapsed}
          mobileOpen={mobileOpen}
          onExpand={() => setCollapsedPersisted(false)}
          onNavigate={closeMobile}
        />
        <main className="min-w-0 flex-1 overflow-auto">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
