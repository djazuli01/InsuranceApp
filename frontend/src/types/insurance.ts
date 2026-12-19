export type ApplicationStatus =
  | 'Submitted'
  | 'Underwriting'
  | 'Approved'
  | 'Rejected'

export const APPLICATION_STATUSES: ApplicationStatus[] = [
  'Submitted',
  'Underwriting',
  'Approved',
  'Rejected',
]

export interface InsuranceApplication {
  id: string
  applicationNumber: string
  customerName: string
  productCode: string
  premium: number
  status: ApplicationStatus
  createdAt: string
  updatedAt: string
}

export interface CreateApplicationInput {
  applicationNumber: string
  customerName: string
  productCode: string
  premium: number
}

export interface UpdateApplicationInput extends CreateApplicationInput {
  status: ApplicationStatus
}

export interface ApplicationImage {
  id: string
  applicationId: string
  fileName: string
  contentType: string
  fileSize: number
  createdAt: string
}

export interface ListResponse<T> {
  data: T[]
}

export interface PagedResponse<T> {
  data: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface DashboardSummary {
  totalApplications: number
  submittedCount: number
  underwritingCount: number
  approvedCount: number
  rejectedCount: number
}

export type SortDirection = 'createdAt desc' | 'createdAt asc'

export interface DashboardApplicationsQuery {
  page?: number
  pageSize?: number
  status?: ApplicationStatus | ''
  sort?: SortDirection
}

export interface RegisterResponse {
  id: string
  username: string
}

export interface LoginResponse {
  accessToken: string
  refreshToken: string
  expiresAt: string
}

export interface AuthSession {
  username: string
  accessToken: string
  refreshToken: string
  expiresAt: string
}
