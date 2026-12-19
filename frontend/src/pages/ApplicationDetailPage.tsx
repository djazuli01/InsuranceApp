import { useCallback, useEffect, useState } from 'react'
import {
  deleteApplication,
  fetchApplicationById,
  updateApplication,
} from '../api/applicationsApi'
import { ApplicationFormModal } from '../components/ApplicationFormModal'
import { STATUS_BADGE_CLASS } from '../components/ApplicationTable'
import { ConfirmModal } from '../components/ConfirmModal'
import { ImageGallerySection } from '../components/ImageGallerySection'
import { useAuth } from '../context/AuthContext'
import type { AppRoute } from '../hooks/useHashRoute'
import type {
  CreateApplicationInput,
  InsuranceApplication,
  UpdateApplicationInput,
} from '../types/insurance'
import { formatIsoDateTime, formatPremium } from '../utils/format'

interface ApplicationDetailPageProps {
  applicationId: string
  onNavigate: (route: AppRoute) => void
}

export function ApplicationDetailPage({
  applicationId,
  onNavigate,
}: ApplicationDetailPageProps) {
  const { authFetch } = useAuth()

  const [application, setApplication] = useState<InsuranceApplication | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const [editModalOpen, setEditModalOpen] = useState(false)
  const [deleteModalOpen, setDeleteModalOpen] = useState(false)
  const [isDeleting, setIsDeleting] = useState(false)

  const loadApplication = useCallback(
    async (signal?: AbortSignal) => {
      setIsLoading(true)
      setError(null)
      try {
        const data = await fetchApplicationById(authFetch, applicationId, signal)
        setApplication(data)
      } catch (err) {
        if (err instanceof DOMException && err.name === 'AbortError') return
        setError(err instanceof Error ? err.message : 'Unable to load application.')
      } finally {
        if (!signal?.aborted) setIsLoading(false)
      }
    },
    [authFetch, applicationId],
  )

  useEffect(() => {
    const controller = new AbortController()
    void loadApplication(controller.signal)
    return () => controller.abort()
  }, [loadApplication])

  const handleUpdate = async (id: string, payload: UpdateApplicationInput) => {
    const updated = await updateApplication(authFetch, id, payload)
    setApplication(updated)
  }

  const handleUnusedCreate = async (_payload: CreateApplicationInput) => {
    // Only edit mode is used on the detail page.
  }

  const handleConfirmDelete = async () => {
    if (!application) return
    setIsDeleting(true)
    setError(null)
    try {
      await deleteApplication(authFetch, application.id)
      onNavigate({ page: 'manage' })
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Could not delete application.')
      setIsDeleting(false)
    }
  }

  return (
    <div className="container">
      <div className="breadcrumb">
        <button
          type="button"
          className="btn-link"
          onClick={() => onNavigate({ page: 'manage' })}
        >
          &larr; Back to Manage Applications
        </button>
      </div>

      {isLoading ? (
        <div className="card-state">
          <div className="loading-inline" role="status">
            <span className="spinner" aria-hidden="true" />
            <span>Loading application details...</span>
          </div>
        </div>
      ) : error || !application ? (
        <div className="alert-error" role="alert">
          <div>
            <strong>Application unavailable</strong>
            <p>{error || 'The requested application could not be found.'}</p>
          </div>
          <button
            type="button"
            className="btn-retry"
            onClick={() => void loadApplication()}
          >
            Retry
          </button>
        </div>
      ) : (
        <>
          <div className="page-header">
            <div>
              <p className="eyebrow">Application Detail</p>
              <div className="title-with-badge">
                <h1>{application.applicationNumber}</h1>
                <span className={`status-badge ${STATUS_BADGE_CLASS[application.status]}`}>
                  {application.status}
                </span>
              </div>
            </div>
            <div className="row-actions">
              <button
                type="button"
                className="btn-secondary"
                onClick={() => setEditModalOpen(true)}
              >
                Edit
              </button>
              <button
                type="button"
                className="btn-danger"
                onClick={() => setDeleteModalOpen(true)}
              >
                Delete
              </button>
            </div>
          </div>

          <section className="detail-card" aria-label="Application details">
            <dl className="detail-grid">
              <div>
                <dt>Customer Name</dt>
                <dd>{application.customerName}</dd>
              </div>
              <div>
                <dt>Product Code</dt>
                <dd>
                  <span className="product-pill">{application.productCode}</span>
                </dd>
              </div>
              <div>
                <dt>Premium</dt>
                <dd className="tabular">{formatPremium(application.premium)}</dd>
              </div>
              <div>
                <dt>Status</dt>
                <dd>
                  <span className={`status-badge ${STATUS_BADGE_CLASS[application.status]}`}>
                    {application.status}
                  </span>
                </dd>
              </div>
              <div>
                <dt>Created At</dt>
                <dd className="tabular">{formatIsoDateTime(application.createdAt)}</dd>
              </div>
              <div>
                <dt>Last Updated</dt>
                <dd className="tabular">{formatIsoDateTime(application.updatedAt)}</dd>
              </div>
              <div className="detail-span-2">
                <dt>Application ID</dt>
                <dd className="mono">{application.id}</dd>
              </div>
            </dl>
          </section>

          <ImageGallerySection applicationId={application.id} />

          <ApplicationFormModal
            isOpen={editModalOpen}
            mode="edit"
            initialValue={application}
            onClose={() => setEditModalOpen(false)}
            onSubmitCreate={handleUnusedCreate}
            onSubmitUpdate={handleUpdate}
          />

          <ConfirmModal
            isOpen={deleteModalOpen}
            title="Delete Application"
            message={`Are you sure you want to delete "${application.applicationNumber}" (${application.customerName})? All attached images will also be deleted.`}
            confirmLabel="Delete Application"
            isBusy={isDeleting}
            onConfirm={() => void handleConfirmDelete()}
            onCancel={() => setDeleteModalOpen(false)}
          />
        </>
      )}
    </div>
  )
}
