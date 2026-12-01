export interface DebouncedFunction {
  (): void
  Cancel: () => void
}

// #region Debounce
/** Returns a function that runs <action> only after <delayMs> without new calls. */
export function Debounce(action: () => void, delayMs: number): DebouncedFunction {
  let timer: ReturnType<typeof setTimeout> | undefined

  const debounced = (): void => {
    clearTimeout(timer)
    timer = setTimeout(action, delayMs)
  }

  debounced.Cancel = (): void => {
    clearTimeout(timer)
  }

  return debounced
}
// #endregion
