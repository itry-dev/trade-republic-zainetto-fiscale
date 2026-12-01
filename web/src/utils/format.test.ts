import { describe, expect, it } from 'vitest'
import {
  FormatCurrency,
  FormatDate,
  FormatDateTime,
  FormatNumber,
  FromDateTimeLocalInput,
  GainCssClass,
  ToDateTimeLocalInput,
} from './format'

// Intl uses non-breaking spaces: normalize them to compare with plain strings.
const _normalizeSpaces = (value: string): string => value.replace(/\s/g, ' ')

describe('FormatCurrency', () => {
  it('formats euros with Italian separators', () => {
    expect(_normalizeSpaces(FormatCurrency(1234.5))).toBe('1.234,50 €')
  })

  it('shows a dash for missing values', () => {
    expect(FormatCurrency(null)).toBe('—')
  })

  it('keeps more decimals for unit prices', () => {
    expect(_normalizeSpaces(FormatCurrency(4.0515, 'EUR', 4))).toBe('4,0515 €')
    expect(_normalizeSpaces(FormatCurrency(48.5, 'EUR', 4))).toBe('48,50 €')
  })
})

describe('GainCssClass', () => {
  it('is green for gains, red for losses, neutral otherwise', () => {
    expect(GainCssClass(10)).toBe('text-success')
    expect(GainCssClass(-1)).toBe('text-danger')
    expect(GainCssClass(0)).toBe('')
    expect(GainCssClass(null)).toBe('')
  })
})

describe('FormatNumber', () => {
  it('keeps fractional shares', () => {
    expect(FormatNumber(18.511662)).toBe('18,511662')
  })
})

describe('FormatDateTime', () => {
  it('shows UTC instants in Italian time', () => {
    expect(FormatDateTime('2025-01-14T11:31:16.692Z')).toBe('14/01/2025, 12:31')
  })
})

describe('FormatDate', () => {
  it('reorders an ISO date', () => {
    expect(FormatDate('2029-12-31')).toBe('31/12/2029')
  })
})

describe('datetime-local conversion', () => {
  it('converts UTC to Italian winter time', () => {
    expect(ToDateTimeLocalInput('2025-01-14T11:31:16Z')).toBe('2025-01-14T12:31')
  })

  it('converts UTC to Italian summer time', () => {
    expect(ToDateTimeLocalInput('2025-07-01T08:00:00Z')).toBe('2025-07-01T10:00')
  })

  it('converts Italian winter time back to UTC', () => {
    expect(FromDateTimeLocalInput('2025-01-14T12:31')).toBe('2025-01-14T11:31:00.000Z')
  })

  it('converts Italian summer time back to UTC', () => {
    expect(FromDateTimeLocalInput('2025-07-01T10:00')).toBe('2025-07-01T08:00:00.000Z')
  })

  it('handles the new year boundary', () => {
    expect(FromDateTimeLocalInput('2026-01-01T00:30')).toBe('2025-12-31T23:30:00.000Z')
  })
})
