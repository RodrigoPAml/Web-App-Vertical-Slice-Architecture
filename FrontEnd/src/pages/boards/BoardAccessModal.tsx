import { useState } from 'react'
import { boardsService } from '@/services/boards'
import { useAsync } from '@/hooks/useAsync'
import { useAuth } from '@/context/AuthContext'
import { useToast } from '@/context/ToastContext'
import Modal from '@/components/ui/Modal'
import Input from '@/components/forms/Input'
import LoadingSpinner from '@/components/feedback/LoadingSpinner'
import ErrorMessage from '@/components/feedback/ErrorMessage'
import { getInitials } from '@/utils/user'
import { BoardAccessLevel } from '@/types/boards'
import { UserProfile } from '@/types/auth'

interface BoardAccessModalProps {
  boardId: number
  boardName: string
  onClose: () => void
}

const NONE = 'none'

export default function BoardAccessModal({ boardId, boardName, onClose }: BoardAccessModalProps) {
  const { user: me } = useAuth()
  const toast = useToast()
  const [search, setSearch] = useState('')
  const [savingId, setSavingId] = useState<string | null>(null)
  const { data, loading, error, reload } = useAsync(() => boardsService.getAccess(boardId), [boardId])

  async function change(userId: string, name: string, value: string) {
    setSavingId(userId)
    try {
      await boardsService.setAccess(boardId, userId, value === NONE ? null : (Number(value) as BoardAccessLevel))
      toast.success(value === NONE ? `${name} no longer has access.` : `Access updated for ${name}.`)
      reload()
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not change the access.')
    } finally {
      setSavingId(null)
    }
  }

  const term = search.trim().toLowerCase()
  const users = (data ?? []).filter(u => !term || u.name.toLowerCase().includes(term) || u.email.toLowerCase().includes(term))
  const withAccess = (data ?? []).filter(u => u.accessLevel !== null).length

  return (
    <Modal title={`Access to "${boardName}"`} onClose={onClose} size="md">
      <p className="mb-4 text-sm text-gray-500">
        Choose who can use this board. <strong className="font-medium text-gray-700">Read</strong> can only look at it,{' '}
        <strong className="font-medium text-gray-700">Write</strong> can change it. Admins can always edit every board, but only
        appear as an assignee here when they are added.
      </p>

      <Input placeholder="Search by name or email" aria-label="Search users" value={search} onChange={e => setSearch(e.target.value)} />

      {error && <div className="mt-3"><ErrorMessage message={error} /></div>}
      {loading && !data ? (
        <LoadingSpinner />
      ) : (
        data && (
          <>
            <p className="mb-1 mt-3 text-xs text-gray-400">
              {withAccess} of {data.length} {data.length === 1 ? 'user has' : 'users have'} access
            </p>
            <ul className="max-h-80 divide-y divide-gray-100 overflow-y-auto rounded-lg border border-gray-200">
              {users.map(u => {
                const isSelf = u.userId === me?.id
                const locked = isSelf && !me?.isAdmin
                const admin = u.profile === UserProfile.Admin
                return (
                  <li key={u.userId} className="flex items-center gap-3 px-3 py-2.5">
                    <span
                      className={`flex h-9 w-9 shrink-0 items-center justify-center rounded-full text-xs font-semibold ${
                        u.accessLevel === null ? 'bg-gray-100 text-gray-400' : 'bg-primary/10 text-primary'
                      }`}
                      aria-hidden="true"
                    >
                      {getInitials(u.name)}
                    </span>
                    <div className="min-w-0 flex-1">
                      <p className="flex items-center gap-1.5 truncate text-sm font-medium text-gray-900">
                        <span className="truncate">{u.name}</span>
                        {isSelf && <span className="text-xs font-normal text-gray-400">(you)</span>}
                        {admin && (
                          <span className="rounded-full bg-purple-50 px-2 py-0.5 text-[10px] font-medium text-purple-700 ring-1 ring-inset ring-purple-200">
                            Admin
                          </span>
                        )}
                      </p>
                      <p className="truncate text-xs text-gray-500">{u.email}</p>
                    </div>
                    <select
                      aria-label={`Access for ${u.name}`}
                      value={u.accessLevel === null ? NONE : String(u.accessLevel)}
                      disabled={locked || savingId === u.userId}
                      title={locked ? "You can't reduce your own access" : undefined}
                      onChange={e => void change(u.userId, u.name, e.target.value)}
                      className="rounded-md border border-gray-300 bg-white px-2 py-1.5 text-sm outline-none focus:border-primary focus:ring-2 focus:ring-primary/20 disabled:bg-gray-50 disabled:text-gray-400"
                    >
                      <option value={NONE}>No access</option>
                      <option value={BoardAccessLevel.Read}>Read</option>
                      <option value={BoardAccessLevel.Write}>Write</option>
                    </select>
                  </li>
                )
              })}
              {users.length === 0 && <li className="px-3 py-6 text-center text-sm text-gray-400">No users found</li>}
            </ul>
          </>
        )
      )}
    </Modal>
  )
}
