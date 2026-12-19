import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useRef,
  useState,
  type ReactNode,
} from 'react'
import { loginUser, logoutSession, refreshTokens } from '../api/authApi'
import { ApiError } from '../api/apiClient'
import type { AuthSession } from '../types/insurance'

const SESSION_STORAGE_KEY = 'insurance_app_auth_session'
const REFRESH_BUFFER_MS = 60_000 // Refresh proactively 60s before access token expires.

interface AuthContextValue {
  session: AuthSession | null
  isAuthenticated: boolean
  sessionNotice: string | null
  clearSessionNotice: () => void
  login: (username: string, password: string) => Promise<void>
  logout: () => Promise<void>
  authFetch: (input: string, init?: RequestInit) => Promise<Response>
}

const AuthContext = createContext<AuthContextValue | null>(null)

function readStoredSession(): AuthSession | null {
  try {
    const raw = sessionStorage.getItem(SESSION_STORAGE_KEY)
    if (!raw) return null
    const parsed = JSON.parse(raw) as Partial<AuthSession>
    if (
      typeof parsed.username === 'string' &&
      typeof parsed.accessToken === 'string' &&
      typeof parsed.refreshToken === 'string' &&
      typeof parsed.expiresAt === 'string'
    ) {
      if (Date.parse(parsed.expiresAt) <= Date.now()) {
        sessionStorage.removeItem(SESSION_STORAGE_KEY)
        return null
      }
      return parsed as AuthSession
    }
    return null
  } catch {
    return null
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<AuthSession | null>(() => readStoredSession())
  const [sessionNotice, setSessionNotice] = useState<string | null>(null)
  const sessionRef = useRef<AuthSession | null>(session)
  const refreshPromiseRef = useRef<Promise<AuthSession | null> | null>(null)

  const persistSession = useCallback((next: AuthSession | null) => {
    sessionRef.current = next
    setSession(next)
    try {
      if (next) {
        sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(next))
      } else {
        sessionStorage.removeItem(SESSION_STORAGE_KEY)
      }
    } catch {
      // Ignore storage quota / privacy mode errors; in-memory session still works.
    }
  }, [])

  const expireSession = useCallback(
    (notice: string) => {
      persistSession(null)
      setSessionNotice(notice)
    },
    [persistSession],
  )

  const performRefresh = useCallback(async (): Promise<AuthSession | null> => {
    const current = sessionRef.current
    if (!current) return null

    // Access token must still be valid to call /api/auth/refresh (Option 2 contract).
    if (Date.parse(current.expiresAt) <= Date.now()) {
      expireSession('Your session has expired. Please log in again.')
      return null
    }

    if (refreshPromiseRef.current) {
      return refreshPromiseRef.current
    }

    const promise = (async () => {
      try {
        const renewed = await refreshTokens(current.accessToken, current.refreshToken)
        const updated: AuthSession = {
          username: current.username,
          accessToken: renewed.accessToken,
          refreshToken: renewed.refreshToken,
          expiresAt: renewed.expiresAt,
        }
        persistSession(updated)
        return updated
      } catch {
        expireSession('Your session has expired. Please log in again.')
        return null
      } finally {
        refreshPromiseRef.current = null
      }
    })()

    refreshPromiseRef.current = promise
    return promise
  }, [expireSession, persistSession])

  // Schedule automatic token refresh before the current access token expires.
  useEffect(() => {
    if (!session) return

    const expiresMs = Date.parse(session.expiresAt)
    if (Number.isNaN(expiresMs)) return

    const delay = Math.max(1_000, expiresMs - Date.now() - REFRESH_BUFFER_MS)
    const timer = window.setTimeout(() => {
      void performRefresh()
    }, delay)

    return () => window.clearTimeout(timer)
  }, [session, performRefresh])

  const login = useCallback(
    async (username: string, password: string) => {
      const response = await loginUser(username, password)
      setSessionNotice(null)
      persistSession({
        username,
        accessToken: response.accessToken,
        refreshToken: response.refreshToken,
        expiresAt: response.expiresAt,
      })
    },
    [persistSession],
  )

  const logout = useCallback(async () => {
    const current = sessionRef.current
    persistSession(null)
    setSessionNotice(null)

    if (current && Date.parse(current.expiresAt) > Date.now()) {
      try {
        await logoutSession(current.accessToken, current.refreshToken)
      } catch {
        // Session is already cleared locally; ignore network errors on logout.
      }
    }
  }, [persistSession])

  const authFetch = useCallback(
    async (input: string, init: RequestInit = {}): Promise<Response> => {
      let current = sessionRef.current
      if (!current) {
        throw new ApiError(401, 'Please log in to continue.')
      }

      const timeLeft = Date.parse(current.expiresAt) - Date.now()
      if (timeLeft <= 0) {
        expireSession('Your session has expired. Please log in again.')
        throw new ApiError(401, 'Your session has expired. Please log in again.')
      }

      if (timeLeft < REFRESH_BUFFER_MS) {
        const refreshed = await performRefresh()
        if (!refreshed) {
          throw new ApiError(401, 'Your session has expired. Please log in again.')
        }
        current = refreshed
      }

      const headers = new Headers(init.headers)
      headers.set('Authorization', `Bearer ${current.accessToken}`)

      const response = await fetch(input, { ...init, headers })

      if (response.status === 401) {
        expireSession('Your session is no longer valid. Please log in again.')
      }

      return response
    },
    [expireSession, performRefresh],
  )

  const clearSessionNotice = useCallback(() => setSessionNotice(null), [])

  const value = useMemo<AuthContextValue>(
    () => ({
      session,
      isAuthenticated: Boolean(session),
      sessionNotice,
      clearSessionNotice,
      login,
      logout,
      authFetch,
    }),
    [session, sessionNotice, clearSessionNotice, login, logout, authFetch],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext)
  if (!ctx) {
    throw new Error('useAuth must be used inside an AuthProvider.')
  }
  return ctx
}
