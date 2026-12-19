import { useAuth } from '../context/AuthContext'
import type { AppRoute } from '../hooks/useHashRoute'

interface NavbarProps {
  route: AppRoute
  onNavigate: (route: AppRoute) => void
}

export function Navbar({ route, onNavigate }: NavbarProps) {
  const { session, isAuthenticated, logout } = useAuth()

  const handleLogout = async () => {
    await logout()
    onNavigate({ page: 'dashboard' })
  }

  const isManageActive = route.page === 'manage' || route.page === 'detail'

  return (
    <header className="navbar">
      <div className="navbar__inner">
        <button
          type="button"
          className="brand"
          onClick={() => onNavigate({ page: 'dashboard' })}
        >
          <span className="brand__mark" aria-hidden="true">
            IA
          </span>
          <span className="brand__text">InsuranceApp</span>
        </button>

        <nav className="navbar__links" aria-label="Main navigation">
          <button
            type="button"
            className={`nav-link ${route.page === 'dashboard' ? 'nav-link--active' : ''}`}
            onClick={() => onNavigate({ page: 'dashboard' })}
          >
            Dashboard
          </button>
          <button
            type="button"
            className={`nav-link ${isManageActive ? 'nav-link--active' : ''}`}
            onClick={() =>
              onNavigate(isAuthenticated ? { page: 'manage' } : { page: 'login' })
            }
          >
            Manage Applications
          </button>
        </nav>

        <div className="navbar__auth">
          {isAuthenticated && session ? (
            <>
              <span className="user-chip" title={`Signed in as ${session.username}`}>
                {session.username}
              </span>
              <button
                type="button"
                className="btn-secondary btn-sm"
                onClick={() => void handleLogout()}
              >
                Logout
              </button>
            </>
          ) : (
            <>
              <button
                type="button"
                className={`btn-ghost btn-sm ${route.page === 'login' ? 'btn-ghost--active' : ''}`}
                onClick={() => onNavigate({ page: 'login' })}
              >
                Login
              </button>
              <button
                type="button"
                className="btn-primary btn-sm"
                onClick={() => onNavigate({ page: 'register' })}
              >
                Register
              </button>
            </>
          )}
        </div>
      </div>
    </header>
  )
}
