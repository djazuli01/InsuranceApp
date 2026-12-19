import { useEffect, useState, type FormEvent } from 'react'
import { ApiError } from '../api/apiClient'
import {
  APPLICATION_STATUSES,
  type ApplicationStatus,
  type CreateApplicationInput,
  type InsuranceApplication,
  type UpdateApplicationInput,
} from '../types/insurance'

interface ApplicationFormModalProps {
  isOpen: boolean
  mode: 'create' | 'edit'
  initialValue?: InsuranceApplication | null
  onClose: () => void
  onSubmitCreate: (payload: CreateApplicationInput) => Promise<void>
  onSubmitUpdate: (id: string, payload: UpdateApplicationInput) => Promise<void>
}

export function ApplicationFormModal({
  isOpen,
  mode,
  initialValue,
  onClose,
  onSubmitCreate,
  onSubmitUpdate,
}: ApplicationFormModalProps) {
  const [applicationNumber, setApplicationNumber] = useState('')
  const [customerName, setCustomerName] = useState('')
  const [productCode, setProductCode] = useState('')
  const [premium, setPremium] = useState('')
  const [status, setStatus] = useState<ApplicationStatus>('Submitted')

  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})
  const [formError, setFormError] = useState<string | null>(null)
  const [isSubmitting, setIsSubmitting] = useState(false)

  useEffect(() => {
    if (!isOpen) return
    setFieldErrors({})
    setFormError(null)
    if (mode === 'edit' && initialValue) {
      setApplicationNumber(initialValue.applicationNumber)
      setCustomerName(initialValue.customerName)
      setProductCode(initialValue.productCode)
      setPremium(String(initialValue.premium))
      setStatus(initialValue.status)
    } else {
      setApplicationNumber('')
      setCustomerName('')
      setProductCode('')
      setPremium('')
      setStatus('Submitted')
    }
  }, [isOpen, mode, initialValue])

  if (!isOpen) return null

  const validateClient = (): Record<string, string[]> => {
    const errors: Record<string, string[]> = {}
    if (!applicationNumber.trim()) {
      errors.applicationNumber = ['Application number is required.']
    } else if (applicationNumber.trim().length > 50) {
      errors.applicationNumber = ['Application number must not exceed 50 characters.']
    }

    if (!customerName.trim()) {
      errors.customerName = ['Customer name is required.']
    } else if (customerName.trim().length > 200) {
      errors.customerName = ['Customer name must not exceed 200 characters.']
    }

    if (!productCode.trim()) {
      errors.productCode = ['Product code is required.']
    } else if (productCode.trim().length > 50) {
      errors.productCode = ['Product code must not exceed 50 characters.']
    }

    const numericPremium = Number(premium)
    if (!premium.trim() || Number.isNaN(numericPremium)) {
      errors.premium = ['Premium must be a valid number.']
    } else if (numericPremium <= 0) {
      errors.premium = ['Premium must be greater than zero.']
    } else if (!/^\d+(\.\d{1,2})?$/.test(premium.trim())) {
      errors.premium = ['Premium must have at most 2 decimal places.']
    }

    return errors
  }

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setFormError(null)

    const clientErrors = validateClient()
    if (Object.keys(clientErrors).length > 0) {
      setFieldErrors(clientErrors)
      return
    }

    setFieldErrors({})
    setIsSubmitting(true)

    try {
      const basePayload: CreateApplicationInput = {
        applicationNumber: applicationNumber.trim(),
        customerName: customerName.trim(),
        productCode: productCode.trim(),
        premium: Number(premium),
      }

      if (mode === 'create') {
        await onSubmitCreate(basePayload)
      } else if (initialValue) {
        await onSubmitUpdate(initialValue.id, { ...basePayload, status })
      }
      onClose()
    } catch (err) {
      if (err instanceof ApiError) {
        setFieldErrors(err.fieldErrors)
        setFormError(err.message)
      } else {
        setFormError(err instanceof Error ? err.message : 'Unable to save application.')
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <div
      className="modal-backdrop"
      role="dialog"
      aria-modal="true"
      aria-labelledby="app-form-title"
    >
      <div className="modal">
        <div className="modal__header">
          <h2 id="app-form-title">
            {mode === 'create' ? 'New Insurance Application' : 'Edit Insurance Application'}
          </h2>
          <button
            type="button"
            className="modal__close"
            onClick={onClose}
            disabled={isSubmitting}
            aria-label="Close"
          >
            &times;
          </button>
        </div>

        <form onSubmit={(e) => void handleSubmit(e)} noValidate>
          <div className="modal__body form-stack">
            {formError && (
              <div className="form-alert form-alert--error" role="alert">
                {formError}
              </div>
            )}

            <div className="form-field">
              <label htmlFor="app-number">Application Number</label>
              <input
                id="app-number"
                type="text"
                maxLength={50}
                value={applicationNumber}
                onChange={(e) => setApplicationNumber(e.target.value)}
                placeholder="e.g. APP-0001"
                disabled={isSubmitting}
              />
              {fieldErrors.applicationNumber?.map((msg) => (
                <span key={msg} className="field-error">
                  {msg}
                </span>
              ))}
            </div>

            <div className="form-field">
              <label htmlFor="customer-name">Customer Name</label>
              <input
                id="customer-name"
                type="text"
                maxLength={200}
                value={customerName}
                onChange={(e) => setCustomerName(e.target.value)}
                placeholder="e.g. Budi Santoso"
                disabled={isSubmitting}
              />
              {fieldErrors.customerName?.map((msg) => (
                <span key={msg} className="field-error">
                  {msg}
                </span>
              ))}
            </div>

            <div className="form-row">
              <div className="form-field">
                <label htmlFor="product-code">Product Code</label>
                <input
                  id="product-code"
                  type="text"
                  maxLength={50}
                  value={productCode}
                  onChange={(e) => setProductCode(e.target.value)}
                  placeholder="e.g. LIFE-01"
                  disabled={isSubmitting}
                />
                {fieldErrors.productCode?.map((msg) => (
                  <span key={msg} className="field-error">
                    {msg}
                  </span>
                ))}
              </div>

              <div className="form-field">
                <label htmlFor="premium">Premium</label>
                <input
                  id="premium"
                  type="number"
                  step="0.01"
                  min="0.01"
                  value={premium}
                  onChange={(e) => setPremium(e.target.value)}
                  placeholder="e.g. 1200.00"
                  disabled={isSubmitting}
                />
                {fieldErrors.premium?.map((msg) => (
                  <span key={msg} className="field-error">
                    {msg}
                  </span>
                ))}
              </div>
            </div>

            {mode === 'create' ? (
              <p className="field-hint">
                Initial status is automatically set to <strong>Submitted</strong>.
              </p>
            ) : (
              <div className="form-field">
                <label htmlFor="app-status">Status</label>
                <select
                  id="app-status"
                  value={status}
                  onChange={(e) => setStatus(e.target.value as ApplicationStatus)}
                  disabled={isSubmitting}
                >
                  {APPLICATION_STATUSES.map((s) => (
                    <option key={s} value={s}>
                      {s}
                    </option>
                  ))}
                </select>
                {fieldErrors.status?.map((msg) => (
                  <span key={msg} className="field-error">
                    {msg}
                  </span>
                ))}
              </div>
            )}
          </div>

          <div className="modal__footer">
            <button
              type="button"
              className="btn-secondary"
              onClick={onClose}
              disabled={isSubmitting}
            >
              Cancel
            </button>
            <button type="submit" className="btn-primary" disabled={isSubmitting}>
              {isSubmitting
                ? 'Saving...'
                : mode === 'create'
                  ? 'Create Application'
                  : 'Save Changes'}
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}
