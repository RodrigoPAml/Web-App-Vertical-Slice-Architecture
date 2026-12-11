import { useForm } from 'react-hook-form'
import { adminService } from '@/services/admin'
import { useToast } from '@/context/ToastContext'
import Modal from '@/components/ui/Modal'
import Button from '@/components/ui/Button'
import Input from '@/components/forms/Input'
import Select from '@/components/ui/Select'
import { UserProfile } from '@/types/auth'
import type { AdminUser } from '@/types/admin'

interface FormValues {
  name: string
  email: string
  password: string
  profile: string
  active: boolean
}

interface UserFormModalProps {
  /** The user being edited; omit to create a new one. */
  user?: AdminUser
  /** True when this is the signed-in admin: profile and status are locked so they can't lock themselves out. */
  isSelf?: boolean
  onClose: () => void
  onSaved: () => void
}

export default function UserFormModal({ user, isSelf, onClose, onSaved }: UserFormModalProps) {
  const toast = useToast()
  const editing = !!user
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<FormValues>({
    defaultValues: {
      name: user?.name ?? '',
      email: user?.email ?? '',
      password: '',
      profile: String(user?.profile ?? UserProfile.Normal),
      active: user?.active ?? true,
    },
  })

  async function onSubmit(v: FormValues) {
    const profile = Number(v.profile) as UserProfile
    try {
      if (user) {
        await adminService.updateUser(user.id, {
          name: v.name.trim(),
          email: v.email.trim(),
          profile,
          active: v.active,
          newPassword: v.password || undefined,
        })
        toast.success('User updated.')
      } else {
        await adminService.createUser({
          name: v.name.trim(),
          email: v.email.trim(),
          password: v.password,
          profile,
          active: v.active,
        })
        toast.success('User created.')
      }
      onSaved()
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not save the user.')
    }
  }

  return (
    <Modal title={editing ? 'Edit user' : 'New user'} onClose={onClose} size="sm">
      <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4" noValidate>
        <Input
          id="user-name"
          label="Name"
          required
          autoFocus
          maxLength={255}
          error={errors.name?.message}
          {...register('name', { validate: v => v.trim().length > 0 || 'Name is required.' })}
        />
        <Input
          id="user-email"
          label="Email"
          type="email"
          required
          maxLength={255}
          error={errors.email?.message}
          {...register('email', {
            required: 'Email is required.',
            pattern: { value: /^\S+@\S+\.\S+$/, message: 'Invalid email.' },
          })}
        />
        <Input
          id="user-password"
          label={editing ? 'New password' : 'Password'}
          type="password"
          required={!editing}
          autoComplete="new-password"
          placeholder={editing ? 'Leave blank to keep the current one' : 'At least 10 characters'}
          error={errors.password?.message}
          {...register('password', {
            validate: v => {
              if (!v) return editing || 'Password is required.'
              return v.length >= 10 || 'Password must be at least 10 characters.'
            },
          })}
        />
        <div className="grid grid-cols-2 gap-3">
          <Select id="user-profile" label="Profile" disabled={isSelf} {...register('profile')}>
            <option value={UserProfile.Normal}>Normal</option>
            <option value={UserProfile.Admin}>Admin</option>
          </Select>
          <Select
            id="user-active"
            label="Status"
            disabled={isSelf}
            {...register('active', { setValueAs: v => v === true || v === 'true' })}
          >
            <option value="true">Active</option>
            <option value="false">Inactive</option>
          </Select>
        </div>
        {isSelf && <p className="-mt-2 text-xs text-gray-500">You can't change your own profile or status.</p>}
        <p className="-mt-2 text-xs text-gray-500">Admins can see and edit every board. Normal users only see the boards they have access to.</p>
        <div className="flex justify-end gap-2 pt-1">
          <Button type="button" variant="secondary" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting ? 'Saving...' : editing ? 'Save changes' : 'Create user'}
          </Button>
        </div>
      </form>
    </Modal>
  )
}
