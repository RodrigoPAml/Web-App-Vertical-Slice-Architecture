import { useState, type InputHTMLAttributes } from 'react'
import PasswordRevealToggle from './PasswordRevealToggle'

interface InputProps extends InputHTMLAttributes<HTMLInputElement> {
  label?: string
  error?: string
}

export default function Input({ label, error, id, required, type, className = '', ...props }: InputProps) {
  const [revealed, setRevealed] = useState(false)
  const isPassword = type === 'password'

  return (
    <div className="flex flex-col gap-1">
      {label && (
        <label htmlFor={id} className="text-sm font-medium text-gray-700">
          {label}
          {required && <span className="text-red-500 ml-0.5">*</span>}
        </label>
      )}
      <div className="relative w-full">
        <input
          id={id}
          type={isPassword ? (revealed ? 'text' : 'password') : type}
          required={required}
          className={`w-full rounded-md border px-3 py-2 text-sm outline-none transition focus:border-primary focus:ring-2 focus:ring-primary/20 disabled:bg-gray-50 ${
            error ? 'border-red-400' : 'border-gray-300'
          } ${isPassword ? 'pr-10' : ''} ${className}`}
          {...props}
        />
        {isPassword && <PasswordRevealToggle revealed={revealed} onToggle={() => setRevealed(r => !r)} />}
      </div>
      {error && <p className="text-xs text-red-600">{error}</p>}
    </div>
  )
}
