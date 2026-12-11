import { useForm } from 'react-hook-form'
import { boardsService } from '@/services/boards'
import { useAsync } from '@/hooks/useAsync'
import { useToast } from '@/context/ToastContext'
import Modal from '@/components/ui/Modal'
import Input from '@/components/forms/Input'
import Textarea from '@/components/forms/Textarea'
import Select from '@/components/ui/Select'
import Button from '@/components/ui/Button'
import type { BoardTask } from '@/types/boards'

type TaskModalProps = {
  boardId: number
  onClose: () => void
  onSaved: () => void
} & (
  | { mode: 'create'; stepId: number; stepName: string }
  | { mode: 'edit'; task: BoardTask; readOnly?: boolean; stepId: number; steps: { id: number; name: string }[] }
)

interface Form {
  title: string
  description: string
  assigneeId: string
  dueDate: string
  stepId: string
}

/** Create a task (in a given step) or edit an existing one. */
export default function TaskModal(props: TaskModalProps) {
  const { boardId, onClose, onSaved } = props
  const toast = useToast()
  const editing = props.mode === 'edit' ? props.task : null
  const readOnly = props.mode === 'edit' && props.readOnly === true

  const { data: members } = useAsync(() => boardsService.getMembers(boardId), [boardId])

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<Form>({
    defaultValues: {
      title: editing?.title ?? '',
      description: editing?.description ?? '',
      assigneeId: editing?.assigneeId ?? '',
      dueDate: editing?.dueDate ?? '',
      stepId: props.mode === 'edit' ? String(props.stepId) : '',
    },
  })

  async function onSubmit(values: Form) {
    const fields = {
      title: values.title.trim(),
      description: values.description.trim() || undefined,
      assigneeId: values.assigneeId || null,
      dueDate: values.dueDate || null,
    }
    try {
      if (props.mode === 'edit') {
        await boardsService.updateTask(boardId, props.task.id, fields)
        const targetStep = Number(values.stepId)
        if (targetStep && targetStep !== props.stepId) {
          try {
            await boardsService.moveTask(boardId, props.task.id, targetStep)
          } catch (e) {
            toast.error(e instanceof Error ? `Saved, but could not move the task: ${e.message}` : 'Saved, but could not move the task.')
            onSaved()
            return
          }
        }
        toast.success('Task updated.')
      } else {
        await boardsService.createTask(boardId, { stepId: props.stepId, ...fields })
        toast.success('Task created.')
      }
      onSaved()
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not save the task.')
    }
  }

  // Keep the current assignee selectable even if they are no longer listed as a member.
  const orphan = editing?.assigneeId && !members?.some(m => m.id === editing.assigneeId)

  return (
    <Modal title={props.mode === 'edit' ? (readOnly ? 'Task' : 'Edit task') : `New task in "${props.stepName}"`} onClose={onClose}>
      <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4">
        <fieldset disabled={readOnly} className="flex min-w-0 flex-col gap-4">
        <Input
          id="task-title"
          label="Title"
          required
          autoFocus
          maxLength={255}
          placeholder="What needs to be done?"
          error={errors.title?.message}
          {...register('title', { validate: v => v.trim() !== '' || 'Title is required.' })}
        />

        <Textarea
          id="task-description"
          label="Description"
          rows={8}
          maxLength={10000}
          placeholder="Add more details, notes, links..."
          className="min-h-40 resize-y"
          {...register('description')}
        />

        <div className="grid gap-4 sm:grid-cols-2">
          {props.mode === 'edit' && (
            <div className="sm:col-span-2">
              <Select id="task-step" label="Section" className="w-full" {...register('stepId')}>
                {props.steps.map(s => (
                  <option key={s.id} value={s.id}>
                    {s.name}
                  </option>
                ))}
              </Select>
            </div>
          )}
          <Select id="task-assignee" label="Assignee" {...register('assigneeId')}>
            <option value="">Unassigned</option>
            {orphan && <option value={editing!.assigneeId!}>{editing!.assigneeName}</option>}
            {members?.map(m => (
              <option key={m.id} value={m.id}>
                {m.name}
              </option>
            ))}
          </Select>
          <Input id="task-due-date" type="date" label="Due date" {...register('dueDate')} />
        </div>

        </fieldset>

        <div className="flex justify-end gap-2 pt-1">
          <Button type="button" variant="secondary" onClick={onClose}>
            {readOnly ? 'Close' : 'Cancel'}
          </Button>
          {!readOnly && (
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting ? 'Saving...' : props.mode === 'edit' ? 'Save changes' : 'Create task'}
            </Button>
          )}
        </div>
      </form>
    </Modal>
  )
}
