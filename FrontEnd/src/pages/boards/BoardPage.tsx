import { useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { boardsService } from '@/services/boards'
import { useAsync } from '@/hooks/useAsync'
import { useToast } from '@/context/ToastContext'
import LoadingSpinner from '@/components/feedback/LoadingSpinner'
import ErrorMessage from '@/components/feedback/ErrorMessage'
import ConfirmModal from '@/components/ui/ConfirmModal'
import BoardHeader from './BoardHeader'
import BoardView from './BoardView'
import EditBoardModal from './EditBoardModal'
import BoardAccessModal from './BoardAccessModal'
import { ROUTES } from '@/constants/routes'
import { BoardAccessLevel } from '@/types/boards'

export default function BoardPage() {
  const { boardId } = useParams()
  const id = Number(boardId)
  const navigate = useNavigate()
  const toast = useToast()

  const { data, loading, error, reload } = useAsync(() => boardsService.getTasks(id), [id])
  // While switching boards the hook still holds the previous board: ignore it.
  const board = data?.id === id ? data : null
  const { data: boards, reload: reloadBoards } = useAsync(() => boardsService.getMine(), [])

  const [editing, setEditing] = useState(false)
  const [managingAccess, setManagingAccess] = useState(false)
  const [deleting, setDeleting] = useState(false)
  const [busy, setBusy] = useState(false)

  async function remove() {
    setBusy(true)
    try {
      await boardsService.remove(id)
      toast.success('Board deleted.')
      navigate(ROUTES.BOARDS, { replace: true })
    } catch (e) {
      setDeleting(false)
      toast.error(e instanceof Error ? e.message : 'Could not delete the board.')
    } finally {
      setBusy(false)
    }
  }

  if (!board && loading) return <LoadingSpinner />
  if (!board) return <div className="p-6"><ErrorMessage message={error ?? 'Board not found.'} /></div>

  const canEdit = board.accessLevel === BoardAccessLevel.Write

  return (
    <div className="flex h-full flex-col">
      <BoardHeader board={board} boards={boards} canEdit={canEdit} onEdit={() => setEditing(true)} onAccess={() => setManagingAccess(true)} onDelete={() => setDeleting(true)} />
      <BoardView board={board} reload={reload} />

      {editing && (
        <EditBoardModal
          boardId={board.id}
          name={board.name}
          description={board.description}
          onClose={() => setEditing(false)}
          onSaved={() => {
            setEditing(false)
            reload()
            reloadBoards()
          }}
        />
      )}

      {managingAccess && <BoardAccessModal boardId={board.id} boardName={board.name} onClose={() => setManagingAccess(false)} />}

      {deleting && (
        <ConfirmModal
          title="Delete board"
          message={`Delete "${board.name}" and everything in it? This can't be undone from the app.`}
          busy={busy}
          onConfirm={() => void remove()}
          onCancel={() => setDeleting(false)}
        />
      )}
    </div>
  )
}
