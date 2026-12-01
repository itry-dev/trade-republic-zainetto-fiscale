import type { InstrumentResponse, PagedResponse, TradeQuery, TradeRequest, TradeResponse } from '../types/api'
import { BuildQueryString } from '../utils/query'
import { RequestJson, SendJson } from './http'

const _baseUrl = '/api/trades'

// #region QueryTrades
export function QueryTrades(query: TradeQuery): Promise<PagedResponse<TradeResponse>> {
  const queryString = BuildQueryString({ ...query })
  return RequestJson<PagedResponse<TradeResponse>>(`${_baseUrl}${queryString}`)
}
// #endregion

// #region GetInstruments
export function GetInstruments(): Promise<InstrumentResponse[]> {
  return RequestJson<InstrumentResponse[]>(`${_baseUrl}/instruments`)
}
// #endregion

// #region CreateTrade
export function CreateTrade(request: TradeRequest): Promise<TradeResponse> {
  return SendJson<TradeResponse>(_baseUrl, 'POST', request)
}
// #endregion

// #region UpdateTrade
export function UpdateTrade(id: number, request: TradeRequest): Promise<TradeResponse> {
  return SendJson<TradeResponse>(`${_baseUrl}/${id}`, 'PUT', request)
}
// #endregion

// #region DeleteTrade
export function DeleteTrade(id: number): Promise<void> {
  return RequestJson<void>(`${_baseUrl}/${id}`, { method: 'DELETE' })
}
// #endregion
