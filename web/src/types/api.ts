// DTOs exchanged with StockTrading.Api. Property names match the JSON payload (camelCase).
// Enums are serialized by the backend as strings.

export type Platform = 'TradeRepublic'

export type TradeSide = 'Buy' | 'Sell'

export type AssetClass = 'Stock' | 'Fund' | 'Bond' | 'Crypto' | 'Derivative' | 'Other'

/** Italian tax classification: "OtherIncome" = redditi diversi, "CapitalIncome" = redditi di capitale (ETF). */
export type GainIncomeType = 'OtherIncome' | 'CapitalIncome'

export interface PagedResponse<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
}

// #region Imports

export interface PlatformResponse {
  platform: Platform
  displayName: string
}

export interface ImportRowErrorResponse {
  rowNumber: number
  message: string
}

export interface ImportResultResponse {
  importBatchId: number
  platform: Platform
  fileName: string
  importedCount: number
  duplicateCount: number
  skippedCount: number
  errors: ImportRowErrorResponse[]
}

// #endregion

// #region Trades

export interface TradeRequest {
  platform: Platform
  /** ISO 8601 date-time in UTC. */
  executedAtUtc: string
  side: TradeSide
  assetClass: AssetClass
  gainIncomeType: GainIncomeType
  isin: string
  name: string
  quantity: number
  price: number
  amount: number
  fee: number
  tax: number
  currency: string
  description: string | null
}

export interface TradeResponse extends TradeRequest {
  id: number
  externalId: string
  isManuallyEdited: boolean
  importBatchId: number | null
  realizedGain: number | null
  offsetLoss: number | null
  hasMissingCostBasis: boolean
}

export interface TradeQuery {
  search?: string
  platform?: Platform
  side?: TradeSide
  assetClass?: AssetClass
  gainIncomeType?: GainIncomeType
  isin?: string
  /** Italian day, "yyyy-MM-dd", included. */
  from?: string
  /** Italian day, "yyyy-MM-dd", included. */
  to?: string
  page: number
  pageSize: number
}

export interface InstrumentResponse {
  isin: string
  name: string
}

// #endregion

// #region Tax backpack

export interface YearSummaryResponse {
  year: number
  gains: number
  losses: number
  netGain: number
  taxableGains: number
}

export interface LossLotResponse {
  platform: Platform
  tradeId: number
  isin: string
  name: string
  /** "yyyy-MM-dd" */
  realizedOn: string
  amount: number
  usedAmount: number
  remainingAmount: number
  /** "yyyy-MM-dd" */
  expiresOn: string
  isExpired: boolean
}

export interface TaxBackpackWarningResponse {
  tradeId: number
  platform: Platform
  isin: string
  name: string
  message: string
}

export interface TaxBackpackResponse {
  platform: Platform | null
  calculatedOn: string
  taxRate: number
  totalGains: number
  totalLosses: number
  netRealizedGain: number
  offsetLosses: number
  availableLosses: number
  expiredLosses: number
  recoverableTax: number
  years: YearSummaryResponse[]
  lossLots: LossLotResponse[]
  warnings: TaxBackpackWarningResponse[]
}

// #endregion
