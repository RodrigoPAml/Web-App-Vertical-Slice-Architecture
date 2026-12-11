import { useMemo, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { boardsService } from '@/services/boards'
import { useAsync } from '@/hooks/useAsync'
import LoadingSpinner from '@/components/feedback/LoadingSpinner'
import ErrorMessage from '@/components/feedback/ErrorMessage'
import Badge from '@/components/ui/Badge'
import CreateBoardModal from './CreateBoardModal'
import { boardCover } from '@/utils/boardCovers'
import { ROUTES } from '@/constants/routes'
import { BoardAccessLevel } from '@/types/boards'
import type { BoardOption } from '@/types/boards'

function BoardCard({ board }: { board: BoardOption }) {
  const canEdit = board.accessLevel === BoardAccessLevel.Write

  return (
    <Link
      to={ROUTES.board(board.id)}
      className="group flex h-full flex-col overflow-hidden rounded-xl border border-gray-300 bg-white shadow-sm transition hover:-translate-y-1 hover:shadow-lg focus:outline-none focus:ring-2 focus:ring-primary"
    >
      <div className={`relative h-24 overflow-hidden bg-gradient-to-br ${boardCover(board.id)}`}>
        <div className="absolute -right-6 -top-6 h-28 w-28 rounded-full bg-white/15" />
        <div className="absolute -bottom-10 left-16 h-24 w-24 rounded-full bg-white/10" />
        <span className="absolute bottom-3 left-4 flex h-11 w-11 items-center justify-center rounded-lg bg-white/25 text-xl font-bold text-white ring-1 ring-white/40 backdrop-blur-sm">
          {board.name.trim().charAt(0).toUpperCase()}
        </span>
      </div>

      <div className="flex flex-1 flex-col gap-1 p-4">
        <h2 className="truncate text-base font-semibold text-gray-900 group-hover:text-primary">{board.name}</h2>
        <p className="line-clamp-2 min-h-10 text-sm text-gray-500">{board.description || 'No description.'}</p>
      </div>

      <div className="flex items-center justify-between border-t border-gray-100 bg-gray-50 px-4 py-2.5 text-xs text-gray-500">
        <span className="flex items-center gap-1.5">
          <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" strokeWidth={1.8} stroke="currentColor" aria-hidden="true">
            <path strokeLinecap="round" strokeLinejoin="round" d="M9 12.75 11.25 15 15 9.75M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Z" />
          </svg>
          {board.taskCount} {board.taskCount === 1 ? 'task' : 'tasks'}
        </span>
        <Badge tone={canEdit ? 'green' : 'gray'}>{canEdit ? 'Can edit' : 'Read only'}</Badge>
      </div>
    </Link>
  )
}

export default function BoardsListPage() {
  const navigate = useNavigate()
  const { data: boards, loading, error } = useAsync(() => boardsService.getMine(), [])
  const [creating, setCreating] = useState(false)
  const [search, setSearch] = useState('')

  const filtered = useMemo(() => {
    const term = search.trim().toLowerCase()
    if (!boards) return []
    return term ? boards.filter(b => b.name.toLowerCase().includes(term)) : boards
  }, [boards, search])

  return (
    <div className="mx-auto max-w-6xl p-6">
      <div className="mb-6 flex flex-wrap items-end justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">My boards</h1>
          <p className="text-sm text-gray-500">
            {boards ? `${boards.length} ${boards.length === 1 ? 'board' : 'boards'}` : 'Pick a board to see its tasks.'}
          </p>
        </div>
        <div className="flex items-center gap-3">
          {boards && boards.length > 3 && (
            <input
              type="search"
              value={search}
              onChange={e => setSearch(e.target.value)}
              placeholder="Search boards"
              aria-label="Search boards"
              className="w-48 rounded-md border border-gray-300 bg-white px-3 py-2 text-sm outline-none focus:border-primary focus:ring-2 focus:ring-primary/20"
            />
          )}
        </div>
      </div>

      {error && <ErrorMessage message={error} />}
      {loading && !boards && <LoadingSpinner />}

      {boards && (
        <ul className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
          <li>
            <button
              onClick={() => setCreating(true)}
              className="flex h-full min-h-56 w-full flex-col items-center justify-center gap-2 rounded-xl border-2 border-dashed border-gray-400 bg-white/40 text-gray-600 transition hover:border-primary hover:bg-white hover:text-primary focus:outline-none focus:ring-2 focus:ring-primary"
            >
              <span className="flex h-11 w-11 items-center justify-center rounded-full bg-white text-2xl shadow-sm">+</span>
              <span className="text-sm font-medium">{boards.length === 0 ? 'Create your first board' : 'New board'}</span>
            </button>
        </li>
          {filtered.map(b => (
            <li key={b.id}>
              <BoardCard board={b} />
            </li>
          ))}
        </ul>
      )}

      {boards && search && filtered.length === 0 && (
        <p className="py-10 text-center text-sm text-gray-500">No boards match "{search}".</p>
      )}

      {creating && (
        <CreateBoardModal onClose={() => setCreating(false)} onCreated={board => navigate(ROUTES.board(board.id))} />
      )}
    </div>
  )
}
