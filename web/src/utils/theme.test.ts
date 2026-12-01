import { describe, expect, it } from 'vitest'
import { ApplyTheme, DefaultTheme, LoadTheme, SaveTheme, ToggleTheme, type ThemeStorage } from './theme'

function createMemoryStorage(initial: Record<string, string> = {}): ThemeStorage {
  const values: Record<string, string> = { ...initial }
  return {
    getItem: (key: string): string | null => values[key] ?? null,
    setItem: (key: string, value: string): void => {
      values[key] = value
    },
  }
}

const throwingStorage: ThemeStorage = {
  getItem: (): string | null => {
    throw new Error('blocked')
  },
  setItem: (): void => {
    throw new Error('blocked')
  },
}

describe('LoadTheme', () => {
  it('returns the default theme when nothing is saved', () => {
    expect(LoadTheme(createMemoryStorage())).toBe(DefaultTheme)
  })

  it('returns the saved theme', () => {
    expect(LoadTheme(createMemoryStorage({ theme: 'light' }))).toBe('light')
  })

  it('ignores an invalid saved value', () => {
    expect(LoadTheme(createMemoryStorage({ theme: 'purple' }))).toBe(DefaultTheme)
  })

  it('falls back to the default theme when storage throws', () => {
    expect(LoadTheme(throwingStorage)).toBe(DefaultTheme)
  })
})

describe('SaveTheme', () => {
  it('saves a theme that LoadTheme reads back', () => {
    const storage = createMemoryStorage()

    SaveTheme(storage, 'light')

    expect(LoadTheme(storage)).toBe('light')
  })

  it('does not throw when storage throws', () => {
    expect(() => SaveTheme(throwingStorage, 'light')).not.toThrow()
  })
})

describe('ApplyTheme', () => {
  it('sets the Bootstrap theme attribute', () => {
    const attributes: Record<string, string> = {}
    const target = {
      setAttribute: (name: string, value: string): void => {
        attributes[name] = value
      },
    }

    ApplyTheme(target, 'light')

    expect(attributes['data-bs-theme']).toBe('light')
  })
})

describe('ToggleTheme', () => {
  it('switches between dark and light', () => {
    expect(ToggleTheme('dark')).toBe('light')
    expect(ToggleTheme('light')).toBe('dark')
  })
})
