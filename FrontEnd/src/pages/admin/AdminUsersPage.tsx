import { useState } from 'react'
import { adminService } from '@/services/admin'
import { useAsync } from '@/hooks/useAsync'
import { useAuth } from '@/context/AuthContext'
import { useToast } from '@/context/ToastContext'
import Input from '@/components/forms/Input'
import Select from '@/components/ui/Select'
import Button from '@/components/ui/Button'
import ConfirmModal from '@/components/ui/ConfirmModal'
import Pagination from '@/components/ui/Pagination'
import FilterPanel from '@/components/ui/FilterPanel'
import { PencilIcon, PlusIcon, TrashIcon } from '@/components/ui/icons'
import LoadingSpinner from '@/components/feedback/LoadingSpinner'
import ErrorMessage from '@/components/feedback/ErrorMessage'
import UserFormModal from './UserFormModal'
import { formatRelative, formatDateTime } from '@/utils/formatters'
import { getInitials } from '@/utils/user'
import { UserProfile } from '@/types/auth'
import type { AdminUser } from '@/types/admin'

const PAGE_SIZE = 10

function ProfilePill({ profile }: { profile: UserProfile }) {
  const admin = profile === UserProfile.Admin
  return (
    <span
      className={`inline-flex items-center rounded-full px-2.5 py-1 text-xs font-medium ring-1 ring-inset ${
        admin ? 'bg-purple-50 text-purple-700 ring-purple-200' : 'bg-gray-100 text-gray-700 ring-gray-200'
      }`}
    >
      {admin ? 'Admin' : 'Normal'}
    </span>
  )
}

function StatusPill({ active }: { active: boolean }) {
  return (
    <span
      className={`inline-flex items-center gap-1.5 rounded-full px-2.5 py-1 text-xs font-medium ring-1 ring-inset ${
        active ? 'bg-green-50 text-green-700 ring-green-200' : 'bg-red-50 text-red-700 ring-red-200'
      }`}
    >
      <span className={`h-1.5 w-1.5 rounded-full ${active ? 'bg-green-500' : 'bg-red-500'}`} aria-hidden="true" />
      {active ? 'Active' : 'Inactive'}
    </span>
  )
}

export default function AdminUsersPage() {
  const { user: me } = useAuth()
  const toast = useToast()
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [active, setActive] = useState('')
  const [profile, setProfile] = useState('')
  const [sort, setSort] = useState('1')

  // null = closed, 'new' = creating, otherwise the user being edited.
  const [editing, setEditing] = useState<AdminUser | 'new' | null>(null)
  const [deleting, setDeleting] = useState<AdminUser | null>(null)
  const [deleteBusy, setDeleteBusy] = useState(false)

  const { data, loading, error, reload } = useAsync(
    () =>
      adminService.getUsers({
        page,
        pageSize: PAGE_SIZE,
        search: search || undefined,
        active: active === '' ? undefined : active === 'true',
        profile: profile === '' ? undefined : (Number(profile) as UserProfile),
        sort: Number(sort),
      }),
    [page, search, active, profile, sort],
  )

  // Any filter change goes back to the first page.
  const filter = <T,>(set: (v: T) => void) => (v: T) => {
    set(v)
    setPage(1)
  }

  const activeCount = [search, active, profile].filter(Boolean).length + (sort !== '1' ? 1 : 0)

  function clear() {
    setSearch('')
    setActive('')
    setProfile('')
    setSort('1')
    setPage(1)
  }

  async function confirmDelete() {
    if (!deleting) return
    setDeleteBusy(true)
    try {
      await adminService.deleteUser(deleting.id)
      toast.success(`${deleting.name} was deleted.`)
      setDeleting(null)
      // Deleting the last row of a page would leave it empty: step back one page.
      if (data && data.items.length === 1 && page > 1) setPage(page - 1)
      else reload()
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not delete the user.')
    } finally {
      setDeleteBusy(false)
    }
  }

  return (
    <div className="mx-auto max-w-6xl p-6">
      <div className="mb-5 flex flex-wrap items-end justify-between gap-3">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Users</h1>
          <p className="text-sm text-gray-500">Create, edit and remove the people who can sign in.</p>
        </div>
        <Button onClick={() => setEditing('new')}>
          <PlusIcon className="mr-1.5 h-4 w-4" />
          New user
        </Button>
      </div>

      <FilterPanel activeCount={activeCount} onClear={clear}>
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
          <Input label="Search" placeholder="Name or email" value={search} onChange={e => filter(setSearch)(e.target.value)} />
          <Select label="Status" value={active} onChange={e => filter(setActive)(e.target.value)}>
            <option value="">All</option>
            <option value="true">Active</option>
            <option value="false">Inactive</option>
          </Select>
          <Select label="Profile" value={profile} onChange={e => filter(setProfile)(e.target.value)}>
            <option value="">All</option>
            <option value={UserProfile.Normal}>Normal</option>
            <option value={UserProfile.Admin}>Admin</option>
          </Select>
          <Select label="Sort" value={sort} onChange={e => filter(setSort)(e.target.value)}>
            <option value="1">Name (A-Z)</option>
            <option value="2">Name (Z-A)</option>
            <option value="3">Email (A-Z)</option>
            <option value="4">Email (Z-A)</option>
          </Select>
        </div>
      </FilterPanel>

      {error && <ErrorMessage message={error} />}
      {loading && !data ? (
        <LoadingSpinner />
      ) : (
        data && (
          <>
            <div className="overflow-hidden rounded-xl border border-gray-200 bg-white shadow-sm">
              <div className="overflow-x-auto">
                <table className="min-w-full text-left text-sm">
                  <thead className="border-b border-gray-200 bg-gray-50 text-xs uppercase tracking-wide text-gray-500">
                    <tr>
                      <th className="px-4 py-3 font-medium">User</th>
                      <th className="px-4 py-3 font-medium">Profile</th>
                      <th className="px-4 py-3 font-medium">Status</th>
                      <th className="px-4 py-3 font-medium">Boards</th>
                      <th className="px-4 py-3 font-medium">Created</th>
                      <th className="w-24 px-4 py-3" />
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-100">
                    {data.items.map(u => {
                      const isSelf = u.id === me?.id
                      return (
                        <tr key={u.id} className="transition hover:bg-gray-50">
                          <td className="px-4 py-3">
                            <div className="flex items-center gap-3">
                              <span
                                className={`flex h-9 w-9 shrink-0 items-center justify-center rounded-full text-xs font-semibold ${
                                  u.active ? 'bg-primary/10 text-primary' : 'bg-gray-100 text-gray-400'
                                }`}
                                aria-hidden="true"
                              >
                                {getInitials(u.name)}
                              </span>
                              <div className="min-w-0">
                                <p className="truncate font-medium text-gray-900">
                                  {u.name}
                                  {isSelf && <span className="ml-1.5 text-xs font-normal text-gray-400">(you)</span>}
                                </p>
                                <p className="truncate text-xs text-gray-500">{u.email}</p>
                              </div>
                            </div>
                          </td>
                          <td className="px-4 py-3">
                            <ProfilePill profile={u.profile} />
                          </td>
                          <td className="px-4 py-3">
                            <StatusPill active={u.active} />
                          </td>
                          <td className="px-4 py-3 text-gray-700">{u.profile === UserProfile.Admin ? 'All' : u.boardCount}</td>
                          <td className="whitespace-nowrap px-4 py-3">
                            <p className="text-gray-700" title={formatDateTime(u.createdAt)}>
                              {formatRelative(u.createdAt)}
                            </p>
                            {u.createdByName && <p className="text-xs text-gray-400">by {u.createdByName}</p>}
                          </td>
                          <td className="px-4 py-3">
                            <div className="flex justify-end gap-1">
                              <button
                                onClick={() => setEditing(u)}
                                aria-label={`Edit ${u.name}`}
                                title="Edit"
                                className="rounded-md p-1.5 text-gray-500 transition hover:bg-gray-100 hover:text-primary focus:outline-none focus:ring-2 focus:ring-primary/30"
                              >
                                <PencilIcon />
                              </button>
                              <button
                                onClick={() => setDeleting(u)}
                                disabled={isSelf}
                                aria-label={`Delete ${u.name}`}
                                title={isSelf ? "You can't delete your own account" : 'Delete'}
                                className="rounded-md p-1.5 text-gray-500 transition hover:bg-red-50 hover:text-red-600 focus:outline-none focus:ring-2 focus:ring-red-300 disabled:cursor-not-allowed disabled:opacity-30 disabled:hover:bg-transparent disabled:hover:text-gray-500"
                              >
                                <TrashIcon />
                              </button>
                            </div>
                          </td>
                        </tr>
                      )
                    })}
                    {data.items.length === 0 && (
                      <tr>
                        <td colSpan={6} className="px-4 py-10 text-center text-gray-400">
                          No users found
                        </td>
                      </tr>
                    )}
                  </tbody>
                </table>
              </div>
            </div>
            <Pagination page={data.page} totalPages={data.totalPages} total={data.total} onChange={setPage} />
          </>
        )
      )}

      {editing && (
        <UserFormModal
          user={editing === 'new' ? undefined : editing}
          isSelf={editing !== 'new' && editing.id === me?.id}
          onClose={() => setEditing(null)}
          onSaved={() => {
            setEditing(null)
            reload()
          }}
        />
      )}

      {deleting && (
        <ConfirmModal
          title="Delete user"
          message={`Delete ${deleting.name}? They will no longer be able to sign in. Boards and tasks they created stay as they are.`}
          busy={deleteBusy}
          onConfirm={confirmDelete}
          onCancel={() => setDeleting(null)}
        />
      )}
    </div>
  )
}
