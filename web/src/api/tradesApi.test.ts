import { afterEach, describe, expect, it, vi } from 'vitest'
import { DeleteTrade, QueryTrades } from './tradesApi'

// #region _mockFetch
function _mockFetch(status: number, body?: unknown): ReturnType<typeof vi.fn> {
  const fetchMock = vi.fn().mockResolvedValue(new Response(body === undefined ? null : JSON.stringify(body), { status }))
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}
// #endregion

afterEach(() => {
  vi.unstubAllGlobals()
})

describe('QueryTrades', () => {
  it('sends only the filters that are set', async () => {
    const fetchMock = _mockFetch(200, { items: [], totalCount: 0, page: 1, pageSize: 50 })

    await QueryTrades({ search: 'intesa', side: 'Sell', page: 1, pageSize: 50 })

    expect(fetchMock.mock.calls[0]?.[0]).toBe('/api/trades?search=intesa&side=Sell&page=1&pageSize=50')
  })
})

describe('DeleteTrade', () => {
  it('calls DELETE on the trade url', async () => {
    const fetchMock = _mockFetch(204)

    await DeleteTrade(7)

    expect(fetchMock.mock.calls[0]?.[0]).toBe('/api/trades/7')
    expect((fetchMock.mock.calls[0]?.[1] as RequestInit).method).toBe('DELETE')
  })
})
