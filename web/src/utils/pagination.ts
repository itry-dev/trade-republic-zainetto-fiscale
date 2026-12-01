// #region GetPageCount
export function GetPageCount(totalCount: number, pageSize: number): number {
  return Math.max(1, Math.ceil(totalCount / pageSize))
}
// #endregion

// #region GetVisiblePages
/** Page numbers to show in the pagination bar: a window of <windowSize> pages around the current one. */
export function GetVisiblePages(currentPage: number, pageCount: number, windowSize = 5): number[] {
  const halfWindow = Math.floor(windowSize / 2)
  let firstPage = Math.max(1, currentPage - halfWindow)
  const lastPage = Math.min(pageCount, firstPage + windowSize - 1)

  // Near the end the window is shifted back, so it always shows <windowSize> pages when possible.
  firstPage = Math.max(1, lastPage - windowSize + 1)

  const pages: number[] = []
  for (let page = firstPage; page <= lastPage; page++) {
    pages.push(page)
  }

  return pages
}
// #endregion

// #region GetRangeText
/** E.g. "1–50 di 121". */
export function GetRangeText(page: number, pageSize: number, totalCount: number): string {
  if (totalCount === 0) {
    return '0 di 0'
  }

  const first = (page - 1) * pageSize + 1
  const last = Math.min(page * pageSize, totalCount)
  return `${first}–${last} di ${totalCount}`
}
// #endregion
