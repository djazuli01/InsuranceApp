import { useCallback, useEffect, useState } from 'react'
import { fetchDashboardApplications, fetchDashboardSummary } from '../api/dashboardApi'
import { ApplicationTable } from '../components/ApplicationTable'
import { Pagination } from '../components/Pagination'
import { SummaryCards } from '../components/SummaryCards'
import {
  APPLICATION_STATUSES,
  type ApplicationStatus,
  type DashboardSummary,
  type InsuranceApplication,
  type SortDirection,
} from '../types/insurance'

export function DashboardPage() {
  const [summary, setSummary] = useState<DashboardSummary | null>(null)
  const [applications, setApplications] = useState<InsuranceApplication[]>([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [statusFilter, setStatusFilter] = useState<ApplicationStatus | ''>('')
  const [sort, setSort] = useState<SortDirection>('createdAt desc')
  const [totalCount, setTotalCount] = useState(0)
  const [totalPages, setTotalPages] = useState(0)

  const [isSummaryLoading, setIsSummaryLoading] = useState(true)
  const [isTableLoading, setIsTableLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const loadSummary = useCallback(async (signal?: AbortSignal) => {
    setIsSummaryLoading(true)
    try {
      const data = await fetchDashboardSummary(signal)
      setSummary(data)
    } catch (err) {
      if (err instanceof DOMException && err.name === 'AbortError') return
      setError(
        err instanceof Error ? err.message : 'Unable to load dashboard summary.',
      )
    } finally {
      if (!signal?.aborted) setIsSummaryLoading(false)
    }
  }, [])

  const loadApplications = useCallback(
    async (signal?: AbortSignal) => {
      setIsTableLoading(true)
      setError(null)
      try {
        const result = await fetchDashboardApplications(
          { page, pageSize, status: statusFilter, sort },
          signal,
        )
        setApplications(result.data)
        setTotalCount(result.totalCount)
        setTotalPages(result.totalPages)
      } catch (err) {
        if (err instanceof DOMException && err.name === 'AbortError') return
        setError(
          err instanceof Error
            ? err.message
            : 'Unable to load dashboard applications.',
        )
      } finally {
        if (!signal?.aborted) setIsTableLoading(false)
      }
    },
    [page, pageSize, statusFilter, sort],
  )

  useEffect(() => {
    const controller = new AbortController()
    void loadSummary(controller.signal)
    return () => controller.abort()
  }, [loadSummary])

  useEffect(() => {
    const controller = new AbortController()
    void loadApplications(controller.signal)
    return () => controller.abort()
  }, [loadApplications])

  const handleRefresh = () => {
    setError(null)
    void loadSummary()
    void loadApplications()
  }

  const handleStatusChange = (nextStatus: ApplicationStatus | '') => {
    setStatusFilter(nextStatus)
    setPage(1)
  }

  const handlePageSizeChange = (nextSize: number) => {
    setPageSize(nextSize)
    setPage(1)
  }

  const handleToggleSort = () => {
    setSort((prev) => (prev === 'createdAt desc' ? 'createdAt asc' : 'createdAt desc'))
    setPage(1)
  }

  const emptyMessage = error
    ? 'Application records are unavailable while the API error persists.'
    : statusFilter
      ? `No applications match the "${statusFilter}" status filter.`
      : 'No insurance applications found.'

  return (
    <div className="container">
      <div className="page-header">
        <div>
          <p className="eyebrow">Public Overview</p>
          <h1>Insurance Application Dashboard</h1>
        </div>
        <button
          type="button"
          className="btn-secondary"
          onClick={handleRefresh}
          disabled={isSummaryLoading || isTableLoading}
        >
          {isSummaryLoading || isTableLoading ? 'Refreshing...' : 'Refresh'}
        </button>
      </div>

      {error && (
        <div className="alert-error" role="alert">
          <div>
            <strong>Could not load dashboard data</strong>
            <p>{error}</p>
          </div>
          <button type="button" className="btn-retry" onClick={handleRefresh}>
            Retry
          </button>
        </div>
      )}

      <SummaryCards summary={summary} isLoading={isSummaryLoading} />

      <section className="table-section" aria-label="Insurance applications">
        <div className="toolbar">
          <label className="inline-control">
            <span>Status:</span>
            <select
              value={statusFilter}
              disabled={isTableLoading}
              onChange={(e) => handleStatusChange(e.target.value as ApplicationStatus | '')}
            >
              <option value="">All</option>
              {APPLICATION_STATUSES.map((status) => (
                <option key={status} value={status}>
                  {status}
                </option>
              ))}
            </select>
          </label>

          {statusFilter && (
            <button
              type="button"
              className="btn-link"
              onClick={() => handleStatusChange('')}
            >
              Clear filter
            </button>
          )}
        </div>

        <ApplicationTable
          applications={applications}
          isLoading={isTableLoading}
          sort={sort}
          onToggleSort={handleToggleSort}
          emptyMessage={emptyMessage}
          emptyAction={
            statusFilter && !error
              ? { label: 'Show all applications', onClick: () => handleStatusChange('') }
              : undefined
          }
        />

        <Pagination
          page={page}
          pageSize={pageSize}
          totalCount={totalCount}
          totalPages={totalPages}
          disabled={isTableLoading}
          onPageChange={setPage}
          onPageSizeChange={handlePageSizeChange}
        />
      </section>
    </div>
  )
}
