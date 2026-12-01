<template>
  <div class="card shadow-sm">
    <div class="card-body">
      <div class="row g-2 align-items-end">
        <div class="col-12 col-lg-4">
          <label class="form-label small text-body-secondary" for="filter-search">Ricerca libera</label>
          <input
            id="filter-search"
            v-model="filters.search"
            class="form-control"
            type="search"
            placeholder="Nome, ISIN, descrizione…"
          />
        </div>

        <div class="col-6 col-md-4 col-lg-2">
          <label class="form-label small text-body-secondary" for="filter-instrument">Titolo</label>
          <select id="filter-instrument" v-model="filters.isin" class="form-select">
            <option value="">Tutti</option>
            <option v-for="instrument in instruments" :key="instrument.isin" :value="instrument.isin">
              {{ instrument.name }} ({{ instrument.isin }})
            </option>
          </select>
        </div>

        <div class="col-6 col-md-4 col-lg-2">
          <label class="form-label small text-body-secondary" for="filter-platform">Piattaforma</label>
          <select id="filter-platform" v-model="filters.platform" class="form-select">
            <option value="">Tutte</option>
            <option v-for="platform in platforms" :key="platform.platform" :value="platform.platform">
              {{ platform.displayName }}
            </option>
          </select>
        </div>

        <div class="col-6 col-md-4 col-lg-2">
          <label class="form-label small text-body-secondary" for="filter-side">Tipo</label>
          <select id="filter-side" v-model="filters.side" class="form-select">
            <option value="">Acquisti e vendite</option>
            <option v-for="option in sideOptions" :key="option.value" :value="option.value">{{ option.label }}</option>
          </select>
        </div>

        <div class="col-6 col-md-4 col-lg-2">
          <label class="form-label small text-body-secondary" for="filter-asset-class">Strumento</label>
          <select id="filter-asset-class" v-model="filters.assetClass" class="form-select">
            <option value="">Tutti</option>
            <option v-for="option in assetClassOptions" :key="option.value" :value="option.value">
              {{ option.label }}
            </option>
          </select>
        </div>

        <div class="col-6 col-md-4 col-lg-3">
          <label class="form-label small text-body-secondary" for="filter-income-type">Classificazione fiscale</label>
          <select id="filter-income-type" v-model="filters.gainIncomeType" class="form-select">
            <option value="">Tutte</option>
            <option v-for="option in gainIncomeTypeOptions" :key="option.value" :value="option.value">
              {{ option.label }}
            </option>
          </select>
        </div>

        <div class="col-6 col-md-4 col-lg-2">
          <label class="form-label small text-body-secondary" for="filter-from">Dal</label>
          <input id="filter-from" v-model="filters.from" class="form-control" type="date" />
        </div>

        <div class="col-6 col-md-4 col-lg-2">
          <label class="form-label small text-body-secondary" for="filter-to">Al</label>
          <input id="filter-to" v-model="filters.to" class="form-control" type="date" />
        </div>

        <div class="col-12 col-md-4 col-lg-2">
          <button class="btn btn-outline-secondary w-100" type="button" :disabled="!hasActiveFilters" @click="_reset">
            Azzera filtri
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { InstrumentResponse, PlatformResponse } from '../types/api'
import { AssetClassLabels, GainIncomeTypeLabels, SideLabels, ToOptions } from '../utils/labels'
import { CreateEmptyFilters, HasActiveFilters, type TradeFilterValues } from '../utils/tradeFilters'

defineProps<{
  platforms: PlatformResponse[]
  instruments: InstrumentResponse[]
}>()

// The inputs edit the fields of the parent's object directly; the parent watches it deeply.
const filters = defineModel<TradeFilterValues>({ required: true })

const sideOptions = ToOptions(SideLabels)
const assetClassOptions = ToOptions(AssetClassLabels)
const gainIncomeTypeOptions = ToOptions(GainIncomeTypeLabels)

const hasActiveFilters = computed(() => HasActiveFilters(filters.value))

// #region _reset
function _reset(): void {
  filters.value = CreateEmptyFilters()
}
// #endregion
</script>
