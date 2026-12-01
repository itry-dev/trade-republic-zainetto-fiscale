import type { AssetClass, GainIncomeType, TradeSide } from '../types/api'

// Italian labels for the values sent by the backend.

export interface SelectOption<T extends string> {
  value: T
  label: string
}

export const SideLabels: Record<TradeSide, string> = {
  Buy: 'Acquisto',
  Sell: 'Vendita',
}

export const AssetClassLabels: Record<AssetClass, string> = {
  Stock: 'Azione',
  Fund: 'Fondo / ETF / ETC',
  Bond: 'Obbligazione',
  Crypto: 'Cripto',
  Derivative: 'Derivato',
  Other: 'Altro',
}

export const GainIncomeTypeLabels: Record<GainIncomeType, string> = {
  OtherIncome: 'Redditi diversi (compensabile)',
  CapitalIncome: 'Redditi di capitale (ETF)',
}

// #region ToOptions
export function ToOptions<T extends string>(labels: Record<T, string>): SelectOption<T>[] {
  return (Object.keys(labels) as T[]).map((value) => ({ value, label: labels[value] }))
}
// #endregion
