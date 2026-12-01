import { describe, expect, it } from 'vitest'
import { TranslateMessage } from './errorMessages'

describe('TranslateMessage', () => {
  it('translates exact messages', () => {
    expect(TranslateMessage('Quantity must be greater than zero.')).toBe('La quantità deve essere maggiore di zero.')
  })

  it('translates messages with parameters', () => {
    expect(TranslateMessage("Field 'shares' contains an invalid number: 'abc'.")).toBe(
      "Il campo 'shares' contiene un numero non valido: 'abc'.",
    )
  })

  it('translates the invalid export message', () => {
    expect(TranslateMessage('The file is not a valid Trade Republic export. Missing columns: name, symbol.')).toBe(
      'Il file non è un export valido di Trade Republic. Colonne mancanti: name, symbol.',
    )
  })

  it('returns unknown messages unchanged', () => {
    expect(TranslateMessage('Something unexpected')).toBe('Something unexpected')
  })
})
