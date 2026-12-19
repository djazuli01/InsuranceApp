import type {
  ApplicationImage,
  CreateApplicationInput,
  DashboardApplicationsQuery,
  InsuranceApplication,
  ListResponse,
  PagedResponse,
  UpdateApplicationInput,
} from '../types/insurance'
import { API_BASE, ensureOk } from './apiClient'

export type AuthorizedFetchFn = (input: string, init?: RequestInit) => Promise<Response>

export async function fetchProtectedApplications(
  authFetch: AuthorizedFetchFn,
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

  const response = await authFetch(`${API_BASE}/api/applications?${params.toString()}`, {
    headers: { Accept: 'application/json' },
    signal,
  })
  await ensureOk(response)
  return (await response.json()) as PagedResponse<InsuranceApplication>
}

export async function fetchApplicationById(
  authFetch: AuthorizedFetchFn,
  id: string,
  signal?: AbortSignal,
): Promise<InsuranceApplication> {
  const response = await authFetch(`${API_BASE}/api/applications/${encodeURIComponent(id)}`, {
    headers: { Accept: 'application/json' },
    signal,
  })
  await ensureOk(response)
  return (await response.json()) as InsuranceApplication
}

export async function createApplication(
  authFetch: AuthorizedFetchFn,
  payload: CreateApplicationInput,
): Promise<InsuranceApplication> {
  const response = await authFetch(`${API_BASE}/api/applications`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
    body: JSON.stringify(payload),
  })
  await ensureOk(response)
  return (await response.json()) as InsuranceApplication
}

export async function updateApplication(
  authFetch: AuthorizedFetchFn,
  id: string,
  payload: UpdateApplicationInput,
): Promise<InsuranceApplication> {
  const response = await authFetch(`${API_BASE}/api/applications/${encodeURIComponent(id)}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
    body: JSON.stringify(payload),
  })
  await ensureOk(response)
  return (await response.json()) as InsuranceApplication
}

export async function deleteApplication(
  authFetch: AuthorizedFetchFn,
  id: string,
): Promise<void> {
  const response = await authFetch(`${API_BASE}/api/applications/${encodeURIComponent(id)}`, {
    method: 'DELETE',
  })
  await ensureOk(response)
}

export async function fetchApplicationImages(
  authFetch: AuthorizedFetchFn,
  applicationId: string,
  signal?: AbortSignal,
): Promise<ApplicationImage[]> {
  const response = await authFetch(
    `${API_BASE}/api/applications/${encodeURIComponent(applicationId)}/images`,
    {
      headers: { Accept: 'application/json' },
      signal,
    },
  )
  await ensureOk(response)
  const body = (await response.json()) as ListResponse<ApplicationImage>
  return body.data
}

export async function uploadApplicationImage(
  authFetch: AuthorizedFetchFn,
  applicationId: string,
  file: File,
): Promise<ApplicationImage> {
  const formData = new FormData()
  formData.append('file', file)

  const response = await authFetch(
    `${API_BASE}/api/applications/${encodeURIComponent(applicationId)}/images`,
    {
      method: 'POST',
      body: formData,
    },
  )
  await ensureOk(response)
  return (await response.json()) as ApplicationImage
}

export async function fetchImageBlob(
  authFetch: AuthorizedFetchFn,
  imageId: string,
  signal?: AbortSignal,
): Promise<Blob> {
  const response = await authFetch(`${API_BASE}/api/images/${encodeURIComponent(imageId)}`, {
    signal,
  })
  await ensureOk(response)
  return response.blob()
}

export async function deleteApplicationImage(
  authFetch: AuthorizedFetchFn,
  imageId: string,
): Promise<void> {
  const response = await authFetch(`${API_BASE}/api/images/${encodeURIComponent(imageId)}`, {
    method: 'DELETE',
  })
  await ensureOk(response)
}
