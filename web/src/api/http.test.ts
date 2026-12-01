import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError, BuildApiUrl, GetErrorMessage, RequestJson, SendJson } from './http'

// #region _mockFetch
function _mockFetch(status: number, body?: unknown): ReturnType<typeof vi.fn> {
  const fetchMock = vi.fn().mockResolvedValue(
    new Response(body === undefined ? null : JSON.stringify(body), {
      status,
      headers: { 'Content-Type': 'application/json' },
    }),
  )
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}
// #endregion

afterEach(() => {
  vi.unstubAllGlobals()
  vi.unstubAllEnvs()
})

describe('BuildApiUrl', () => {
  it('keeps the path relative when no address is configured', () => {
    vi.stubEnv('VITE_API_BASE_URL', '')

    expect(BuildApiUrl('/api/trades')).toBe('/api/trades')
  })

  it('prepends the configured address, ignoring a trailing slash', () => {
    vi.stubEnv('VITE_API_BASE_URL', 'https://localhost:7276/')

    expect(BuildApiUrl('/api/trades')).toBe('https://localhost:7276/api/trades')
  })
})

describe('RequestJson with a configured address', () => {
  it('calls the configured API', async () => {
    vi.stubEnv('VITE_API_BASE_URL', 'https://localhost:7276')
    const fetchMock = _mockFetch(200, {})

    await RequestJson('/api/imports/platforms')

    expect(fetchMock.mock.calls[0]?.[0]).toBe('https://localhost:7276/api/imports/platforms')
  })
})

describe('RequestJson', () => {
  it('returns the parsed body', async () => {
    _mockFetch(200, { value: 42 })

    const result = await RequestJson<{ value: number }>('/api/test')

    expect(result.value).toBe(42)
  })

  it('returns undefined for 204', async () => {
    _mockFetch(204)

    const result = await RequestJson<void>('/api/test', { method: 'DELETE' })

    expect(result).toBeUndefined()
  })

  it('throws a translated ApiError with normalized field errors', async () => {
    _mockFetch(400, {
      title: 'Validation failed',
      errors: { quantity: ['Quantity must be greater than zero.'], '$.price': ['The JSON value could not be converted to System.Decimal.'] },
    })

    const error = await RequestJson('/api/test').catch((caught: unknown) => caught)

    expect(error).toBeInstanceOf(ApiError)
    const apiError = error as ApiError
    expect(apiError.Status).toBe(400)
    expect(apiError.message).toBe('Alcuni dati non sono validi.')
    expect(apiError.FieldErrors.quantity).toEqual(['La quantità deve essere maggiore di zero.'])
    expect(apiError.FieldErrors.price).toEqual(['Valore non valido.'])
  })

  it('uses the detail when present', async () => {
    _mockFetch(400, { title: 'Invalid file', detail: 'The file is empty.' })

    const error = (await RequestJson('/api/test').catch((caught: unknown) => caught)) as ApiError

    expect(error.message).toBe('Il file è vuoto.')
  })
})

describe('SendJson', () => {
  it('sends the body as JSON', async () => {
    const fetchMock = _mockFetch(200, {})

    await SendJson('/api/test', 'PUT', { name: 'x' })

    const init = fetchMock.mock.calls[0]?.[1] as RequestInit
    expect(init.method).toBe('PUT')
    expect(init.body).toBe('{"name":"x"}')
    expect(new Headers(init.headers).get('Content-Type')).toBe('application/json')
  })
})

describe('GetErrorMessage', () => {
  it('returns a generic message for network errors', () => {
    expect(GetErrorMessage(new TypeError('Failed to fetch'))).toBe('Impossibile contattare il server. Riprova più tardi.')
  })
})
