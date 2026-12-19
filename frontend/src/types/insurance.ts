export type ApplicationStatus =
  | 'Submitted'
  | 'Underwriting'
  | 'Approved'
  | 'Rejected'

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

export interface DashboardApplicationsQuery {
  page?: number
  pageSize?: number
  status?: ApplicationStatus | ''
  sort?: 'createdAt asc' | 'createdAt desc'
}
