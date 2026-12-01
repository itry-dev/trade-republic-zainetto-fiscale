import { describe, expect, it } from 'vitest'
import { BuildQueryString } from './query'

describe('BuildQueryString', () => {
  it('skips empty values', () => {
    const result = BuildQueryString({ search: '  ', side: 'Buy', isin: undefined, platform: null, page: 2 })

    expect(result).toBe('?side=Buy&page=2')
  })

  it('returns an empty string when there is nothing to send', () => {
    expect(BuildQueryString({ search: '' })).toBe('')
  })

  it('encodes special characters', () => {
    expect(BuildQueryString({ search: 'A&B' })).toBe('?search=A%26B')
  })
})
