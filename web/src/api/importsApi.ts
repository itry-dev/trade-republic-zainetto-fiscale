import type { ImportResultResponse, Platform, PlatformResponse } from '../types/api'
import { RequestJson } from './http'

const _baseUrl = '/api/imports'

// #region GetPlatforms
export function GetPlatforms(): Promise<PlatformResponse[]> {
  return RequestJson<PlatformResponse[]>(`${_baseUrl}/platforms`)
}
// #endregion

// #region ImportFile
export function ImportFile(platform: Platform, file: File): Promise<ImportResultResponse> {
  const form = new FormData()
  form.append('platform', platform)
  form.append('file', file)

  // No Content-Type header: the browser sets multipart/form-data with the boundary.
  return RequestJson<ImportResultResponse>(_baseUrl, { method: 'POST', body: form })
}
// #endregion
