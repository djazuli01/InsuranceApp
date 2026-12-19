import type {
  DashboardApplicationsQuery,
  DashboardSummary,
  InsuranceApplication,
  PagedResponse,
} from '../types/insurance'
import { API_BASE, ensureOk } from './apiClient'

export async function fetchDashboardSummary(signal?: AbortSignal): Promise<DashboardSummary> {
  const response = await fetch(`${API_BASE}/api/dashboard/summary`, {
    headers: { Accept: 'application/json' },
    signal,
  })
  await ensureOk(response)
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
  await ensureOk(response)
  return (await response.json()) as PagedResponse<InsuranceApplication>
}
