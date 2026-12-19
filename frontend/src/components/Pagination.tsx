interface PaginationProps {
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
  disabled?: boolean
  onPageChange: (page: number) => void
  onPageSizeChange: (pageSize: number) => void
}

const PAGE_SIZES = [10, 20, 50, 100]

function buildPageNumbers(current: number, total: number): (number | 'ellipsis')[] {
  if (total <= 7) {
    return Array.from({ length: total }, (_, idx) => idx + 1)
  }

  const pages: (number | 'ellipsis')[] = [1]
  const start = Math.max(2, current - 1)
  const end = Math.min(total - 1, current + 1)

  if (start > 2) pages.push('ellipsis')
  for (let p = start; p <= end; p++) pages.push(p)
  if (end < total - 1) pages.push('ellipsis')

  pages.push(total)
  return pages
}

export function Pagination({
  page,
  pageSize,
  totalCount,
  totalPages,
  disabled = false,
  onPageChange,
  onPageSizeChange,
}: PaginationProps) {
  const startRecord = totalCount === 0 ? 0 : (page - 1) * pageSize + 1
  const endRecord = Math.min(page * pageSize, totalCount)
  const effectiveTotalPages = Math.max(1, totalPages)
  const pageNumbers = totalPages > 0 ? buildPageNumbers(page, totalPages) : []

  return (
    <div className="pagination-bar">
      <div className="pagination-meta">
        <label className="inline-control">
          <span>Page size:</span>
          <select
            value={pageSize}
            disabled={disabled}
            onChange={(e) => onPageSizeChange(Number(e.target.value))}
          >
            {PAGE_SIZES.map((size) => (
              <option key={size} value={size}>
                {size}
              </option>
            ))}
          </select>
        </label>
        <span className="record-summary">
          {totalCount === 0
            ? 'Showing 0 of 0'
            : `Showing ${startRecord}–${endRecord} of ${totalCount.toLocaleString('en-US')}`}
        </span>
      </div>

      {totalPages > 0 && (
        <nav className="pagination-nav" aria-label="Pagination">
          <button
            type="button"
            className="page-btn"
            onClick={() => onPageChange(page - 1)}
            disabled={disabled || page <= 1}
            aria-label="Previous page"
          >
            &lt;
          </button>

          {pageNumbers.map((item, idx) =>
            item === 'ellipsis' ? (
              <span key={`ellipsis-${idx}`} className="page-ellipsis" aria-hidden="true">
                &hellip;
              </span>
            ) : (
              <button
                key={item}
                type="button"
                className={`page-btn ${item === page ? 'page-btn--active' : ''}`}
                onClick={() => onPageChange(item)}
                disabled={disabled}
                aria-current={item === page ? 'page' : undefined}
              >
                {item}
              </button>
            ),
          )}

          <button
            type="button"
            className="page-btn"
            onClick={() => onPageChange(page + 1)}
            disabled={disabled || page >= effectiveTotalPages}
            aria-label="Next page"
          >
            &gt;
          </button>
        </nav>
      )}
    </div>
  )
}
