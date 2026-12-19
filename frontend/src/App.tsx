import { useEffect, useState } from 'react'
import { Navbar } from './components/Navbar'
import { AuthProvider, useAuth } from './context/AuthContext'
import { useHashRoute, type AppRoute } from './hooks/useHashRoute'
import { ApplicationDetailPage } from './pages/ApplicationDetailPage'
import { ApplicationsManagePage } from './pages/ApplicationsManagePage'
import { DashboardPage } from './pages/DashboardPage'
import { LoginPage } from './pages/LoginPage'
import { RegisterPage } from './pages/RegisterPage'

function AppRouter() {
  const [route, navigate] = useHashRoute()
  const { isAuthenticated } = useAuth()

  const [registeredUsername, setRegisteredUsername] = useState('')
  const [loginSuccessBanner, setLoginSuccessBanner] = useState<string | null>(null)
  const [pendingRoute, setPendingRoute] = useState<AppRoute | null>(null)

  const isProtectedRoute = route.page === 'manage' || route.page === 'detail'

  useEffect(() => {
    if (isProtectedRoute && !isAuthenticated) {
      setPendingRoute(route)
      navigate({ page: 'login' })
    }
  }, [isProtectedRoute, isAuthenticated, route, navigate])

  const handleRegistered = (username: string) => {
    setRegisteredUsername(username)
    setLoginSuccessBanner(`Account "${username}" created. Please sign in to continue.`)
    navigate({ page: 'login' })
  }

  const handleLoginSuccess = () => {
    const target = pendingRoute ?? { page: 'manage' as const }
    setPendingRoute(null)
    navigate(target)
  }

  const renderPage = () => {
    if (route.page === 'login') {
      return (
        <LoginPage
          initialUsername={registeredUsername}
          successBanner={loginSuccessBanner}
          onClearSuccessBanner={() => setLoginSuccessBanner(null)}
          onSuccess={handleLoginSuccess}
          onNavigate={navigate}
        />
      )
    }

    if (route.page === 'register') {
      return <RegisterPage onRegistered={handleRegistered} onNavigate={navigate} />
    }

    if (route.page === 'manage' && isAuthenticated) {
      return <ApplicationsManagePage onNavigate={navigate} />
    }

    if (route.page === 'detail' && isAuthenticated) {
      return <ApplicationDetailPage applicationId={route.id} onNavigate={navigate} />
    }

    return <DashboardPage />
  }

  return (
    <div className="app-shell">
      <Navbar route={route} onNavigate={navigate} />
      <main className="page">{renderPage()}</main>
    </div>
  )
}

function App() {
  return (
    <AuthProvider>
      <AppRouter />
    </AuthProvider>
  )
}

export default App
