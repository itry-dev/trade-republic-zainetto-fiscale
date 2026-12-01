<template>
  <!-- Large screens: full table. -->
  <div class="table-responsive d-none d-lg-block">
    <table class="table table-hover align-middle mb-0">
      <thead>
        <tr>
          <th>Data</th>
          <th>Tipo</th>
          <th>Titolo</th>
          <th class="text-end">Quantità</th>
          <th class="text-end">Prezzo</th>
          <th class="text-end">Controvalore</th>
          <th class="text-end">Commissioni</th>
          <th class="text-end">Imposte</th>
          <th class="text-end">Plus / minus</th>
          <th class="text-end"><span class="visually-hidden">Azioni</span></th>
        </tr>
      </thead>
      <tbody>
        <tr v-if="trades.length === 0">
          <td colspan="10" class="text-center text-body-secondary py-4">{{ emptyText }}</td>
        </tr>

        <tr v-for="trade in trades" :key="trade.id" :class="{ 'opacity-50': loading }">
          <td class="text-nowrap">
            {{ FormatDateTime(trade.executedAtUtc) }}
            <div class="small text-body-secondary">{{ platformNames[trade.platform] ?? trade.platform }}</div>
          </td>
          <td><TradeBadges :trade="trade" show="side" /></td>
          <td>
            <div class="fw-semibold">{{ trade.name }}</div>
            <div class="small text-body-secondary">
              {{ trade.isin }} · {{ AssetClassLabels[trade.assetClass] }}
              <span v-if="trade.gainIncomeType === 'CapitalIncome'"> · redditi di capitale</span>
            </div>
            <TradeBadges :trade="trade" show="origin" />
          </td>
          <td class="text-end">{{ FormatNumber(trade.quantity) }}</td>
          <td class="text-end">{{ FormatCurrency(trade.price, trade.currency, 4) }}</td>
          <td class="text-end">{{ FormatCurrency(trade.amount, trade.currency) }}</td>
          <td class="text-end">{{ FormatCurrency(trade.fee, trade.currency) }}</td>
          <td class="text-end">{{ FormatCurrency(trade.tax, trade.currency) }}</td>
          <td class="text-end text-nowrap"><TradeGain :trade="trade" /></td>
          <td class="text-end text-nowrap">
            <div class="btn-group btn-group-sm">
              <button class="btn btn-outline-primary" type="button" @click="emit('edit', trade)">Modifica</button>
              <button class="btn btn-outline-danger" type="button" @click="emit('delete', trade)">Elimina</button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

  <!-- Small screens: one card per trade, no horizontal scrolling. -->
  <ul class="list-group list-group-flush d-lg-none">
    <li v-if="trades.length === 0" class="list-group-item text-center text-body-secondary py-4">{{ emptyText }}</li>

    <li v-for="trade in trades" :key="trade.id" class="list-group-item py-3" :class="{ 'opacity-50': loading }">
      <div class="d-flex justify-content-between align-items-start gap-2">
        <div class="fw-semibold text-break">{{ trade.name }}</div>
        <div class="text-end text-nowrap"><TradeGain :trade="trade" /></div>
      </div>

      <div class="small text-body-secondary">
        {{ FormatDateTime(trade.executedAtUtc) }} · {{ platformNames[trade.platform] ?? trade.platform }}
      </div>
      <div class="small text-body-secondary text-break">
        {{ trade.isin }} · {{ AssetClassLabels[trade.assetClass] }}
        <span v-if="trade.gainIncomeType === 'CapitalIncome'"> · redditi di capitale</span>
      </div>

      <div class="my-2"><TradeBadges :trade="trade" /></div>

      <dl class="row small mb-2 g-0">
        <dt class="col-5 fw-normal text-body-secondary">Quantità × prezzo</dt>
        <dd class="col-7 text-end mb-1">
          {{ FormatNumber(trade.quantity) }} × {{ FormatCurrency(trade.price, trade.currency, 4) }}
        </dd>
        <dt class="col-5 fw-normal text-body-secondary">Controvalore</dt>
        <dd class="col-7 text-end mb-1">{{ FormatCurrency(trade.amount, trade.currency) }}</dd>
        <dt class="col-5 fw-normal text-body-secondary">Commissioni</dt>
        <dd class="col-7 text-end mb-1">{{ FormatCurrency(trade.fee, trade.currency) }}</dd>
        <dt class="col-5 fw-normal text-body-secondary">Imposte</dt>
        <dd class="col-7 text-end mb-0">{{ FormatCurrency(trade.tax, trade.currency) }}</dd>
      </dl>

      <div class="d-flex gap-2">
        <button class="btn btn-sm btn-outline-primary flex-fill" type="button" @click="emit('edit', trade)">Modifica</button>
        <button class="btn btn-sm btn-outline-danger flex-fill" type="button" @click="emit('delete', trade)">Elimina</button>
      </div>
    </li>
  </ul>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { TradeResponse } from '../types/api'
import { FormatCurrency, FormatDateTime, FormatNumber } from '../utils/format'
import { AssetClassLabels } from '../utils/labels'
import TradeBadges from './TradeBadges.vue'
import TradeGain from './TradeGain.vue'

const props = defineProps<{
  trades: TradeResponse[]
  loading: boolean
  /** Display name per platform code. */
  platformNames: Record<string, string>
}>()

const emit = defineEmits<{
  edit: [trade: TradeResponse]
  delete: [trade: TradeResponse]
}>()

const emptyText = computed(() => (props.loading ? 'Caricamento…' : 'Nessun movimento trovato.'))
</script>
