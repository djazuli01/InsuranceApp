import { useCallback, useEffect, useState } from 'react'
import {
  createApplication,
  deleteApplication,
  fetchProtectedApplications,
  updateApplication,
} from '../api/applicationsApi'
import { ApplicationFormModal } from '../components/ApplicationFormModal'
import { ApplicationTable } from '../components/ApplicationTable'
import { ConfirmModal } from '../components/ConfirmModal'
import { Pagination } from '../components/Pagination'
import { useAuth } from '../context/AuthContext'
import type { AppRoute } from '../hooks/useHashRoute'
import {
  APPLICATION_STATUSES,
  type ApplicationStatus,
  type CreateApplicationInput,
  type InsuranceApplication,
  type SortDirection,
  type UpdateApplicationInput,
} from '../types/insurance'

interface ApplicationsManagePageProps {
  onNavigate: (route: AppRoute) => void
}

export function ApplicationsManagePage({ onNavigate }: ApplicationsManagePageProps) {
  const { authFetch } = useAuth()

  const [applications, setApplications] = useState<InsuranceApplication[]>([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [statusFilter, setStatusFilter] = useState<ApplicationStatus | ''>('')
  const [sort, setSort] = useState<SortDirection>('createdAt desc')
  const [totalCount, setTotalCount] = useState(0)
  const [totalPages, setTotalPages] = useState(0)

  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [toast, setToast] = useState<string | null>(null)

  const [formModalOpen, setFormModalOpen] = useState(false)
  const [formMode, setFormMode] = useState<'create' | 'edit'>('create')
  const [editingApp, setEditingApp] = useState<InsuranceApplication | null>(null)

  const [deletingApp, setDeletingApp] = useState<InsuranceApplication | null>(null)
  const [isDeleting, setIsDeleting] = useState(false)

  const loadApplications = useCallback(
    async (signal?: AbortSignal) => {
      setIsLoading(true)
      setError(null)
      try {
        const result = await fetchProtectedApplications(
          authFetch,
          { page, pageSize, status: statusFilter, sort },
          signal,
        )
        setApplications(result.data)
        setTotalCount(result.totalCount)
        setTotalPages(result.totalPages)
      } catch (err) {
        if (err instanceof DOMException && err.name === 'AbortError') return
        setError(err instanceof Error ? err.message : 'Unable to load applications.')
      } finally {
        if (!signal?.aborted) setIsLoading(false)
      }
    },
    [authFetch, page, pageSize, statusFilter, sort],
  )

  useEffect(() => {
    const controller = new AbortController()
    void loadApplications(controller.signal)
    return () => controller.abort()
  }, [loadApplications])

  const openCreateModal = () => {
    setToast(null)
    setFormMode('create')
    setEditingApp(null)
    setFormModalOpen(true)
  }

  const openEditModal = (app: InsuranceApplication) => {
    setToast(null)
    setFormMode('edit')
    setEditingApp(app)
    setFormModalOpen(true)
  }

  const handleCreate = async (payload: CreateApplicationInput) => {
    const created = await createApplication(authFetch, payload)
    setToast(`Application "${created.applicationNumber}" created.`)
    if (page !== 1) {
      setPage(1)
    } else {
      await loadApplications()
    }
  }

  const handleUpdate = async (id: string, payload: UpdateApplicationInput) => {
    const updated = await updateApplication(authFetch, id, payload)
    setToast(`Application "${updated.applicationNumber}" updated.`)
    await loadApplications()
  }

  const handleConfirmDelete = async () => {
    if (!deletingApp) return
    setIsDeleting(true)
    setError(null)
    try {
      await deleteApplication(authFetch, deletingApp.id)
      setToast(`Application "${deletingApp.applicationNumber}" deleted.`)
      setDeletingApp(null)
      if (applications.length === 1 && page > 1) {
        setPage(page - 1)
      } else {
        await loadApplications()
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Could not delete application.')
    } finally {
      setIsDeleting(false)
    }
  }

  return (
    <div className="container">
      <div className="page-header">
        <div>
          <p className="eyebrow">Protected Workspace</p>
          <h1>Manage Applications</h1>
        </div>
        <div className="row-actions">
          <button
            type="button"
            className="btn-secondary"
            onClick={() => void loadApplications()}
            disabled={isLoading}
          >
            Refresh
          </button>
          <button type="button" className="btn-primary" onClick={openCreateModal}>
            + New Application
          </button>
        </div>
      </div>

      {toast && (
        <div className="form-alert form-alert--success dismissible-alert" role="status">
          <span>{toast}</span>
          <button
            type="button"
            className="alert-dismiss"
            onClick={() => setToast(null)}
            aria-label="Dismiss notification"
          >
            &times;
          </button>
        </div>
      )}

      {error && (
        <div className="alert-error" role="alert">
          <div>
            <strong>Action failed</strong>
            <p>{error}</p>
          </div>
          <button type="button" className="btn-retry" onClick={() => void loadApplications()}>
            Retry
          </button>
        </div>
      )}

      <section className="table-section" aria-label="Manage insurance applications">
        <div className="toolbar">
          <label className="inline-control">
            <span>Status:</span>
            <select
              value={statusFilter}
              disabled={isLoading}
              onChange={(e) => {
                setStatusFilter(e.target.value as ApplicationStatus | '')
                setPage(1)
              }}
            >
              <option value="">All</option>
              {APPLICATION_STATUSES.map((s) => (
                <option key={s} value={s}>
                  {s}
                </option>
              ))}
            </select>
          </label>
          {statusFilter && (
            <button
              type="button"
              className="btn-link"
              onClick={() => {
                setStatusFilter('')
                setPage(1)
              }}
            >
              Clear filter
            </button>
          )}
        </div>

        <ApplicationTable
          applications={applications}
          isLoading={isLoading}
          sort={sort}
          onToggleSort={() => {
            setSort((prev) => (prev === 'createdAt desc' ? 'createdAt asc' : 'createdAt desc'))
            setPage(1)
          }}
          emptyMessage={
            statusFilter
              ? `No applications match the "${statusFilter}" status filter.`
              : 'No applications yet. Click "+ New Application" to create one.'
          }
          actions={{
            onView: (app) => onNavigate({ page: 'detail', id: app.id }),
            onEdit: openEditModal,
            onDelete: setDeletingApp,
          }}
        />

        <Pagination
          page={page}
          pageSize={pageSize}
          totalCount={totalCount}
          totalPages={totalPages}
          disabled={isLoading}
          onPageChange={setPage}
          onPageSizeChange={(next) => {
            setPageSize(next)
            setPage(1)
          }}
        />
      </section>

      <ApplicationFormModal
        isOpen={formModalOpen}
        mode={formMode}
        initialValue={editingApp}
        onClose={() => setFormModalOpen(false)}
        onSubmitCreate={handleCreate}
        onSubmitUpdate={handleUpdate}
      />

      <ConfirmModal
        isOpen={Boolean(deletingApp)}
        title="Delete Application"
        message={
          deletingApp
            ? `Are you sure you want to delete "${deletingApp.applicationNumber}" (${deletingApp.customerName})? All attached images will also be deleted.`
            : ''
        }
        confirmLabel="Delete Application"
        isBusy={isDeleting}
        onConfirm={() => void handleConfirmDelete()}
        onCancel={() => setDeletingApp(null)}
      />
    </div>
  )
}
