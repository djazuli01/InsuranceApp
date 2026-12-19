import { useCallback, useEffect, useState } from 'react'
import { fetchDashboardApplications, fetchDashboardSummary } from './api/dashboardApi'
import { ApplicationTable } from './components/ApplicationTable'
import { SummaryCards } from './components/SummaryCards'
import type { DashboardSummary, InsuranceApplication } from './types/insurance'

function App() {
  const [summary, setSummary] = useState<DashboardSummary | null>(null)
  const [applications, setApplications] = useState<InsuranceApplication[]>([])
  const [totalCount, setTotalCount] = useState(0)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const loadDashboard = useCallback(async (signal?: AbortSignal) => {
    setIsLoading(true)
    setError(null)

    try {
      const [summaryData, applicationsPage] = await Promise.all([
        fetchDashboardSummary(signal),
        fetchDashboardApplications({ page: 1, pageSize: 10, sort: 'createdAt desc' }, signal),
      ])

      setSummary(summaryData)
      setApplications(applicationsPage.data)
      setTotalCount(applicationsPage.totalCount)
    } catch (err) {
      if (err instanceof DOMException && err.name === 'AbortError') {
        return
      }
      setError(
        err instanceof Error
          ? err.message
          : 'Unable to load dashboard data. Please try again.',
      )
    } finally {
      if (!signal?.aborted) {
        setIsLoading(false)
      }
    }
  }, [])

  useEffect(() => {
    const controller = new AbortController()
    void loadDashboard(controller.signal)
    return () => controller.abort()
  }, [loadDashboard])

  return (
    <div className="page">
      <div className="container">
        <header className="dashboard-header">
          <div>
            <p className="eyebrow">Overview</p>
            <h1>Insurance Application Dashboard</h1>
          </div>
          <button
            type="button"
            className="btn-secondary"
            onClick={() => void loadDashboard()}
            disabled={isLoading}
          >
            {isLoading ? 'Refreshing...' : 'Refresh'}
          </button>
        </header>

        {error && (
          <div className="alert-error" role="alert">
            <div>
              <strong>Could not load dashboard data</strong>
              <p>{error}</p>
            </div>
            <button type="button" className="btn-retry" onClick={() => void loadDashboard()}>
              Retry
            </button>
          </div>
        )}

        <SummaryCards summary={summary} isLoading={isLoading} />

        <section className="table-section" aria-label="Insurance applications">
          <div className="section-header">
            <h2>Applications</h2>
            {!isLoading && !error && (
              <span className="record-summary">
                Showing {applications.length} of {totalCount}
              </span>
            )}
          </div>

          <ApplicationTable
            applications={applications}
            isLoading={isLoading}
            emptyMessage={
              error
                ? 'Application records are unavailable while the API error persists.'
                : 'No insurance applications found.'
            }
          />
        </section>
      </div>
    </div>
  )
}

export default App
