import { useForm } from 'react-hook-form'
import { useAuth } from '@/context/AuthContext'
import Input from '@/components/forms/Input'
import Button from '@/components/ui/Button'
import { useToast } from '@/context/ToastContext'
import { getInitials } from '@/utils/user'

interface ProfileForm {
  name: string
  currentPassword: string
  newPassword: string
  confirmPassword: string
}

export default function ProfilePage() {
  const { user, updateAccount } = useAuth()
  const toast = useToast()
  const {
    register,
    handleSubmit,
    watch,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<ProfileForm>({
    defaultValues: { name: user?.name ?? '', currentPassword: '', newPassword: '', confirmPassword: '' },
  })

  const newPassword = watch('newPassword')

  async function onSubmit(values: ProfileForm) {
    try {
      await updateAccount({
        name: values.name.trim(),
        ...(values.newPassword
          ? { currentPassword: values.currentPassword, newPassword: values.newPassword }
          : {}),
      })
      reset({ name: values.name.trim(), currentPassword: '', newPassword: '', confirmPassword: '' })
      toast.success('Profile updated.')
    } catch (e) {
      toast.error(e instanceof Error ? e.message : 'Could not save your profile.')
    }
  }

  return (
    <div className="mx-auto max-w-xl p-6">
      <div className="mb-6 flex items-center gap-4">
        <div className="flex h-14 w-14 items-center justify-center rounded-full bg-primary text-lg font-semibold text-white">
          {getInitials(user?.name)}
        </div>
        <div>
          <h1 className="text-xl font-bold text-gray-900">Edit profile</h1>
          <p className="text-sm text-gray-500">{user?.email}</p>
        </div>
      </div>

      <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-5 rounded-xl border border-gray-200 bg-white p-6">
        <Input
          id="name"
          label="Name"
          required
          maxLength={255}
          error={errors.name?.message}
          {...register('name', { required: 'Name is required.', validate: v => v.trim() !== '' || 'Name is required.' })}
        />

        <fieldset className="flex flex-col gap-4 border-t border-gray-100 pt-5">
          <legend className="sr-only">Change password</legend>
          <div>
            <h2 className="text-sm font-semibold text-gray-900">Change password</h2>
            <p className="text-xs text-gray-500">Leave empty to keep your current password.</p>
          </div>
          <Input
            id="currentPassword"
            type="password"
            label="Current password"
            autoComplete="current-password"
            required={!!newPassword}
            error={errors.currentPassword?.message}
            {...register('currentPassword', {
              validate: v => !newPassword || v !== '' || 'Enter your current password.',
            })}
          />
          <Input
            id="newPassword"
            type="password"
            label="New password"
            autoComplete="new-password"
            error={errors.newPassword?.message}
            {...register('newPassword', {
              validate: v => v === '' || v.length >= 10 || 'Password must be at least 10 characters.',
            })}
          />
          <Input
            id="confirmPassword"
            type="password"
            label="Confirm new password"
            autoComplete="new-password"
            error={errors.confirmPassword?.message}
            {...register('confirmPassword', {
              validate: v => v === newPassword || 'Passwords do not match.',
            })}
          />
        </fieldset>

        <Button type="submit" disabled={isSubmitting} className="self-end">
          {isSubmitting ? 'Saving...' : 'Save changes'}
        </Button>
      </form>
    </div>
  )
}
