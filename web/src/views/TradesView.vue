<template>
  <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
    <h1 class="h3 mb-0">Movimenti di compravendita</h1>
    <button class="btn btn-primary" type="button" @click="_openCreate">+ Nuovo movimento</button>
  </div>

  <TaxBackpackSummary class="mb-4" :summary="summary" :loading="isSummaryLoading" :error="summaryError" />

  <TradeFilters v-model="filters" class="mb-3" :platforms="platforms" :instruments="instruments" />

  <div v-if="tradesError" class="alert alert-danger">{{ tradesError }}</div>

  <div class="card shadow-sm">
    <TradesTable
      :trades="trades"
      :loading="isTradesLoading"
      :platform-names="platformNames"
      @edit="_openEdit"
      @delete="_askDelete"
    />
    <div class="card-footer bg-body">
      <PaginationBar v-model:page="page" :page-size="pageSize" :total-count="totalCount" />
    </div>
  </div>

  <TradeEditModal
    v-if="isEditorOpen"
    :trade="editingTrade"
    :platforms="platforms"
    @saved="_onTradeSavedAsync"
    @close="_closeEditor"
  />

  <ConfirmModal
    v-if="tradeToDelete !== null"
    title="Eliminare il movimento?"
    confirm-label="Elimina"
    confirm-variant="danger"
    :is-busy="isDeleting"
    :error="deleteError"
    @confirm="_deleteTradeAsync"
    @cancel="_closeDeleteConfirm"
  >
    <p>
      Stai per eliminare <strong>{{ tradeToDelete.name }}</strong> del {{ FormatDateTime(tradeToDelete.executedAtUtc) }}.
    </p>
    <p class="text-body-secondary small mb-0">Se il file viene reimportato, il movimento verrà creato di nuovo.</p>
  </ConfirmModal>
</template>

<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref, watch } from 'vue'
import { GetErrorMessage } from '../api/http'
import { GetPlatforms } from '../api/importsApi'
import { GetTaxBackpack } from '../api/taxBackpackApi'
import { DeleteTrade, GetInstruments, QueryTrades } from '../api/tradesApi'
import ConfirmModal from '../components/ConfirmModal.vue'
import PaginationBar from '../components/PaginationBar.vue'
import TaxBackpackSummary from '../components/TaxBackpackSummary.vue'
import TradeEditModal from '../components/TradeEditModal.vue'
import TradeFilters from '../components/TradeFilters.vue'
import TradesTable from '../components/TradesTable.vue'
import type { InstrumentResponse, PlatformResponse, TaxBackpackResponse, TradeResponse } from '../types/api'
import { Debounce } from '../utils/debounce'
import { FormatDateTime } from '../utils/format'
import { GetPageCount } from '../utils/pagination'
import { CreateEmptyFilters, ToTradeQuery, type TradeFilterValues } from '../utils/tradeFilters'

const pageSize = 50
const filterDelayMs = 300

const filters = ref<TradeFilterValues>(CreateEmptyFilters())
const page = ref(1)

const trades = ref<TradeResponse[]>([])
const totalCount = ref(0)
const isTradesLoading = ref(false)
const tradesError = ref<string | null>(null)

const summary = ref<TaxBackpackResponse | null>(null)
const isSummaryLoading = ref(false)
const summaryError = ref<string | null>(null)

const platforms = ref<PlatformResponse[]>([])
const instruments = ref<InstrumentResponse[]>([])

const isEditorOpen = ref(false)
const editingTrade = ref<TradeResponse | null>(null)

const tradeToDelete = ref<TradeResponse | null>(null)
const isDeleting = ref(false)
const deleteError = ref<string | null>(null)

// Identifies the latest list request, so slower older responses do not overwrite newer ones.
let latestTradesRequestId = 0

const platformNames = computed<Record<string, string>>(() =>
  Object.fromEntries(platforms.value.map((platform) => [platform.platform, platform.displayName])),
)

// Any filter change restarts from page 1; typing in the search box is debounced.
const _reloadAfterFilterChange = Debounce(() => {
  if (page.value !== 1) {
    page.value = 1 // the page watcher reloads the list
    return
  }
  void _loadTradesAsync()
}, filterDelayMs)

watch(filters, _reloadAfterFilterChange, { deep: true })
watch(page, () => void _loadTradesAsync())
// The tax backpack follows only the platform filter: the other filters do not change it.
watch(() => filters.value.platform, () => void _loadSummaryAsync())

onMounted(() => {
  void _loadLookupsAsync()
  void _loadTradesAsync()
  void _loadSummaryAsync()
})

onUnmounted(() => {
  _reloadAfterFilterChange.Cancel()
})

// #region _loadTradesAsync
async function _loadTradesAsync(): Promise<void> {
  const requestId = ++latestTradesRequestId
  isTradesLoading.value = true
  tradesError.value = null

  try {
    const response = await QueryTrades(ToTradeQuery(filters.value, page.value, pageSize))
    if (requestId !== latestTradesRequestId) {
      return
    }

    // After a deletion the current page may no longer exist: move to the last one.
    const pageCount = GetPageCount(response.totalCount, pageSize)
    if (page.value > pageCount) {
      page.value = pageCount
      return
    }

    trades.value = response.items
    totalCount.value = response.totalCount
  } catch (error) {
    if (requestId === latestTradesRequestId) {
      tradesError.value = GetErrorMessage(error)
    }
  } finally {
    if (requestId === latestTradesRequestId) {
      isTradesLoading.value = false
    }
  }
}
// #endregion

// #region _loadSummaryAsync
async function _loadSummaryAsync(): Promise<void> {
  isSummaryLoading.value = true
  summaryError.value = null

  try {
    const platform = filters.value.platform === '' ? undefined : filters.value.platform
    summary.value = await GetTaxBackpack(platform)
  } catch (error) {
    summaryError.value = GetErrorMessage(error)
  } finally {
    isSummaryLoading.value = false
  }
}
// #endregion

// #region _loadLookupsAsync
async function _loadLookupsAsync(): Promise<void> {
  try {
    const [loadedPlatforms, loadedInstruments] = await Promise.all([GetPlatforms(), GetInstruments()])
    platforms.value = loadedPlatforms
    instruments.value = loadedInstruments
  } catch (error) {
    tradesError.value = GetErrorMessage(error)
  }
}
// #endregion

// #region _reloadAllAsync
/** Reloads everything that may change after a trade is saved or deleted. */
async function _reloadAllAsync(): Promise<void> {
  await Promise.all([_loadTradesAsync(), _loadSummaryAsync(), _loadLookupsAsync()])
}
// #endregion

// #region _openCreate
function _openCreate(): void {
  editingTrade.value = null
  isEditorOpen.value = true
}
// #endregion

// #region _openEdit
function _openEdit(trade: TradeResponse): void {
  editingTrade.value = trade
  isEditorOpen.value = true
}
// #endregion

// #region _closeEditor
function _closeEditor(): void {
  isEditorOpen.value = false
  editingTrade.value = null
}
// #endregion

// #region _onTradeSavedAsync
async function _onTradeSavedAsync(): Promise<void> {
  _closeEditor()
  await _reloadAllAsync()
}
// #endregion

// #region _askDelete
function _askDelete(trade: TradeResponse): void {
  deleteError.value = null
  tradeToDelete.value = trade
}
// #endregion

// #region _closeDeleteConfirm
function _closeDeleteConfirm(): void {
  tradeToDelete.value = null
  deleteError.value = null
}
// #endregion

// #region _deleteTradeAsync
async function _deleteTradeAsync(): Promise<void> {
  if (tradeToDelete.value === null) {
    return
  }

  isDeleting.value = true
  deleteError.value = null

  try {
    await DeleteTrade(tradeToDelete.value.id)
  } catch (error) {
    // The modal stays open and shows the error, so the user can retry or cancel.
    deleteError.value = GetErrorMessage(error)
    return
  } finally {
    isDeleting.value = false
  }

  _closeDeleteConfirm()
  await _reloadAllAsync()
}
// #endregion
</script>
