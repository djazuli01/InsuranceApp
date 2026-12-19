import type {
  ApplicationStatus,
  InsuranceApplication,
  SortDirection,
} from '../types/insurance'
import { formatIsoDate, formatPremium } from '../utils/format'

interface ApplicationTableProps {
  applications: InsuranceApplication[]
  isLoading: boolean
  sort: SortDirection
  onToggleSort: () => void
  emptyMessage?: string
  emptyAction?: { label: string; onClick: () => void }
  actions?: {
    onView: (application: InsuranceApplication) => void
    onEdit: (application: InsuranceApplication) => void
    onDelete: (application: InsuranceApplication) => void
  }
}

export const STATUS_BADGE_CLASS: Record<ApplicationStatus, string> = {
  Submitted: 'status-badge--submitted',
  Underwriting: 'status-badge--underwriting',
  Approved: 'status-badge--approved',
  Rejected: 'status-badge--rejected',
}

export function ApplicationTable({
  applications,
  isLoading,
  sort,
  onToggleSort,
  emptyMessage = 'No insurance applications found.',
  emptyAction,
  actions,
}: ApplicationTableProps) {
  const columnCount = actions ? 7 : 6
  const isDesc = sort === 'createdAt desc'

  return (
    <div className="table-card">
      <div className="table-scroll">
        <table className="applications-table">
          <thead>
            <tr>
              <th scope="col">Application Number</th>
              <th scope="col">Customer Name</th>
              <th scope="col">Product Code</th>
              <th scope="col" className="text-right">
                Premium
              </th>
              <th scope="col">Status</th>
              <th
                scope="col"
                aria-sort={isDesc ? 'descending' : 'ascending'}
              >
                <button
                  type="button"
                  className="sort-header-btn"
                  onClick={onToggleSort}
                  title={`Sort by Created Date (${isDesc ? 'newest first' : 'oldest first'})`}
                >
                  <span>Created Date</span>
                  <span className="sort-indicator" aria-hidden="true">
                    {isDesc ? '▼' : '▲'}
                  </span>
                </button>
              </th>
              {actions && (
                <th scope="col" className="text-right">
                  Actions
                </th>
              )}
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={columnCount} className="table-state">
                  <div className="loading-inline" role="status" aria-live="polite">
                    <span className="spinner" aria-hidden="true" />
                    <span>Loading applications...</span>
                  </div>
                </td>
              </tr>
            ) : applications.length === 0 ? (
              <tr>
                <td colSpan={columnCount} className="table-state table-state--empty">
                  <p className="empty-message">{emptyMessage}</p>
                  {emptyAction && (
                    <button
                      type="button"
                      className="btn-link"
                      onClick={emptyAction.onClick}
                    >
                      {emptyAction.label}
                    </button>
                  )}
                </td>
              </tr>
            ) : (
              applications.map((app) => (
                <tr key={app.id}>
                  <td className="mono">{app.applicationNumber}</td>
                  <td>{app.customerName}</td>
                  <td>
                    <span className="product-pill">{app.productCode}</span>
                  </td>
                  <td className="text-right tabular">{formatPremium(app.premium)}</td>
                  <td>
                    <span className={`status-badge ${STATUS_BADGE_CLASS[app.status]}`}>
                      {app.status}
                    </span>
                  </td>
                  <td className="tabular muted">{formatIsoDate(app.createdAt)}</td>
                  {actions && (
                    <td className="text-right">
                      <div className="row-actions">
                        <button
                          type="button"
                          className="btn-table"
                          onClick={() => actions.onView(app)}
                        >
                          View
                        </button>
                        <button
                          type="button"
                          className="btn-table"
                          onClick={() => actions.onEdit(app)}
                        >
                          Edit
                        </button>
                        <button
                          type="button"
                          className="btn-table btn-table--danger"
                          onClick={() => actions.onDelete(app)}
                        >
                          Delete
                        </button>
                      </div>
                    </td>
                  )}
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </div>
  )
}
