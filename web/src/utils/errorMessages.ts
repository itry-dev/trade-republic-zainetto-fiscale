// The backend always answers in English: messages are translated here.
// Unknown messages are shown as they are.

interface MessagePattern {
  pattern: RegExp
  translate: (match: RegExpMatchArray) => string
}

const _exactMessages: Record<string, string> = {
  'Validation failed': 'Alcuni dati non sono validi.',
  'One or more validation errors occurred.': 'Alcuni dati non sono validi.',
  'Invalid file': 'File non valido.',
  'Not found': 'Elemento non trovato.',
  Conflict: 'Operazione non consentita.',
  'The file is empty.': 'Il file è vuoto.',
  'The uploaded file is empty.': 'Il file caricato è vuoto.',
  'Execution date is required.': 'La data di esecuzione è obbligatoria.',
  'Platform is not valid.': 'Piattaforma non valida.',
  'Side must be Buy or Sell.': 'Scegli Acquisto o Vendita.',
  'Asset class is not valid.': 'Tipo di strumento non valido.',
  'Gain income type is not valid.': 'Classificazione fiscale non valida.',
  'ISIN must be 12 characters: 2 letters, 9 letters or digits, 1 digit.':
    "L'ISIN deve avere 12 caratteri: 2 lettere, 9 lettere o cifre, 1 cifra.",
  'Name is required.': 'Il nome è obbligatorio.',
  'Currency must be a 3-letter ISO code.': 'La valuta deve essere un codice ISO di 3 lettere (es. EUR).',
  'Quantity must be greater than zero.': 'La quantità deve essere maggiore di zero.',
  'Price must not be negative.': 'Il prezzo non può essere negativo.',
  'Amount must not be negative.': 'Il controvalore non può essere negativo.',
  'Page must be greater than zero.': 'La pagina deve essere maggiore di zero.',
  'End date must not be before start date.': 'La data finale non può precedere quella iniziale.',
  "Field 'shares' must not be zero.": "Il campo 'shares' non può essere zero.",
}

const _patterns: MessagePattern[] = [
  {
    pattern: /^The file is not a valid (.+) export\. Missing columns: (.+)\.$/,
    translate: (match) => `Il file non è un export valido di ${match[1]}. Colonne mancanti: ${match[2]}.`,
  },
  {
    pattern: /^No importer is available for platform '(.+)'\.$/,
    translate: (match) => `Nessun importatore disponibile per la piattaforma '${match[1]}'.`,
  },
  {
    pattern: /^Field '(.+)' is required\.$/,
    translate: (match) => `Il campo '${match[1]}' è obbligatorio.`,
  },
  {
    pattern: /^Field '(.+)' contains an invalid number: '(.*)'\.$/,
    translate: (match) => `Il campo '${match[1]}' contiene un numero non valido: '${match[2]}'.`,
  },
  {
    pattern: /^Field '(.+)' contains an invalid date: '(.*)'\.$/,
    translate: (match) => `Il campo '${match[1]}' contiene una data non valida: '${match[2]}'.`,
  },
  {
    pattern: /^(Name|Description) must be at most (\d+) characters\.$/,
    translate: (match) => `${match[1] === 'Name' ? 'Il nome' : 'La descrizione'} può avere al massimo ${match[2]} caratteri.`,
  },
  {
    pattern: /^Page size must be between (\d+) and (\d+)\.$/,
    translate: (match) => `Le righe per pagina devono essere tra ${match[1]} e ${match[2]}.`,
  },
  {
    pattern: /^(\w+) with id (\d+) was not found\.$/,
    translate: (match) => `Elemento ${match[2]} non trovato.`,
  },
  {
    pattern: /^(\w+) with id (\d+) cannot be deleted\.$/,
    translate: (match) => `L'elemento ${match[2]} non può essere eliminato.`,
  },
  {
    // ASP.NET Core model binding messages.
    pattern: /^The (.+) field is required\.$/,
    translate: () => 'Campo obbligatorio.',
  },
  {
    pattern: /^The JSON value could not be converted/,
    translate: () => 'Valore non valido.',
  },
]

// #region TranslateMessage
export function TranslateMessage(message: string): string {
  const exactTranslation = _exactMessages[message]
  if (exactTranslation !== undefined) {
    return exactTranslation
  }

  for (const { pattern, translate } of _patterns) {
    const match = message.match(pattern)
    if (match !== null) {
      return translate(match)
    }
  }

  return message
}
// #endregion
