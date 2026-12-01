// Formatting helpers. Dates are always shown in Italian time, whatever the browser time zone.

const _locale = 'it-IT'
const _timeZone = 'Europe/Rome'
const _emptyValue = '—'

const _dateTimeFormatter = new Intl.DateTimeFormat(_locale, {
  timeZone: _timeZone,
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
})

// en-CA gives ISO-like ordering; used only to extract the date/time parts.
const _partsFormatter = new Intl.DateTimeFormat('en-CA', {
  timeZone: _timeZone,
  year: 'numeric',
  month: '2-digit',
  day: '2-digit',
  hour: '2-digit',
  minute: '2-digit',
  second: '2-digit',
  hourCycle: 'h23',
})

// #region FormatCurrency
/** Formats an amount with at least 2 decimals; use a higher <maximumFractionDigits> for unit prices. */
export function FormatCurrency(value: number | null | undefined, currency = 'EUR', maximumFractionDigits = 2): string {
  if (value === null || value === undefined) {
    return _emptyValue
  }

  return new Intl.NumberFormat(_locale, {
    style: 'currency',
    currency,
    minimumFractionDigits: 2,
    maximumFractionDigits: Math.max(2, maximumFractionDigits),
    useGrouping: 'always',
  }).format(value)
}
// #endregion

// #region GainCssClass
/** Bootstrap text color for a gain (green) or a loss (red). */
export function GainCssClass(value: number | null | undefined): string {
  if (value === null || value === undefined || value === 0) {
    return ''
  }

  return value > 0 ? 'text-success' : 'text-danger'
}
// #endregion

// #region FormatNumber
export function FormatNumber(value: number | null | undefined, maximumFractionDigits = 6): string {
  if (value === null || value === undefined) {
    return _emptyValue
  }

  return new Intl.NumberFormat(_locale, { maximumFractionDigits, useGrouping: 'always' }).format(value)
}
// #endregion

// #region FormatDateTime
/** Formats an ISO UTC date-time as Italian local time, e.g. "14/01/2025, 12:31". */
export function FormatDateTime(isoUtc: string): string {
  return _dateTimeFormatter.format(new Date(isoUtc))
}
// #endregion

// #region FormatDate
/** Formats a "yyyy-MM-dd" date as "dd/MM/yyyy" (no time zone conversion). */
export function FormatDate(dateOnly: string): string {
  const [year, month, day] = dateOnly.split('-')
  return `${day}/${month}/${year}`
}
// #endregion

// #region ToDateTimeLocalInput
/** Converts an ISO UTC date-time to the "yyyy-MM-ddTHH:mm" value of an input[type=datetime-local], in Italian time. */
export function ToDateTimeLocalInput(isoUtc: string): string {
  const parts = _getItalianParts(new Date(isoUtc))
  return `${parts.year}-${parts.month}-${parts.day}T${parts.hour}:${parts.minute}`
}
// #endregion

// #region FromDateTimeLocalInput
/** Converts an input[type=datetime-local] value, meant as Italian time, to an ISO UTC date-time. */
export function FromDateTimeLocalInput(value: string): string {
  const [datePart = '', timePart = '00:00'] = value.split('T')
  const [year, month, day] = datePart.split('-').map(Number)
  const [hour, minute] = timePart.split(':').map(Number)

  // First guess: treat the Italian time as UTC, then correct by the Italian offset at that instant.
  const wallClockAsUtc = Date.UTC(year ?? 0, (month ?? 1) - 1, day ?? 1, hour ?? 0, minute ?? 0)
  const firstGuess = wallClockAsUtc - _getItalianOffsetMs(new Date(wallClockAsUtc))
  // Second pass handles the days when daylight saving time starts or ends.
  const result = wallClockAsUtc - _getItalianOffsetMs(new Date(firstGuess))

  return new Date(result).toISOString()
}
// #endregion

// #region _getItalianOffsetMs
function _getItalianOffsetMs(instant: Date): number {
  const parts = _getItalianParts(instant)
  const italianWallClockAsUtc = Date.UTC(
    Number(parts.year),
    Number(parts.month) - 1,
    Number(parts.day),
    Number(parts.hour),
    Number(parts.minute),
    Number(parts.second),
  )
  const instantWithoutMilliseconds = Math.floor(instant.getTime() / 1000) * 1000
  return italianWallClockAsUtc - instantWithoutMilliseconds
}
// #endregion

// #region _getItalianParts
function _getItalianParts(instant: Date): Record<'year' | 'month' | 'day' | 'hour' | 'minute' | 'second', string> {
  const parts = _partsFormatter.formatToParts(instant)
  const valueOf = (type: Intl.DateTimeFormatPartTypes): string => parts.find((part) => part.type === type)?.value ?? '00'

  return {
    year: valueOf('year'),
    month: valueOf('month'),
    day: valueOf('day'),
    hour: valueOf('hour'),
    minute: valueOf('minute'),
    second: valueOf('second'),
  }
}
// #endregion
