import { useCallback, useEffect, useRef, useState, type ChangeEvent, type DragEvent } from 'react'
import {
  deleteApplicationImage,
  fetchApplicationImages,
  fetchImageBlob,
  uploadApplicationImage,
} from '../api/applicationsApi'
import { ApiError } from '../api/apiClient'
import { useAuth } from '../context/AuthContext'
import type { ApplicationImage } from '../types/insurance'
import { formatFileSize, formatIsoDateTime } from '../utils/format'
import { AuthenticatedImage } from './AuthenticatedImage'
import { ConfirmModal } from './ConfirmModal'

const MAX_FILE_SIZE_BYTES = 5 * 1024 * 1024 // 5 MB
const ALLOWED_EXTENSIONS = ['.jpg', '.jpeg', '.png']

interface ImageGallerySectionProps {
  applicationId: string
}

export function ImageGallerySection({ applicationId }: ImageGallerySectionProps) {
  const { authFetch } = useAuth()
  const fileInputRef = useRef<HTMLInputElement | null>(null)

  const [images, setImages] = useState<ApplicationImage[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const [isUploading, setIsUploading] = useState(false)
  const [uploadError, setUploadError] = useState<string | null>(null)
  const [uploadSuccess, setUploadSuccess] = useState<string | null>(null)
  const [isDragOver, setIsDragOver] = useState(false)

  const [previewImage, setPreviewImage] = useState<ApplicationImage | null>(null)
  const [imageToDelete, setImageToDelete] = useState<ApplicationImage | null>(null)
  const [isDeleting, setIsDeleting] = useState(false)

  const loadImages = useCallback(
    async (signal?: AbortSignal) => {
      setIsLoading(true)
      setError(null)
      try {
        const list = await fetchApplicationImages(authFetch, applicationId, signal)
        setImages(list)
      } catch (err) {
        if (err instanceof DOMException && err.name === 'AbortError') return
        setError(err instanceof Error ? err.message : 'Unable to load images.')
      } finally {
        if (!signal?.aborted) setIsLoading(false)
      }
    },
    [authFetch, applicationId],
  )

  useEffect(() => {
    const controller = new AbortController()
    void loadImages(controller.signal)
    return () => controller.abort()
  }, [loadImages])

  const handleUploadFile = async (file: File) => {
    setUploadError(null)
    setUploadSuccess(null)

    const lowerName = file.name.toLowerCase()
    const hasValidExtension = ALLOWED_EXTENSIONS.some((ext) => lowerName.endsWith(ext))
    if (!hasValidExtension) {
      setUploadError('Only JPG, JPEG, and PNG image files are supported.')
      return
    }

    if (file.size === 0) {
      setUploadError('The selected file is empty.')
      return
    }

    if (file.size > MAX_FILE_SIZE_BYTES) {
      setUploadError('Image exceeds the 5 MB maximum file size.')
      return
    }

    setIsUploading(true)
    try {
      const uploaded = await uploadApplicationImage(authFetch, applicationId, file)
      setImages((prev) => [...prev, uploaded])
      setUploadSuccess(`Uploaded "${uploaded.fileName}".`)
    } catch (err) {
      if (err instanceof ApiError) {
        const fileMessages = err.fieldErrors.file
        setUploadError(fileMessages?.[0] || err.message)
      } else {
        setUploadError(err instanceof Error ? err.message : 'Upload failed.')
      }
    } finally {
      setIsUploading(false)
      if (fileInputRef.current) {
        fileInputRef.current.value = ''
      }
    }
  }

  const onFileSelected = (e: ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0]
    if (file) void handleUploadFile(file)
  }

  const onDrop = (e: DragEvent<HTMLDivElement>) => {
    e.preventDefault()
    setIsDragOver(false)
    const file = e.dataTransfer.files?.[0]
    if (file) void handleUploadFile(file)
  }

  const handleDownload = async (img: ApplicationImage) => {
    try {
      const blob = await fetchImageBlob(authFetch, img.id)
      const url = URL.createObjectURL(blob)
      const anchor = document.createElement('a')
      anchor.href = url
      anchor.download = img.fileName
      document.body.appendChild(anchor)
      anchor.click()
      anchor.remove()
      URL.revokeObjectURL(url)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Could not download image.')
    }
  }

  const handleConfirmDelete = async () => {
    if (!imageToDelete) return
    setIsDeleting(true)
    setError(null)
    try {
      await deleteApplicationImage(authFetch, imageToDelete.id)
      setImages((prev) => prev.filter((item) => item.id !== imageToDelete.id))
      if (previewImage?.id === imageToDelete.id) {
        setPreviewImage(null)
      }
      setImageToDelete(null)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Could not delete image.')
    } finally {
      setIsDeleting(false)
    }
  }

  return (
    <section className="gallery-section" aria-label="Supporting documents">
      <div className="section-header">
        <h2>Supporting Images</h2>
        <span className="record-summary">
          {images.length} {images.length === 1 ? 'image' : 'images'}
        </span>
      </div>

      <div
        className={`upload-dropzone ${isDragOver ? 'upload-dropzone--active' : ''}`}
        onDragOver={(e) => {
          e.preventDefault()
          setIsDragOver(true)
        }}
        onDragLeave={() => setIsDragOver(false)}
        onDrop={onDrop}
      >
        <input
          ref={fileInputRef}
          id="image-upload-input"
          type="file"
          accept=".jpg,.jpeg,.png,image/jpeg,image/png"
          onChange={onFileSelected}
          disabled={isUploading}
          className="sr-only"
        />
        <div className="upload-dropzone__content">
          <p className="upload-dropzone__title">
            {isUploading ? 'Uploading image...' : 'Upload supporting image'}
          </p>
          <p className="upload-dropzone__hint">
            Drag and drop a JPG, JPEG, or PNG file (max 5 MB), or choose from your device.
          </p>
          <button
            type="button"
            className="btn-secondary btn-sm"
            disabled={isUploading}
            onClick={() => fileInputRef.current?.click()}
          >
            {isUploading ? 'Uploading...' : 'Select File'}
          </button>
        </div>
      </div>

      {uploadError && (
        <div className="form-alert form-alert--error" role="alert">
          {uploadError}
        </div>
      )}

      {uploadSuccess && (
        <div className="form-alert form-alert--success" role="status">
          {uploadSuccess}
        </div>
      )}

      {error && (
        <div className="alert-error" role="alert">
          <div>
            <strong>Image error</strong>
            <p>{error}</p>
          </div>
          <button type="button" className="btn-retry" onClick={() => void loadImages()}>
            Retry
          </button>
        </div>
      )}

      {isLoading ? (
        <div className="card-state">
          <div className="loading-inline" role="status">
            <span className="spinner" aria-hidden="true" />
            <span>Loading images...</span>
          </div>
        </div>
      ) : images.length === 0 ? (
        <div className="card-state">
          <p className="empty-message">No supporting images uploaded for this application yet.</p>
        </div>
      ) : (
        <div className="image-grid">
          {images.map((img) => (
            <article key={img.id} className="image-card">
              <button
                type="button"
                className="image-card__thumb-btn"
                onClick={() => setPreviewImage(img)}
                title={`Preview ${img.fileName}`}
              >
                <AuthenticatedImage
                  imageId={img.id}
                  alt={img.fileName}
                  className="image-card__thumb"
                />
              </button>
              <div className="image-card__meta">
                <p className="image-card__name" title={img.fileName}>
                  {img.fileName}
                </p>
                <p className="image-card__details">
                  <span>{img.contentType}</span> &middot; <span>{formatFileSize(img.fileSize)}</span>
                </p>
                <p className="image-card__date">{formatIsoDateTime(img.createdAt)}</p>
                <div className="image-card__actions">
                  <button
                    type="button"
                    className="btn-table"
                    onClick={() => void handleDownload(img)}
                  >
                    Download
                  </button>
                  <button
                    type="button"
                    className="btn-table btn-table--danger"
                    onClick={() => setImageToDelete(img)}
                  >
                    Delete
                  </button>
                </div>
              </div>
            </article>
          ))}
        </div>
      )}

      {previewImage && (
        <div
          className="modal-backdrop"
          role="dialog"
          aria-modal="true"
          aria-labelledby="preview-title"
          onClick={() => setPreviewImage(null)}
        >
          <div className="modal modal--lg" onClick={(e) => e.stopPropagation()}>
            <div className="modal__header">
              <h2 id="preview-title" className="truncate">
                {previewImage.fileName}
              </h2>
              <button
                type="button"
                className="modal__close"
                onClick={() => setPreviewImage(null)}
                aria-label="Close preview"
              >
                &times;
              </button>
            </div>
            <div className="modal__body lightbox-body">
              <AuthenticatedImage
                imageId={previewImage.id}
                alt={previewImage.fileName}
                className="lightbox-image"
              />
            </div>
            <div className="modal__footer">
              <span className="record-summary">
                {previewImage.contentType} &middot; {formatFileSize(previewImage.fileSize)}
              </span>
              <div className="row-actions">
                <button
                  type="button"
                  className="btn-secondary"
                  onClick={() => void handleDownload(previewImage)}
                >
                  Download
                </button>
                <button
                  type="button"
                  className="btn-primary"
                  onClick={() => setPreviewImage(null)}
                >
                  Close
                </button>
              </div>
            </div>
          </div>
        </div>
      )}

      <ConfirmModal
        isOpen={Boolean(imageToDelete)}
        title="Delete Image"
        message={
          imageToDelete
            ? `Are you sure you want to permanently delete "${imageToDelete.fileName}"?`
            : ''
        }
        confirmLabel="Delete Image"
        isBusy={isDeleting}
        onConfirm={() => void handleConfirmDelete()}
        onCancel={() => setImageToDelete(null)}
      />
    </section>
  )
}
