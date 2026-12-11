import { useState } from 'react'
import { boardsService } from '@/services/boards'
import { useToast } from '@/context/ToastContext'
import StepColumn, { type DragState } from './StepColumn'
import AddStepColumn from './AddStepColumn'
import { BoardAccessLevel } from '@/types/boards'
import type { BoardTask, BoardTasks } from '@/types/boards'

interface BoardViewProps {
  board: BoardTasks
  reload: () => void
}

/** The columns (sections) of a board. */
export default function BoardView({ board, reload }: BoardViewProps) {
  const toast = useToast()
  const canEdit = board.accessLevel === BoardAccessLevel.Write
  const steps = [...board.steps].sort((a, b) => a.order - b.order)
  const [dragging, setDragging] = useState<DragState | null>(null)

  async function move(index: number, direction: -1 | 1) {
    const ids = steps.map(s => s.id)
    const target = index + direction
    ;[ids[index], ids[target]] = [ids[target], ids[index]]
    try {
      await boardsService.reorderSteps(board.id, ids)
      reload()
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not move the section.')
    }
  }

  async function moveTask(taskId: number, stepId: number, index: number) {
    setDragging(null)
    try {
      await boardsService.moveTask(board.id, taskId, stepId, index)
      reload()
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not move the task.')
      reload()
    }
  }

  if (steps.length === 0 && !canEdit) {
    return <p className="p-6 text-sm text-gray-500">This board has no sections yet.</p>
  }

  return (
    <div className="flex min-h-0 flex-1 items-start gap-4 overflow-x-auto p-4">
      {steps.map((step, i) => (
        <StepColumn
          key={step.id}
          boardId={board.id}
          step={step}
          index={i}
          canEdit={canEdit}
          canMoveLeft={i > 0}
          canMoveRight={i < steps.length - 1}
          onMove={dir => void move(i, dir)}
          onChanged={reload}
          steps={steps}
          dragging={dragging}
          onDragStart={(task: BoardTask) => setDragging({ taskId: task.id, fromStepId: step.id, session: Date.now() })}
          onDragEnd={() => setDragging(null)}
          onMoveTask={(taskId, stepId, index) => void moveTask(taskId, stepId, index)}
        />
      ))}
      {canEdit && <AddStepColumn boardId={board.id} onCreated={reload} />}
    </div>
  )
}
