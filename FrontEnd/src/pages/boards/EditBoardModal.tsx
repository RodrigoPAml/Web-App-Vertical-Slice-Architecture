import { useForm } from 'react-hook-form'
import { boardsService } from '@/services/boards'
import { useToast } from '@/context/ToastContext'
import Modal from '@/components/ui/Modal'
import Input from '@/components/forms/Input'
import Textarea from '@/components/forms/Textarea'
import Button from '@/components/ui/Button'

interface EditBoardModalProps {
  boardId: number
  name: string
  description: string | null
  onClose: () => void
  onSaved: () => void
}

interface Form {
  name: string
  description: string
}

export default function EditBoardModal({ boardId, name, description, onClose, onSaved }: EditBoardModalProps) {
  const toast = useToast()
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<Form>({ defaultValues: { name, description: description ?? '' } })

  async function onSubmit(values: Form) {
    try {
      await boardsService.update(boardId, {
        name: values.name.trim(),
        description: values.description.trim() || undefined,
      })
      toast.success('Board updated.')
      onSaved()
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not update the board.')
    }
  }

  return (
    <Modal title="Edit board" onClose={onClose} size="sm">
      <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4">
        <Input
          id="edit-board-name"
          label="Name"
          required
          autoFocus
          maxLength={255}
          error={errors.name?.message}
          {...register('name', { validate: v => v.trim() !== '' || 'Name is required.' })}
        />
        <Textarea
          id="edit-board-description"
          label="Description (optional)"
          rows={3}
          maxLength={5000}
          {...register('description')}
        />
        <div className="flex justify-end gap-2">
          <Button type="button" variant="secondary" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting ? 'Saving...' : 'Save changes'}
          </Button>
        </div>
      </form>
    </Modal>
  )
}
