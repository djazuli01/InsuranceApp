export const API_BASE =
  (import.meta.env.VITE_API_BASE_URL as string | undefined)?.replace(/\/$/, '') ?? ''

export class ApiError extends Error {
  public readonly status: number
  public readonly fieldErrors: Record<string, string[]>

  constructor(
    status: number,
    message: string,
    fieldErrors: Record<string, string[]> = {},
  ) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

interface ProblemDetailsBody {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

export async function parseApiError(response: Response): Promise<ApiError> {
  try {
    const body = (await response.json()) as ProblemDetailsBody
    const normalizedErrors: Record<string, string[]> = {}

    if (body.errors) {
      for (const [key, messages] of Object.entries(body.errors)) {
        // Normalize keys to camelCase so PascalCase server keys match form field names.
        const camelKey = key.length > 0 ? key[0].toLowerCase() + key.slice(1) : key
        normalizedErrors[camelKey] = messages
      }
    }

    const message =
      body.detail ||
      body.title ||
      `Request failed with status ${response.status}.`

    return new ApiError(response.status, message, normalizedErrors)
  } catch {
    return new ApiError(
      response.status,
      `Request failed with status ${response.status}.`,
    )
  }
}

export async function ensureOk(response: Response): Promise<Response> {
  if (!response.ok) {
    throw await parseApiError(response)
  }
  return response
}
