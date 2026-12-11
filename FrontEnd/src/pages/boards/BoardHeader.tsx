import { useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import { useDismiss } from '@/hooks/useDismiss'
import Badge from '@/components/ui/Badge'
import { boardCover } from '@/utils/boardCovers'
import { ROUTES } from '@/constants/routes'
import type { BoardOption, BoardTasks } from '@/types/boards'

interface BoardHeaderProps {
  board: BoardTasks
  boards: BoardOption[] | null
  canEdit: boolean
  onEdit: () => void
  onAccess: () => void
  onDelete: () => void
}

const chevron = (
  <svg className="h-4 w-4" fill="none" viewBox="0 0 24 24" strokeWidth={2} stroke="currentColor" aria-hidden="true">
    <path strokeLinecap="round" strokeLinejoin="round" d="m19.5 8.25-7.5 7.5-7.5-7.5" />
  </svg>
)

const triggerClass =
  'inline-flex items-center gap-1.5 rounded-md border border-gray-300 bg-white px-3 py-1.5 text-sm font-medium text-gray-700 shadow-sm transition hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-primary/30'

function BoardSwitcher({ currentId, boards }: { currentId: number; boards: BoardOption[] | null }) {
  const [open, setOpen] = useState(false)
  const ref = useRef<HTMLDivElement>(null)
  useDismiss(ref, open, () => setOpen(false))

  return (
    <div ref={ref} className="relative">
      <button onClick={() => setOpen(o => !o)} aria-haspopup="listbox" aria-expanded={open} className={triggerClass}>
        Switch board
        {chevron}
      </button>
      {open && (
        <div className="absolute right-0 z-30 mt-2 w-64 overflow-hidden rounded-lg border border-gray-200 bg-white shadow-lg">
          <ul role="listbox" className="max-h-72 overflow-y-auto py-1">
            {boards?.map(b => (
              <li key={b.id} role="option" aria-selected={b.id === currentId}>
                <Link
                  to={ROUTES.board(b.id)}
                  onClick={() => setOpen(false)}
                  className={`flex items-center gap-3 px-3 py-2 text-sm hover:bg-gray-50 ${b.id === currentId ? 'font-semibold text-primary' : 'text-gray-700'}`}
                >
                  <span className={`flex h-6 w-6 shrink-0 items-center justify-center rounded bg-gradient-to-br text-xs font-bold text-white ${boardCover(b.id)}`}>
                    {b.name.trim().charAt(0).toUpperCase()}
                  </span>
                  <span className="min-w-0 flex-1 truncate">{b.name}</span>
                  {b.id === currentId && <span aria-hidden="true">✓</span>}
                </Link>
              </li>
            ))}
          </ul>
          <Link
            to={ROUTES.BOARDS}
            onClick={() => setOpen(false)}
            className="block border-t border-gray-100 px-3 py-2 text-sm text-primary hover:bg-gray-50"
          >
            See all boards
          </Link>
        </div>
      )}
    </div>
  )
}

function OptionsMenu({ onEdit, onAccess, onDelete }: { onEdit: () => void; onAccess: () => void; onDelete: () => void }) {
  const [open, setOpen] = useState(false)
  const ref = useRef<HTMLDivElement>(null)
  useDismiss(ref, open, () => setOpen(false))

  const item = 'block w-full px-3 py-2 text-left text-sm hover:bg-gray-50'

  return (
    <div ref={ref} className="relative">
      <button onClick={() => setOpen(o => !o)} aria-haspopup="menu" aria-expanded={open} className={triggerClass}>
        Options
        {chevron}
      </button>
      {open && (
        <div role="menu" className="absolute right-0 z-30 mt-2 w-48 overflow-hidden rounded-lg border border-gray-200 bg-white py-1 shadow-lg">
          <button role="menuitem" className={`${item} text-gray-700`} onClick={() => { setOpen(false); onEdit() }}>
            Edit board
          </button>
          <button role="menuitem" className={`${item} text-gray-700`} onClick={() => { setOpen(false); onAccess() }}>
            Manage access
          </button>
          <button role="menuitem" className={`${item} text-red-600`} onClick={() => { setOpen(false); onDelete() }}>
            Delete board
          </button>
        </div>
      )}
    </div>
  )
}

export default function BoardHeader({ board, boards, canEdit, onEdit, onAccess, onDelete }: BoardHeaderProps) {
  return (
    <header className="border-b border-gray-300 bg-white px-6 py-4 shadow-sm">
      <div className="mb-3 flex flex-wrap items-center justify-between gap-3">
        <nav aria-label="Breadcrumb" className="flex items-center gap-2 text-sm text-gray-500">
          <Link to={ROUTES.BOARDS} className="hover:text-primary hover:underline">
            My boards
          </Link>
          <span aria-hidden="true">/</span>
          <span className="max-w-48 truncate font-medium text-gray-700">{board.name}</span>
        </nav>
        <div className="flex items-center gap-2">
          <BoardSwitcher currentId={board.id} boards={boards} />
          {canEdit && <OptionsMenu onEdit={onEdit} onAccess={onAccess} onDelete={onDelete} />}
        </div>
      </div>

      <div className="flex items-center gap-4">
        <span
          className={`flex h-12 w-12 shrink-0 items-center justify-center rounded-xl bg-gradient-to-br text-xl font-bold text-white shadow-sm ${boardCover(board.id)}`}
          aria-hidden="true"
        >
          {board.name.trim().charAt(0).toUpperCase()}
        </span>
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-3">
            <h1 className="truncate text-2xl font-bold text-gray-900">{board.name}</h1>
            <Badge tone={canEdit ? 'green' : 'gray'}>{canEdit ? 'Can edit' : 'Read only'}</Badge>
          </div>
          {board.description && <p className="mt-0.5 line-clamp-2 text-sm text-gray-500">{board.description}</p>}
        </div>
      </div>
    </header>
  )
}
