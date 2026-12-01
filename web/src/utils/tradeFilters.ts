import type { AssetClass, GainIncomeType, Platform, TradeQuery, TradeSide } from '../types/api'

/** Values of the filter bar. An empty string means "no filter". */
export interface TradeFilterValues {
  search: string
  platform: Platform | ''
  side: TradeSide | ''
  assetClass: AssetClass | ''
  gainIncomeType: GainIncomeType | ''
  isin: string
  /** "yyyy-MM-dd" */
  from: string
  /** "yyyy-MM-dd" */
  to: string
}

// #region CreateEmptyFilters
export function CreateEmptyFilters(): TradeFilterValues {
  return {
    search: '',
    platform: '',
    side: '',
    assetClass: '',
    gainIncomeType: '',
    isin: '',
    from: '',
    to: '',
  }
}
// #endregion

// #region HasActiveFilters
export function HasActiveFilters(filters: TradeFilterValues): boolean {
  return Object.values(filters).some((value) => value.trim() !== '')
}
// #endregion

// #region ToTradeQuery
/** Converts the filter bar values to the API query, dropping the empty ones. */
export function ToTradeQuery(filters: TradeFilterValues, page: number, pageSize: number): TradeQuery {
  return {
    search: _orUndefined(filters.search.trim()),
    platform: _orUndefined(filters.platform),
    side: _orUndefined(filters.side),
    assetClass: _orUndefined(filters.assetClass),
    gainIncomeType: _orUndefined(filters.gainIncomeType),
    isin: _orUndefined(filters.isin),
    from: _orUndefined(filters.from),
    to: _orUndefined(filters.to),
    page,
    pageSize,
  }
}
// #endregion

// #region _orUndefined
function _orUndefined<T extends string>(value: T | ''): T | undefined {
  return value === '' ? undefined : value
}
// #endregion
