import { useForm } from 'react-hook-form'
import { boardsService } from '@/services/boards'
import { useToast } from '@/context/ToastContext'
import Modal from '@/components/ui/Modal'
import Input from '@/components/forms/Input'
import Textarea from '@/components/forms/Textarea'
import Button from '@/components/ui/Button'
import type { BoardOption } from '@/types/boards'

interface CreateBoardModalProps {
  onClose: () => void
  onCreated: (board: BoardOption) => void
}

interface Form {
  name: string
  description: string
}

export default function CreateBoardModal({ onClose, onCreated }: CreateBoardModalProps) {
  const toast = useToast()
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<Form>({ defaultValues: { name: '', description: '' } })

  async function onSubmit(values: Form) {
    try {
      const board = await boardsService.create({
        name: values.name.trim(),
        description: values.description.trim() || undefined,
      })
      toast.success(`Board "${board.name}" created.`)
      onCreated(board)
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not create the board.')
    }
  }

  return (
    <Modal title="New board" onClose={onClose} size="sm">
      <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4">
        <Input
          id="board-name"
          label="Name"
          required
          autoFocus
          maxLength={255}
          placeholder="e.g. Website redesign"
          error={errors.name?.message}
          {...register('name', { validate: v => v.trim() !== '' || 'Name is required.' })}
        />
        <Textarea
          id="board-description"
          label="Description (optional)"
          rows={3}
          maxLength={5000}
          placeholder="What is this board for?"
          {...register('description')}
        />
        <div className="flex justify-end gap-2">
          <Button type="button" variant="secondary" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting ? 'Creating...' : 'Create board'}
          </Button>
        </div>
      </form>
    </Modal>
  )
}
