import { useState, type FormEvent } from 'react'
import { ApiError } from '../api/apiClient'
import { useAuth } from '../context/AuthContext'
import type { AppRoute } from '../hooks/useHashRoute'

interface LoginPageProps {
  initialUsername?: string
  successBanner?: string | null
  onClearSuccessBanner: () => void
  onSuccess: () => void
  onNavigate: (route: AppRoute) => void
}

export function LoginPage({
  initialUsername = '',
  successBanner,
  onClearSuccessBanner,
  onSuccess,
  onNavigate,
}: LoginPageProps) {
  const { login, sessionNotice, clearSessionNotice } = useAuth()
  const [username, setUsername] = useState(initialUsername)
  const [password, setPassword] = useState('')
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})
  const [error, setError] = useState<string | null>(null)
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setError(null)
    clearSessionNotice()
    onClearSuccessBanner()

    const clientErrors: Record<string, string[]> = {}
    if (!username.trim()) clientErrors.username = ['Username is required.']
    if (!password) clientErrors.password = ['Password is required.']

    if (Object.keys(clientErrors).length > 0) {
      setFieldErrors(clientErrors)
      return
    }

    setFieldErrors({})
    setIsSubmitting(true)
    try {
      await login(username.trim(), password)
      onSuccess()
    } catch (err) {
      if (err instanceof ApiError) {
        setFieldErrors(err.fieldErrors)
        setError(err.message)
      } else {
        setError(err instanceof Error ? err.message : 'Unable to log in right now.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <div className="auth-container">
      <div className="auth-card">
        <p className="eyebrow">Welcome back</p>
        <h1>Sign in</h1>
        <p className="auth-subtitle">
          Log in to create, update, delete insurance applications and manage supporting images.
        </p>

        {successBanner && (
          <div className="form-alert form-alert--success" role="status">
            {successBanner}
          </div>
        )}

        {sessionNotice && (
          <div className="form-alert form-alert--warning" role="alert">
            {sessionNotice}
          </div>
        )}

        {error && (
          <div className="form-alert form-alert--error" role="alert">
            {error}
          </div>
        )}

        <form onSubmit={(e) => void handleSubmit(e)} className="form-stack" noValidate>
          <div className="form-field">
            <label htmlFor="login-username">Username</label>
            <input
              id="login-username"
              type="text"
              autoComplete="username"
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              placeholder="Enter your username"
              disabled={isSubmitting}
            />
            {fieldErrors.username?.map((msg) => (
              <span key={msg} className="field-error">
                {msg}
              </span>
            ))}
          </div>

          <div className="form-field">
            <label htmlFor="login-password">Password</label>
            <input
              id="login-password"
              type="password"
              autoComplete="current-password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="Enter your password"
              disabled={isSubmitting}
            />
            {fieldErrors.password?.map((msg) => (
              <span key={msg} className="field-error">
                {msg}
              </span>
            ))}
          </div>

          <button type="submit" className="btn-primary btn-block" disabled={isSubmitting}>
            {isSubmitting ? 'Signing in...' : 'Sign In'}
          </button>
        </form>

        <p className="auth-footer">
          Don&apos;t have an account?{' '}
          <button
            type="button"
            className="btn-link"
            onClick={() => onNavigate({ page: 'register' })}
          >
            Create one
          </button>
        </p>
      </div>
    </div>
  )
}
