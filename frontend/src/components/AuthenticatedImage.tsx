import { useEffect, useState } from 'react'
import { fetchImageBlob } from '../api/applicationsApi'
import { useAuth } from '../context/AuthContext'

interface AuthenticatedImageProps {
  imageId: string
  alt: string
  className?: string
  onBlobLoaded?: (objectUrl: string) => void
}

/**
 * Fetches protected image binary content using the Bearer access token and renders it via an object URL.
 */
export function AuthenticatedImage({
  imageId,
  alt,
  className,
  onBlobLoaded,
}: AuthenticatedImageProps) {
  const { authFetch } = useAuth()
  const [objectUrl, setObjectUrl] = useState<string | null>(null)
  const [failed, setFailed] = useState(false)

  useEffect(() => {
    const controller = new AbortController()
    let activeUrl: string | null = null
    setFailed(false)
    setObjectUrl(null)

    fetchImageBlob(authFetch, imageId, controller.signal)
      .then((blob) => {
        if (controller.signal.aborted) return
        activeUrl = URL.createObjectURL(blob)
        setObjectUrl(activeUrl)
        onBlobLoaded?.(activeUrl)
      })
      .catch((err) => {
        if (err instanceof DOMException && err.name === 'AbortError') return
        setFailed(true)
      })

    return () => {
      controller.abort()
      if (activeUrl) {
        URL.revokeObjectURL(activeUrl)
      }
    }
  }, [authFetch, imageId, onBlobLoaded])

  if (failed) {
    return <div className="image-placeholder image-placeholder--error">Preview unavailable</div>
  }

  if (!objectUrl) {
    return (
      <div className="image-placeholder">
        <span className="spinner" aria-label="Loading image" />
      </div>
    )
  }

  return <img src={objectUrl} alt={alt} className={className} />
}
