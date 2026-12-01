import type { Platform, TaxBackpackResponse } from '../types/api'
import { BuildQueryString } from '../utils/query'
import { RequestJson } from './http'

// #region GetTaxBackpack
/** Returns the tax backpack of one platform, or of all platforms when none is given. */
export function GetTaxBackpack(platform?: Platform): Promise<TaxBackpackResponse> {
  const queryString = BuildQueryString({ platform })
  return RequestJson<TaxBackpackResponse>(`/api/tax-backpack${queryString}`)
}
// #endregion
