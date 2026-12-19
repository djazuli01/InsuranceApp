import type { ApplicationStatus, InsuranceApplication } from '../types/insurance'
import { formatIsoDate, formatPremium } from '../utils/format'

interface ApplicationTableProps {
  applications: InsuranceApplication[]
  isLoading: boolean
  emptyMessage?: string
}

const STATUS_CLASS: Record<ApplicationStatus, string> = {
  Submitted: 'status-badge--submitted',
  Underwriting: 'status-badge--underwriting',
  Approved: 'status-badge--approved',
  Rejected: 'status-badge--rejected',
}

export function ApplicationTable({
  applications,
  isLoading,
  emptyMessage = 'No insurance applications found.',
}: ApplicationTableProps) {
  return (
    <div className="table-card">
      <div className="table-scroll">
        <table className="applications-table">
          <thead>
            <tr>
              <th scope="col">Application Number</th>
              <th scope="col">Customer Name</th>
              <th scope="col">Product Code</th>
              <th scope="col" className="text-right">Premium</th>
              <th scope="col">Status</th>
              <th scope="col">Created Date</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={6} className="table-state">
                  <div className="loading-inline" role="status" aria-live="polite">
                    <span className="spinner" aria-hidden="true" />
                    <span>Loading applications...</span>
                  </div>
                </td>
              </tr>
            ) : applications.length === 0 ? (
              <tr>
                <td colSpan={6} className="table-state table-state--empty">
                  {emptyMessage}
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
                    <span className={`status-badge ${STATUS_CLASS[app.status]}`}>
                      {app.status}
                    </span>
                  </td>
                  <td className="tabular muted">{formatIsoDate(app.createdAt)}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </div>
  )
}
