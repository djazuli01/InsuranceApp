import type { DashboardSummary } from '../types/insurance'

interface SummaryCardsProps {
  summary: DashboardSummary | null
  isLoading: boolean
}

interface CardDefinition {
  key: keyof DashboardSummary
  label: string
  tone: 'total' | 'submitted' | 'underwriting' | 'approved' | 'rejected'
}

const CARDS: CardDefinition[] = [
  { key: 'totalApplications', label: 'Total', tone: 'total' },
  { key: 'submittedCount', label: 'Submitted', tone: 'submitted' },
  { key: 'underwritingCount', label: 'Underwriting', tone: 'underwriting' },
  { key: 'approvedCount', label: 'Approved', tone: 'approved' },
  { key: 'rejectedCount', label: 'Rejected', tone: 'rejected' },
]

export function SummaryCards({ summary, isLoading }: SummaryCardsProps) {
  return (
    <section className="summary-grid" aria-label="Application status summary">
      {CARDS.map((card) => {
        const count = summary ? summary[card.key] : 0

        return (
          <article key={card.key} className={`summary-card summary-card--${card.tone}`}>
            <span className="summary-card__label">{card.label}</span>
            {isLoading && !summary ? (
              <span className="skeleton skeleton--value" aria-hidden="true" />
            ) : (
              <strong className="summary-card__value">{count.toLocaleString('en-US')}</strong>
            )}
          </article>
        )
      })}
    </section>
  )
}
