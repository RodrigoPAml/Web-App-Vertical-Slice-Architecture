export default function Logo({ className = 'h-10 w-10' }: { className?: string }) {
  return (
    <svg viewBox="0 0 40 40" className={className} fill="none" aria-hidden="true">
      <rect width="40" height="40" rx="10" className="fill-primary" />
      <rect x="8" y="9" width="7" height="22" rx="2" fill="white" />
      <rect x="17" y="9" width="7" height="15" rx="2" fill="white" fillOpacity="0.85" />
      <rect x="26" y="9" width="7" height="9" rx="2" fill="white" fillOpacity="0.7" />
    </svg>
  )
}
