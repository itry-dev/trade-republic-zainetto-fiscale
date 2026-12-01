import type { Platform, TradeRequest, TradeResponse } from '../types/api'

// #region CreateEmptyTradeRequest
/** Default values for a manually entered trade. */
export function CreateEmptyTradeRequest(platform: Platform, executedAtUtc: string): TradeRequest {
  return {
    platform,
    executedAtUtc,
    side: 'Buy',
    assetClass: 'Stock',
    gainIncomeType: 'OtherIncome',
    isin: '',
    name: '',
    quantity: 0,
    price: 0,
    amount: 0,
    fee: 0,
    tax: 0,
    currency: 'EUR',
    description: null,
  }
}
// #endregion

// #region TradeToRequest
/** Copies the editable values of a trade. */
export function TradeToRequest(trade: TradeResponse): TradeRequest {
  return {
    platform: trade.platform,
    executedAtUtc: trade.executedAtUtc,
    side: trade.side,
    assetClass: trade.assetClass,
    gainIncomeType: trade.gainIncomeType,
    isin: trade.isin,
    name: trade.name,
    quantity: trade.quantity,
    price: trade.price,
    amount: trade.amount,
    fee: trade.fee,
    tax: trade.tax,
    currency: trade.currency,
    description: trade.description,
  }
}
// #endregion

// #region CalculateAmount
/** Gross value of the trade (quantity x price), rounded to cents. */
export function CalculateAmount(quantity: number, price: number): number {
  return Math.round(quantity * price * 100) / 100
}
// #endregion
