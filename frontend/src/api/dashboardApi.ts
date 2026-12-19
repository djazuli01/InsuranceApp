import type {
  DashboardApplicationsQuery,
  DashboardSummary,
  InsuranceApplication,
  PagedResponse,
} from '../types/insurance'

const API_BASE = (import.meta.env.VITE_API_BASE_URL as string | undefined)?.replace(/\/$/, '') ?? ''

async function readErrorMessage(response: Response): Promise<string> {
  try {
    const body = (await response.json()) as { detail?: string; title?: string }
    return body.detail || body.title || `Request failed with status ${response.status}.`
  } catch {
    return `Request failed with status ${response.status}.`
  }
}

export async function fetchDashboardSummary(signal?: AbortSignal): Promise<DashboardSummary> {
  const response = await fetch(`${API_BASE}/api/dashboard/summary`, {
    headers: { Accept: 'application/json' },
    signal,
  })

  if (!response.ok) {
    throw new Error(await readErrorMessage(response))
  }

  return (await response.json()) as DashboardSummary
}

export async function fetchDashboardApplications(
  query: DashboardApplicationsQuery = {},
  signal?: AbortSignal,
): Promise<PagedResponse<InsuranceApplication>> {
  const params = new URLSearchParams()
  params.set('page', String(query.page ?? 1))
  params.set('pageSize', String(query.pageSize ?? 10))
  params.set('sort', query.sort ?? 'createdAt desc')

  if (query.status) {
    params.set('status', query.status)
  }

  const response = await fetch(`${API_BASE}/api/dashboard/applications?${params.toString()}`, {
    headers: { Accept: 'application/json' },
    signal,
  })

  if (!response.ok) {
    throw new Error(await readErrorMessage(response))
  }

  return (await response.json()) as PagedResponse<InsuranceApplication>
}
