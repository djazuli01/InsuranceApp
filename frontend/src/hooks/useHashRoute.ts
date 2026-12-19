import { useCallback, useEffect, useState } from 'react'

export type AppRoute =
  | { page: 'dashboard' }
  | { page: 'login' }
  | { page: 'register' }
  | { page: 'manage' }
  | { page: 'detail'; id: string }

function parseHash(hash: string): AppRoute {
  const cleaned = hash.replace(/^#/, '') || '/'

  if (cleaned === '/login') return { page: 'login' }
  if (cleaned === '/register') return { page: 'register' }
  if (cleaned === '/applications') return { page: 'manage' }

  const detailMatch = cleaned.match(/^\/applications\/([^/]+)$/)
  if (detailMatch) {
    return { page: 'detail', id: decodeURIComponent(detailMatch[1]) }
  }

  return { page: 'dashboard' }
}

export function routeToHash(route: AppRoute): string {
  switch (route.page) {
    case 'login':
      return '#/login'
    case 'register':
      return '#/register'
    case 'manage':
      return '#/applications'
    case 'detail':
      return `#/applications/${encodeURIComponent(route.id)}`
    default:
      return '#/'
  }
}

export function useHashRoute(): [AppRoute, (route: AppRoute) => void] {
  const [route, setRoute] = useState<AppRoute>(() => parseHash(window.location.hash))

  useEffect(() => {
    const onHashChange = () => setRoute(parseHash(window.location.hash))
    window.addEventListener('hashchange', onHashChange)
    return () => window.removeEventListener('hashchange', onHashChange)
  }, [])

  const navigate = useCallback((next: AppRoute) => {
    const targetHash = routeToHash(next)
    if (window.location.hash !== targetHash) {
      window.location.hash = targetHash
    } else {
      setRoute(next)
    }
  }, [])

  return [route, navigate]
}
