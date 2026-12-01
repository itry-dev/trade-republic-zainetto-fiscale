export type QueryValue = string | number | boolean | null | undefined

// #region BuildQueryString
/** Builds "?a=1&b=2" skipping null, undefined and empty values. Returns "" when nothing is left. */
export function BuildQueryString(values: Record<string, QueryValue>): string {
  const params = new URLSearchParams()

  for (const [key, value] of Object.entries(values)) {
    if (value === null || value === undefined) {
      continue
    }

    const text = String(value).trim()
    if (text === '') {
      continue
    }

    params.append(key, text)
  }

  const query = params.toString()
  return query === '' ? '' : `?${query}`
}
// #endregion
