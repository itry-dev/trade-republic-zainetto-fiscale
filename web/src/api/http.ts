import { TranslateMessage } from '../utils/errorMessages'

/** Shape of the ASP.NET Core ProblemDetails / ValidationProblemDetails responses. */
interface ProblemDetails {
  title?: string
  detail?: string
  status?: number
  errors?: Record<string, string[]>
}

/** Error returned by the API, already translated to Italian. */
export class ApiError extends Error {
  readonly Status: number

  /** Messages per field, with camelCase keys matching the request properties. */
  readonly FieldErrors: Record<string, string[]>

  constructor(status: number, message: string, fieldErrors: Record<string, string[]>) {
    super(message)
    this.name = 'ApiError'
    this.Status = status
    this.FieldErrors = fieldErrors
  }
}

// #region BuildApiUrl
/**
 * Prepends the API address configured in VITE_API_BASE_URL (.env) to a path like "/api/trades".
 * Without a configured address the path stays relative (same origin as the page).
 */
export function BuildApiUrl(path: string): string {
  const baseUrl = (import.meta.env.VITE_API_BASE_URL ?? '').trim().replace(/\/+$/, '')
  return `${baseUrl}${path}`
}
// #endregion

// #region RequestJson
/** Sends a request to the API path and returns the parsed JSON body (undefined for 204 No Content). */
export async function RequestJson<T>(path: string, init: RequestInit = {}): Promise<T> {
  const headers = new Headers(init.headers)
  headers.set('Accept', 'application/json')

  const response = await fetch(BuildApiUrl(path), { ...init, headers })
  if (!response.ok) {
    throw await _toApiError(response)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (await response.json()) as T
}
// #endregion

// #region SendJson
/** Sends a JSON body with the given method. */
export function SendJson<T>(path: string, method: 'POST' | 'PUT', body: unknown): Promise<T> {
  return RequestJson<T>(path, {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
}
// #endregion

// #region GetErrorMessage
/** Returns a message to show for any error thrown by the API calls. */
export function GetErrorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    return error.message
  }

  return 'Impossibile contattare il server. Riprova più tardi.'
}
// #endregion

// #region _toApiError
async function _toApiError(response: Response): Promise<ApiError> {
  let problem: ProblemDetails = {}
  try {
    problem = (await response.json()) as ProblemDetails
  } catch {
    // Body missing or not JSON: fall back to the status code.
  }

  const message = problem.detail ?? problem.title ?? `Errore ${response.status}`
  return new ApiError(response.status, TranslateMessage(message), _normalizeFieldErrors(problem.errors))
}
// #endregion

// #region _normalizeFieldErrors
// ASP.NET may return keys like "Quantity" or "$.quantity": they become "quantity".
function _normalizeFieldErrors(errors: Record<string, string[]> | undefined): Record<string, string[]> {
  const normalized: Record<string, string[]> = {}
  if (errors === undefined) {
    return normalized
  }

  for (const [key, messages] of Object.entries(errors)) {
    const withoutPrefix = key.startsWith('$.') ? key.slice(2) : key
    const camelCaseKey = withoutPrefix.charAt(0).toLowerCase() + withoutPrefix.slice(1)
    normalized[camelCaseKey] = messages.map(TranslateMessage)
  }

  return normalized
}
// #endregion
