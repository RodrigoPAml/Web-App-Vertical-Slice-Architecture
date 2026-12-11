import { useState } from 'react'
import { boardsService } from '@/services/boards'
import { useToast } from '@/context/ToastContext'
import Button from '@/components/ui/Button'

export default function AddStepColumn({ boardId, onCreated }: { boardId: number; onCreated: () => void }) {
  const toast = useToast()
  const [open, setOpen] = useState(false)
  const [name, setName] = useState('')
  const [saving, setSaving] = useState(false)

  function close() {
    setOpen(false)
    setName('')
  }

  async function submit() {
    const value = name.trim()
    if (!value || saving) return
    setSaving(true)
    try {
      await boardsService.createStep(boardId, value)
      close()
      onCreated()
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not create the section.')
    } finally {
      setSaving(false)
    }
  }

  if (!open) {
    return (
      <button
        onClick={() => setOpen(true)}
        className="h-11 w-72 shrink-0 rounded-lg border-2 border-dashed border-gray-400 bg-white/40 text-sm font-medium text-gray-600 transition hover:border-primary hover:bg-white hover:text-primary"
      >
        + Add section
      </button>
    )
  }

  return (
    <div className="flex w-72 shrink-0 flex-col gap-2 rounded-lg bg-slate-200 p-3 ring-1 ring-slate-300">
      <input
        autoFocus
        value={name}
        maxLength={255}
        aria-label="Section name"
        placeholder="Section name"
        onChange={e => setName(e.target.value)}
        onKeyDown={e => {
          if (e.key === 'Enter') void submit()
          if (e.key === 'Escape') close()
        }}
        className="w-full rounded-md border border-gray-300 bg-white px-2 py-1.5 text-sm outline-none focus:border-primary focus:ring-2 focus:ring-primary/20"
      />
      <div className="flex items-center gap-2">
        <Button size="sm" onClick={() => void submit()} disabled={saving || !name.trim()}>
          Add section
        </Button>
        <Button size="sm" variant="ghost" onClick={close}>
          Cancel
        </Button>
      </div>
    </div>
  )
}
