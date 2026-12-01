import { describe, expect, it } from 'vitest'
import { CreateEmptyFilters, HasActiveFilters, ToTradeQuery } from './tradeFilters'

describe('ToTradeQuery', () => {
  it('drops empty filters and trims the search', () => {
    const filters = { ...CreateEmptyFilters(), search: '  intesa ', side: 'Sell' as const, from: '2025-01-01' }

    const query = ToTradeQuery(filters, 2, 50)

    expect(query).toEqual({
      search: 'intesa',
      platform: undefined,
      side: 'Sell',
      assetClass: undefined,
      gainIncomeType: undefined,
      isin: undefined,
      from: '2025-01-01',
      to: undefined,
      page: 2,
      pageSize: 50,
    })
  })
})

describe('HasActiveFilters', () => {
  it('is false for empty filters', () => {
    expect(HasActiveFilters(CreateEmptyFilters())).toBe(false)
  })

  it('is true when any filter is set', () => {
    expect(HasActiveFilters({ ...CreateEmptyFilters(), isin: 'IT0000072618' })).toBe(true)
  })
})
