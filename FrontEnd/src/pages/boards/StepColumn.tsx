import { Fragment, useRef, useState } from 'react'
import { boardsService } from '@/services/boards'
import { useToast } from '@/context/ToastContext'
import ConfirmModal from '@/components/ui/ConfirmModal'
import TaskModal from './TaskModal'
import Badge from '@/components/ui/Badge'
import Menu from '@/components/ui/Menu'
import { formatDateTime, formatDueDate, formatRelative, getDueStatus } from '@/utils/formatters'
import { getInitials } from '@/utils/user'
import type { BoardStep, BoardTask } from '@/types/boards'

export interface DragState {
  taskId: number
  fromStepId: number
  /** Changes on every drag, so hover state left over from a previous drag is ignored. */
  session: number
}

interface StepColumnProps {
  boardId: number
  step: BoardStep
  index: number
  canEdit: boolean
  canMoveLeft: boolean
  canMoveRight: boolean
  onMove: (direction: -1 | 1) => void
  onChanged: () => void
  /** Every step of the board, so a task can be moved to another one while editing. */
  steps: BoardStep[]
  /** The task being dragged, if any. */
  dragging: DragState | null
  onDragStart: (task: BoardTask) => void
  onDragEnd: () => void
  /** `index` is where the card was dropped in this step (0 = top). */
  onMoveTask: (taskId: number, stepId: number, index: number) => void
}

const item = 'block w-full px-3 py-1.5 text-left text-sm hover:bg-gray-50'

const dots = (
  <svg className="h-4 w-4" fill="currentColor" viewBox="0 0 20 20" aria-hidden="true">
    <circle cx="4" cy="10" r="1.6" />
    <circle cx="10" cy="10" r="1.6" />
    <circle cx="16" cy="10" r="1.6" />
  </svg>
)

/** Line showing where the dragged card will land. */
function DropMarker() {
  return <div className="-my-1 h-1 rounded-full bg-primary" aria-hidden="true" />
}

interface TaskCardProps {
  task: BoardTask
  canEdit: boolean
  onEdit: () => void
  onDelete: () => void
  onDragStart: () => void
  onDragEnd: () => void
}

function TaskCard({ task, canEdit, onEdit, onDelete, onDragStart, onDragEnd }: TaskCardProps) {
  const [isDragging, setIsDragging] = useState(false)

  const due = task.dueDate ? getDueStatus(task.dueDate) : null
  const dueTone = due === 'overdue' ? 'red' : due === 'today' ? 'yellow' : 'gray'
  return (
    <article
      data-task-card
      tabIndex={0}
      aria-label={task.title}
      onClick={onEdit}
      onKeyDown={e => {
        if (e.target === e.currentTarget && (e.key === 'Enter' || e.key === ' ')) {
          e.preventDefault()
          onEdit()
        }
      }}
      draggable={canEdit}
      onDragStart={e => {
        e.dataTransfer.effectAllowed = 'move'
        e.dataTransfer.setData('text/plain', String(task.id)) // Firefox needs some data to start a drag
        setIsDragging(true)
        onDragStart()
      }}
      onDragEnd={() => {
        setIsDragging(false)
        onDragEnd()
      }}
      className={`group relative cursor-pointer rounded-lg border border-gray-200 bg-white p-3 shadow-sm outline-none transition focus-visible:ring-2 focus-visible:ring-primary hover:-translate-y-px hover:border-primary/40 hover:shadow-md ${
        canEdit ? 'active:cursor-grabbing' : ''
      } ${isDragging ? 'opacity-40' : ''}`}
    >
      <div className="flex items-start gap-2">
        <h3 className="min-w-0 flex-1 break-words text-sm font-medium leading-snug text-gray-900">{task.title}</h3>
        {canEdit && (
          <span onClick={e => e.stopPropagation()} onKeyDown={e => e.stopPropagation()}>
          <Menu
            label={`Options for ${task.title}`}
            width={144}
            buttonClassName="-mr-1 -mt-0.5 rounded p-1 text-gray-400 opacity-0 hover:bg-gray-100 hover:text-gray-700 focus:opacity-100 group-hover:opacity-100 aria-expanded:opacity-100"
            icon={dots}
          >
            {close => (
              <>
                <button role="menuitem" className={`${item} text-gray-700`} onClick={() => { close(); onEdit() }}>
                  Edit
                </button>
                <button role="menuitem" className={`${item} text-red-600`} onClick={() => { close(); onDelete() }}>
                  Delete
                </button>
              </>
            )}
          </Menu>
          </span>
        )}
      </div>

      {task.description && (
        <p className="mt-1.5 line-clamp-2 break-words text-xs leading-relaxed text-gray-500" title={task.description}>
          {task.description}
        </p>
      )}

      <div className="mt-2.5 flex items-center justify-between gap-2">
        <div className="flex min-w-0 items-center gap-2 text-[11px] text-gray-400">
          {task.dueDate ? (
            <Badge tone={dueTone}>
              {due === 'overdue' ? 'Overdue · ' : due === 'today' ? 'Due today · ' : ''}
              {formatDueDate(task.dueDate)}
            </Badge>
          ) : (
            <span title={formatDateTime(task.createdAt)}>{formatRelative(task.createdAt)}</span>
          )}
        </div>
        {task.assigneeName && (
          <span
            title={`Assigned to ${task.assigneeName}`}
            className="flex h-6 w-6 shrink-0 items-center justify-center rounded-full bg-primary text-[10px] font-semibold text-white"
          >
            {getInitials(task.assigneeName)}
          </span>
        )}
      </div>
    </article>
  )
}

// Top accent per column, by position, so sections are easy to tell apart.
const ACCENTS = ['bg-blue-500', 'bg-orange-500', 'bg-emerald-500', 'bg-violet-500', 'bg-rose-500', 'bg-amber-500']

export default function StepColumn({ boardId, step, index, canEdit, canMoveLeft, canMoveRight, onMove, onChanged, steps, dragging, onDragStart, onDragEnd, onMoveTask }: StepColumnProps) {
  const toast = useToast()
  const [renaming, setRenaming] = useState(false)
  const [name, setName] = useState(step.name)
  const [confirmDelete, setConfirmDelete] = useState(false)
  const [busy, setBusy] = useState(false)
  const [creatingTask, setCreatingTask] = useState(false)
  const [editingTask, setEditingTask] = useState<BoardTask | null>(null)
  const [deletingTask, setDeletingTask] = useState<BoardTask | null>(null)
  // Where the pointer is over this column during a drag (index = slot among the cards, 0 = top).
  const [hover, setHover] = useState<{ session: number; index: number } | null>(null)
  const listRef = useRef<HTMLDivElement>(null)

  const canDrop = canEdit && dragging !== null
  const active = canDrop && hover !== null && hover.session === dragging.session
  const fromIndex = dragging && dragging.fromStepId === step.id ? step.tasks.findIndex(t => t.id === dragging.taskId) : -1
  // Dropping a card right where it already is changes nothing, so no marker there.
  const markerAt = active && hover.index !== fromIndex && hover.index !== fromIndex + 1 ? hover.index : null

  /** Slot under the pointer: before the first card whose middle is below it. */
  function slotAt(clientY: number): number {
    const cards = listRef.current?.querySelectorAll('[data-task-card]') ?? []
    for (let i = 0; i < cards.length; i++) {
      const rect = cards[i].getBoundingClientRect()
      if (clientY < rect.top + rect.height / 2) return i
    }
    return cards.length
  }

  async function saveName() {
    const value = name.trim()
    setRenaming(false)
    if (!value || value === step.name) {
      setName(step.name)
      return
    }
    try {
      await boardsService.renameStep(boardId, step.id, value)
      onChanged()
    } catch (e) {
      setName(step.name)
      toast.error(e instanceof Error ? e.message : 'Could not rename the section.')
    }
  }

  async function removeTask() {
    if (!deletingTask) return
    setBusy(true)
    try {
      await boardsService.deleteTask(boardId, deletingTask.id)
      toast.success('Task deleted.')
      setDeletingTask(null)
      onChanged()
    } catch (e) {
      setDeletingTask(null)
      toast.error(e instanceof Error ? e.message : 'Could not delete the task.')
    } finally {
      setBusy(false)
    }
  }

  async function remove() {
    setBusy(true)
    try {
      await boardsService.deleteStep(boardId, step.id)
      setConfirmDelete(false)
      toast.success(`Section "${step.name}" deleted.`)
      onChanged()
    } catch (e) {
      setConfirmDelete(false)
      toast.error(e instanceof Error ? e.message : 'Could not delete the section.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <section
      onDragOver={e => {
        if (!canDrop || !dragging) return
        e.preventDefault()
        e.dataTransfer.dropEffect = 'move'
        const index = slotAt(e.clientY)
        if (hover?.session !== dragging.session || hover.index !== index) setHover({ session: dragging.session, index })
      }}
      onDragLeave={e => {
        if (!e.currentTarget.contains(e.relatedTarget as Node | null)) setHover(null)
      }}
      onDrop={e => {
        e.preventDefault()
        if (!canDrop || !dragging) return
        const slot = hover?.session === dragging.session ? hover.index : step.tasks.length
        setHover(null)
        // The slot counts the dragged card too, when it comes from this same column.
        const index = fromIndex >= 0 && fromIndex < slot ? slot - 1 : slot
        if (fromIndex >= 0 && index === fromIndex) return
        onMoveTask(dragging.taskId, step.id, index)
      }}
      className={`flex max-h-full w-72 shrink-0 flex-col overflow-hidden rounded-xl shadow-sm ring-1 transition ${
        active ? 'bg-blue-100 ring-2 ring-primary' : canDrop ? 'bg-slate-200 ring-primary/40' : 'bg-slate-200 ring-slate-300'
      }`}
    >
      <div className={`h-1 shrink-0 ${ACCENTS[index % ACCENTS.length]}`} />
      <div className="flex items-center gap-1 px-3 pb-1 pt-3">
        {renaming ? (
          <input
            autoFocus
            value={name}
            maxLength={255}
            aria-label="Section name"
            onChange={e => setName(e.target.value)}
            onBlur={() => void saveName()}
            onKeyDown={e => {
              if (e.key === 'Enter') e.currentTarget.blur()
              if (e.key === 'Escape') {
                setName(step.name)
                setRenaming(false)
              }
            }}
            className="min-w-0 flex-1 rounded border border-primary bg-white px-1.5 py-0.5 text-sm font-semibold outline-none"
          />
        ) : (
          <h2 className="min-w-0 flex-1 truncate text-sm font-semibold text-gray-800" title={step.name}>
            {step.name}
          </h2>
        )}
        <span className="rounded-full bg-white px-2 py-0.5 text-xs font-medium text-gray-600 shadow-sm">{step.tasks.length}</span>

        {canEdit && (
          <Menu
            label={`Section options for ${step.name}`}
            width={176}
            buttonClassName="rounded p-1 text-gray-500 hover:bg-slate-300 hover:text-gray-800"
            icon={dots}
          >
            {close => (
              <>
                <button role="menuitem" className={`${item} text-gray-700`} onClick={() => { close(); setRenaming(true) }}>
                  Rename
                </button>
                <button role="menuitem" className={`${item} text-gray-700 disabled:cursor-not-allowed disabled:text-gray-300 disabled:hover:bg-transparent`} disabled={!canMoveLeft} onClick={() => { close(); onMove(-1) }}>
                  Move left
                </button>
                <button role="menuitem" className={`${item} text-gray-700 disabled:cursor-not-allowed disabled:text-gray-300 disabled:hover:bg-transparent`} disabled={!canMoveRight} onClick={() => { close(); onMove(1) }}>
                  Move right
                </button>
                <button role="menuitem" className={`${item} text-red-600`} onClick={() => { close(); setConfirmDelete(true) }}>
                  Delete
                </button>
              </>
            )}
          </Menu>
        )}
      </div>

      <div ref={listRef} className="flex min-h-0 flex-col gap-2.5 overflow-y-auto px-2.5 py-2">
        {step.tasks.length === 0 && markerAt === null && (
          <p className="rounded-lg border-2 border-dashed border-slate-300 px-2 py-5 text-center text-xs text-gray-500">
            No tasks yet
          </p>
        )}
        {step.tasks.map((task, i) => (
          <Fragment key={task.id}>
            {markerAt === i && <DropMarker />}
            <TaskCard
              task={task}
              canEdit={canEdit}
              onEdit={() => setEditingTask(task)}
              onDelete={() => setDeletingTask(task)}
              onDragStart={() => onDragStart(task)}
              onDragEnd={onDragEnd}
            />
          </Fragment>
        ))}
        {markerAt === step.tasks.length && <DropMarker />}
      </div>

      {canEdit && (
        <div className="px-2.5 pb-2.5 pt-1">
          <button
            onClick={() => setCreatingTask(true)}
            className="flex w-full items-center gap-1.5 rounded-lg px-2 py-2 text-left text-sm font-medium text-gray-600 transition hover:bg-slate-300/70 hover:text-gray-900"
          >
            <span className="text-lg leading-none">+</span> Add task
          </button>
        </div>
      )}

      {creatingTask && (
        <TaskModal
          mode="create"
          boardId={boardId}
          stepId={step.id}
          stepName={step.name}
          onClose={() => setCreatingTask(false)}
          onSaved={() => {
            setCreatingTask(false)
            onChanged()
          }}
        />
      )}

      {editingTask && (
        <TaskModal
          mode="edit"
          boardId={boardId}
          task={editingTask}
          readOnly={!canEdit}
          stepId={step.id}
          steps={steps}
          onClose={() => setEditingTask(null)}
          onSaved={() => {
            setEditingTask(null)
            onChanged()
          }}
        />
      )}

      {deletingTask && (
        <ConfirmModal
          title="Delete task"
          message={`Delete the task "${deletingTask.title}"?`}
          busy={busy}
          onConfirm={() => void removeTask()}
          onCancel={() => setDeletingTask(null)}
        />
      )}

      {confirmDelete && (
        <ConfirmModal
          title="Delete section"
          message={
            step.tasks.length > 0
              ? `"${step.name}" still has ${step.tasks.length} ${step.tasks.length === 1 ? 'task' : 'tasks'}, so it can't be deleted yet.`
              : `Delete the section "${step.name}"?`
          }
          confirmLabel="Delete"
          busy={busy}
          onConfirm={() => void remove()}
          onCancel={() => setConfirmDelete(false)}
        />
      )}
    </section>
  )
}
