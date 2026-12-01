import { afterEach, describe, expect, it, vi } from 'vitest'
import { Debounce } from './debounce'

afterEach(() => {
  vi.useRealTimers()
})

describe('Debounce', () => {
  it('runs once after the last call', () => {
    vi.useFakeTimers()
    const action = vi.fn()
    const debounced = Debounce(action, 300)

    debounced()
    vi.advanceTimersByTime(200)
    debounced()
    vi.advanceTimersByTime(299)
    expect(action).not.toHaveBeenCalled()

    vi.advanceTimersByTime(1)
    expect(action).toHaveBeenCalledTimes(1)
  })

  it('can be cancelled', () => {
    vi.useFakeTimers()
    const action = vi.fn()
    const debounced = Debounce(action, 300)

    debounced()
    debounced.Cancel()
    vi.advanceTimersByTime(500)

    expect(action).not.toHaveBeenCalled()
  })
})
