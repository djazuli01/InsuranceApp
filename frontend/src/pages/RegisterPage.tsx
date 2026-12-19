import { useState, type FormEvent } from 'react'
import { registerUser } from '../api/authApi'
import { ApiError } from '../api/apiClient'
import type { AppRoute } from '../hooks/useHashRoute'

interface RegisterPageProps {
  onRegistered: (username: string) => void
  onNavigate: (route: AppRoute) => void
}

const USERNAME_PATTERN = /^[A-Za-z0-9._-]{3,50}$/

export function RegisterPage({ onRegistered, onNavigate }: RegisterPageProps) {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})
  const [error, setError] = useState<string | null>(null)
  const [isSubmitting, setIsSubmitting] = useState(false)

  const validateClient = (): Record<string, string[]> => {
    const errors: Record<string, string[]> = {}
    if (!username) {
      errors.username = ['Username is required.']
    } else if (!USERNAME_PATTERN.test(username)) {
      errors.username = [
        'Username must be 3–50 characters using letters, digits, dot (.), underscore (_), or hyphen (-).',
      ]
    }

    const passwordMessages: string[] = []
    if (!password) {
      passwordMessages.push('Password is required.')
    } else {
      if (password.length < 8 || password.length > 128) {
        passwordMessages.push('Password must be between 8 and 128 characters.')
      }
      if (!/[A-Za-z]/.test(password)) {
        passwordMessages.push('Password must contain at least one letter.')
      }
      if (!/\d/.test(password)) {
        passwordMessages.push('Password must contain at least one digit.')
      }
    }
    if (passwordMessages.length > 0) {
      errors.password = passwordMessages
    }

    if (confirmPassword !== password) {
      errors.confirmPassword = ['Passwords do not match.']
    }

    return errors
  }

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setError(null)

    const clientErrors = validateClient()
    if (Object.keys(clientErrors).length > 0) {
      setFieldErrors(clientErrors)
      return
    }

    setFieldErrors({})
    setIsSubmitting(true)
    try {
      const created = await registerUser(username, password)
      onRegistered(created.username)
    } catch (err) {
      if (err instanceof ApiError) {
        setFieldErrors(err.fieldErrors)
        setError(err.message)
      } else {
        setError(err instanceof Error ? err.message : 'Unable to register right now.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <div className="auth-container">
      <div className="auth-card">
        <p className="eyebrow">Get started</p>
        <h1>Create an account</h1>
        <p className="auth-subtitle">
          Register with a username and password. After registration, you&apos;ll sign in to access
          the management portal.
        </p>

        {error && (
          <div className="form-alert form-alert--error" role="alert">
            {error}
          </div>
        )}

        <form onSubmit={(e) => void handleSubmit(e)} className="form-stack" noValidate>
          <div className="form-field">
            <label htmlFor="register-username">Username</label>
            <input
              id="register-username"
              type="text"
              autoComplete="username"
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              placeholder="e.g. john.doe"
              disabled={isSubmitting}
            />
            <span className="field-hint">
              3–50 characters: letters, digits, dot, underscore, or hyphen.
            </span>
            {fieldErrors.username?.map((msg) => (
              <span key={msg} className="field-error">
                {msg}
              </span>
            ))}
          </div>

          <div className="form-field">
            <label htmlFor="register-password">Password</label>
            <input
              id="register-password"
              type="password"
              autoComplete="new-password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="At least 8 characters"
              disabled={isSubmitting}
            />
            <span className="field-hint">
              8–128 characters with at least one letter and one digit.
            </span>
            {fieldErrors.password?.map((msg) => (
              <span key={msg} className="field-error">
                {msg}
              </span>
            ))}
          </div>

          <div className="form-field">
            <label htmlFor="register-confirm">Confirm Password</label>
            <input
              id="register-confirm"
              type="password"
              autoComplete="new-password"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              placeholder="Re-enter password"
              disabled={isSubmitting}
            />
            {fieldErrors.confirmPassword?.map((msg) => (
              <span key={msg} className="field-error">
                {msg}
              </span>
            ))}
          </div>

          <button type="submit" className="btn-primary btn-block" disabled={isSubmitting}>
            {isSubmitting ? 'Creating account...' : 'Register'}
          </button>
        </form>

        <p className="auth-footer">
          Already have an account?{' '}
          <button
            type="button"
            className="btn-link"
            onClick={() => onNavigate({ page: 'login' })}
          >
            Sign in
          </button>
        </p>
      </div>
    </div>
  )
}
