import { describe, expect, it } from 'vitest'
import type { TradeResponse } from '../types/api'
import { CalculateAmount, CreateEmptyTradeRequest, TradeToRequest } from './tradeForm'

describe('CalculateAmount', () => {
  it('rounds to cents', () => {
    expect(CalculateAmount(18, 4.0515)).toBe(72.93)
    expect(CalculateAmount(0.511662, 4.0515)).toBe(2.07)
  })
})

describe('CreateEmptyTradeRequest', () => {
  it('defaults to a buy of a stock in euros', () => {
    const request = CreateEmptyTradeRequest('TradeRepublic', '2026-01-01T10:00:00.000Z')

    expect(request.side).toBe('Buy')
    expect(request.assetClass).toBe('Stock')
    expect(request.gainIncomeType).toBe('OtherIncome')
    expect(request.currency).toBe('EUR')
  })
})

describe('TradeToRequest', () => {
  it('keeps only the editable fields', () => {
    const trade: TradeResponse = {
      ...CreateEmptyTradeRequest('TradeRepublic', '2026-01-01T10:00:00.000Z'),
      id: 3,
      externalId: 'tx-3',
      isManuallyEdited: false,
      importBatchId: 1,
      realizedGain: 10,
      offsetLoss: 0,
      hasMissingCostBasis: false,
      isin: 'IT0000072618',
    }

    const request = TradeToRequest(trade)

    expect(request.isin).toBe('IT0000072618')
    expect(request).not.toHaveProperty('id')
    expect(request).not.toHaveProperty('realizedGain')
  })
})
