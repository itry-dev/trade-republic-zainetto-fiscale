<template>
  <span v-if="show !== 'origin'" class="badge me-1" :class="trade.side === 'Buy' ? 'text-bg-primary' : 'text-bg-warning'">
    {{ SideLabels[trade.side] }}
  </span>
  <template v-if="show !== 'side'">
    <span v-if="trade.importBatchId === null" class="badge text-bg-info me-1">Inserito a mano</span>
    <span v-else-if="trade.isManuallyEdited" class="badge text-bg-secondary me-1">Modificato</span>
  </template>
</template>

<script setup lang="ts">
// Side (buy/sell) and origin (manual/edited) badges of a trade, shared by the table and the mobile cards.
import type { TradeResponse } from '../types/api'
import { SideLabels } from '../utils/labels'

withDefaults(
  defineProps<{
    trade: TradeResponse
    /** Which badges to render: the table shows side and origin in different columns. */
    show?: 'all' | 'side' | 'origin'
  }>(),
  { show: 'all' },
)
</script>
