export type Theme = 'light' | 'dark'

/** Theme used when the user has never chosen one. */
export const DefaultTheme: Theme = 'dark'

const _storageKey = 'theme'

/** Minimal subset of Storage, so tests can pass a fake one. */
export interface ThemeStorage {
  getItem(key: string): string | null
  setItem(key: string, value: string): void
}

/** Minimal subset of HTMLElement, so tests can pass a fake one. */
export interface ThemeTarget {
  setAttribute(name: string, value: string): void
}

// #region GetBrowserStorage
/** Returns the browser's localStorage, or a no-op storage when even accessing it throws. */
export function GetBrowserStorage(): ThemeStorage {
  try {
    return window.localStorage
  } catch {
    return { getItem: (): string | null => null, setItem: (): void => {} }
  }
}
// #endregion

// #region LoadTheme
/** Reads the saved theme; falls back to the default when missing, invalid or storage is unavailable. */
export function LoadTheme(storage: ThemeStorage): Theme {
  let stored: string | null = null
  try {
    stored = storage.getItem(_storageKey)
  } catch {
    // Storage can throw (private mode, blocked site data): the default theme is fine.
  }

  if (stored === 'light' || stored === 'dark') {
    return stored
  }
  return DefaultTheme
}
// #endregion

// #region SaveTheme
/** Saves the theme; ignores storage errors because the choice is only a convenience. */
export function SaveTheme(storage: ThemeStorage, theme: Theme): void {
  try {
    storage.setItem(_storageKey, theme)
  } catch {
    // Not persisted: the theme still applies for this visit.
  }
}
// #endregion

// #region ApplyTheme
/** Applies the theme through Bootstrap's data-bs-theme attribute. */
export function ApplyTheme(target: ThemeTarget, theme: Theme): void {
  target.setAttribute('data-bs-theme', theme)
}
// #endregion

// #region ToggleTheme
export function ToggleTheme(theme: Theme): Theme {
  return theme === 'dark' ? 'light' : 'dark'
}
// #endregion
