<template>
  <template v-if="trade.side === 'Sell'">
    <span v-if="trade.hasMissingCostBasis" class="badge text-bg-danger" title="La quantità venduta supera quella posseduta: manca un acquisto.">
      Acquisto mancante
    </span>
    <template v-else>
      <span class="fw-semibold" :class="GainCssClass(trade.realizedGain)">
        {{ FormatCurrency(trade.realizedGain, trade.currency) }}
      </span>
      <div v-if="(trade.offsetLoss ?? 0) > 0" class="small text-body-secondary">
        compensata {{ FormatCurrency(trade.offsetLoss, trade.currency) }}
      </div>
    </template>
  </template>
</template>

<script setup lang="ts">
// Realized gain or loss of a sell, shared by the table and the mobile cards. Renders nothing for buys.
import type { TradeResponse } from '../types/api'
import { FormatCurrency, GainCssClass } from '../utils/format'

defineProps<{
  trade: TradeResponse
}>()
</script>
