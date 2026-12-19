import { useEffect, useState } from 'react'

interface HealthResponse {
  status: string
  database: string
  environment: string
  timestampUtc: string
}

function App() {
  const [health, setHealth] = useState<HealthResponse | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    fetch('/api/health')
      .then((res) => {
        if (!res.ok) throw new Error(`HTTP ${res.status}`)
        return res.json() as Promise<HealthResponse>
      })
      .then(setHealth)
      .catch(() => setError('Backend API is not reachable right now.'))
  }, [])

  return (
    <main className="container">
      <h1>Insurance Application Dashboard</h1>
      <p className="subtitle">
        Project initialized — dashboard features will be added in upcoming milestones.
      </p>

      <section className="card">
        <h2>API Status</h2>
        {error && <p className="status-error">{error}</p>}
        {!error && !health && <p className="status-loading">Checking backend connection...</p>}
        {health && (
          <dl className="status-list">
            <div>
              <dt>Status</dt>
              <dd>{health.status}</dd>
            </div>
            <div>
              <dt>Database</dt>
              <dd>{health.database}</dd>
            </div>
            <div>
              <dt>Environment</dt>
              <dd>{health.environment}</dd>
            </div>
          </dl>
        )}
      </section>
    </main>
  )
}

export default App
