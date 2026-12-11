import { useEffect, useRef, useState, type ReactNode } from 'react'
import { createPortal } from 'react-dom'

interface MenuProps {
  /** Accessible name of the trigger button. */
  label: string
  buttonClassName?: string
  /** Width of the panel in px. */
  width?: number
  icon: ReactNode
  /** Receives `close` so items can dismiss the menu. */
  children: (close: () => void) => ReactNode
}

interface Position {
  top?: number
  bottom?: number
  left: number
}

const GAP = 4
const EDGE = 8
// Not measured, just enough to decide whether the panel fits below the button.
const ESTIMATED_HEIGHT = 180

/**
 * Dropdown whose panel is rendered in `document.body` with fixed positioning, so it is never clipped
 * by an ancestor with `overflow: hidden/auto` (columns, scroll areas) and always sits on top.
 */
export default function Menu({ label, buttonClassName = '', width = 160, icon, children }: MenuProps) {
  const [pos, setPos] = useState<Position | null>(null)
  const buttonRef = useRef<HTMLButtonElement>(null)
  const panelRef = useRef<HTMLDivElement>(null)
  const open = pos !== null

  function close() {
    setPos(null)
  }

  function toggle() {
    if (open) return close()
    const rect = buttonRef.current!.getBoundingClientRect()
    const left = Math.min(Math.max(rect.right - width, EDGE), window.innerWidth - width - EDGE)
    const fitsBelow = rect.bottom + GAP + ESTIMATED_HEIGHT <= window.innerHeight
    setPos(
      fitsBelow
        ? { top: rect.bottom + GAP, left }
        : { bottom: window.innerHeight - rect.top + GAP, left },
    )
  }

  useEffect(() => {
    if (!open) return
    const onMouseDown = (e: MouseEvent) => {
      const target = e.target as Node
      if (!panelRef.current?.contains(target) && !buttonRef.current?.contains(target)) close()
    }
    const onKey = (e: KeyboardEvent) => e.key === 'Escape' && close()
    // The panel is fixed, so it would detach from its button when anything scrolls or resizes.
    const onScroll = (e: Event) => !panelRef.current?.contains(e.target as Node) && close()
    document.addEventListener('mousedown', onMouseDown)
    document.addEventListener('keydown', onKey)
    window.addEventListener('scroll', onScroll, true)
    window.addEventListener('resize', close)
    return () => {
      document.removeEventListener('mousedown', onMouseDown)
      document.removeEventListener('keydown', onKey)
      window.removeEventListener('scroll', onScroll, true)
      window.removeEventListener('resize', close)
    }
  }, [open])

  return (
    <>
      <button
        ref={buttonRef}
        type="button"
        onClick={toggle}
        aria-label={label}
        aria-haspopup="menu"
        aria-expanded={open}
        className={buttonClassName}
      >
        {icon}
      </button>
      {pos &&
        createPortal(
          <div
            ref={panelRef}
            role="menu"
            style={{ position: 'fixed', top: pos.top, bottom: pos.bottom, left: pos.left, width }}
            className="z-[70] overflow-hidden rounded-lg border border-gray-200 bg-white py-1 shadow-lg"
          >
            {children(close)}
          </div>,
          document.body,
        )}
    </>
  )
}
