import { describe, expect, it } from 'vitest'
import { GetPageCount, GetRangeText, GetVisiblePages } from './pagination'

describe('GetPageCount', () => {
  it('rounds up and is at least one', () => {
    expect(GetPageCount(121, 50)).toBe(3)
    expect(GetPageCount(0, 50)).toBe(1)
  })
})

describe('GetVisiblePages', () => {
  it('centers the window on the current page', () => {
    expect(GetVisiblePages(5, 10)).toEqual([3, 4, 5, 6, 7])
  })

  it('stays inside the bounds', () => {
    expect(GetVisiblePages(1, 10)).toEqual([1, 2, 3, 4, 5])
    expect(GetVisiblePages(10, 10)).toEqual([6, 7, 8, 9, 10])
    expect(GetVisiblePages(2, 3)).toEqual([1, 2, 3])
  })
})

describe('GetRangeText', () => {
  it('describes the rows shown', () => {
    expect(GetRangeText(3, 50, 121)).toBe('101–121 di 121')
    expect(GetRangeText(1, 50, 0)).toBe('0 di 0')
  })
})
