<template>
  <section>
    <div v-if="error" class="alert alert-danger">{{ error }}</div>

    <div v-if="summary === null" class="text-body-secondary">
      {{ loading ? 'Calcolo dello zainetto fiscale in corso…' : '' }}
    </div>

    <template v-else>
      <div class="row g-3" :class="{ 'opacity-50': loading }">
        <div class="col-12 col-md-6 col-xl-3">
          <div class="card h-100 shadow-sm border-success">
            <div class="card-body">
              <div class="small text-body-secondary">Imposta recuperabile</div>
              <div class="stat-value text-success">{{ FormatCurrency(summary.recoverableTax) }}</div>
              <div class="small text-body-secondary">
                {{ FormatNumber(summary.taxRate * 100) }}% delle minusvalenze disponibili
              </div>
            </div>
          </div>
        </div>

        <div class="col-12 col-md-6 col-xl-3">
          <div class="card h-100 shadow-sm">
            <div class="card-body">
              <div class="small text-body-secondary">Minusvalenze disponibili</div>
              <div class="stat-value">{{ FormatCurrency(summary.availableLosses) }}</div>
              <div class="small text-body-secondary">
                <template v-if="nextExpiry">Prima scadenza: {{ FormatDate(nextExpiry) }}</template>
                <template v-else>Nessuna minusvalenza da recuperare</template>
              </div>
            </div>
          </div>
        </div>

        <div class="col-12 col-md-6 col-xl-3">
          <div class="card h-100 shadow-sm">
            <div class="card-body">
              <div class="small text-body-secondary">Risultato netto realizzato</div>
              <div class="stat-value" :class="GainCssClass(summary.netRealizedGain)">
                {{ FormatCurrency(summary.netRealizedGain) }}
              </div>
              <div class="small text-body-secondary">
                Plus {{ FormatCurrency(summary.totalGains) }} · Minus {{ FormatCurrency(summary.totalLosses) }}
              </div>
            </div>
          </div>
        </div>

        <div class="col-12 col-md-6 col-xl-3">
          <div class="card h-100 shadow-sm">
            <div class="card-body">
              <div class="small text-body-secondary">Minusvalenze già compensate</div>
              <div class="stat-value">{{ FormatCurrency(summary.offsetLosses) }}</div>
              <div class="small" :class="summary.expiredLosses > 0 ? 'text-danger' : 'text-body-secondary'">
                Scadute senza essere usate: {{ FormatCurrency(summary.expiredLosses) }}
              </div>
            </div>
          </div>
        </div>
      </div>

      <div v-if="summary.warnings.length > 0" class="alert alert-warning mt-3 mb-0">
        <strong>{{ summary.warnings.length }} vendite senza acquisto corrispondente</strong>, escluse dal calcolo.
        Probabilmente l'acquisto è precedente all'export: aggiungilo con "Nuovo movimento".
        <ul class="mb-0 mt-1">
          <li v-for="warning in summary.warnings" :key="warning.tradeId">
            {{ warning.name }} ({{ warning.isin }}) · movimento n. {{ warning.tradeId }}
          </li>
        </ul>
      </div>

      <button class="btn btn-link px-0 mt-2" type="button" @click="showDetails = !showDetails">
        {{ showDetails ? 'Nascondi dettagli' : 'Mostra dettagli per anno e minusvalenze' }}
      </button>

      <div v-if="showDetails" class="row g-3">
        <div class="col-12 col-xl-5">
          <div class="card shadow-sm">
            <div class="card-header bg-body fw-semibold">Riepilogo per anno</div>
            <div class="table-responsive">
              <table class="table table-sm mb-0">
                <thead>
                  <tr>
                    <th>Anno</th>
                    <th class="text-end">Plusvalenze</th>
                    <th class="text-end">Minusvalenze</th>
                    <th class="text-end">Netto</th>
                    <th class="text-end">Tassabile</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-if="summary.years.length === 0">
                    <td colspan="5" class="text-center text-body-secondary">Nessuna vendita</td>
                  </tr>
                  <tr v-for="year in summary.years" :key="year.year">
                    <td>{{ year.year }}</td>
                    <td class="text-end">{{ FormatCurrency(year.gains) }}</td>
                    <td class="text-end">{{ FormatCurrency(year.losses) }}</td>
                    <td class="text-end" :class="GainCssClass(year.netGain)">{{ FormatCurrency(year.netGain) }}</td>
                    <td class="text-end">{{ FormatCurrency(year.taxableGains) }}</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>

        <div class="col-12 col-xl-7">
          <div class="card shadow-sm">
            <div class="card-header bg-body fw-semibold">Minusvalenze nello zainetto</div>
            <div class="table-responsive">
              <table class="table table-sm mb-0">
                <thead>
                  <tr>
                    <th>Realizzata</th>
                    <th>Titolo</th>
                    <th class="text-end">Importo</th>
                    <th class="text-end">Usata</th>
                    <th class="text-end">Residua</th>
                    <th>Scadenza</th>
                    <th>Stato</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-if="summary.lossLots.length === 0">
                    <td colspan="7" class="text-center text-body-secondary">Nessuna minusvalenza</td>
                  </tr>
                  <tr v-for="lot in summary.lossLots" :key="lot.tradeId">
                    <td>{{ FormatDate(lot.realizedOn) }}</td>
                    <td>{{ lot.name }}</td>
                    <td class="text-end">{{ FormatCurrency(lot.amount) }}</td>
                    <td class="text-end">{{ FormatCurrency(lot.usedAmount) }}</td>
                    <td class="text-end fw-semibold">{{ FormatCurrency(lot.remainingAmount) }}</td>
                    <td>{{ FormatDate(lot.expiresOn) }}</td>
                    <td><span class="badge" :class="_lotStatus(lot).cssClass">{{ _lotStatus(lot).label }}</span></td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </div>
    </template>
  </section>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
import type { LossLotResponse, TaxBackpackResponse } from '../types/api'
import { FormatCurrency, FormatDate, FormatNumber, GainCssClass } from '../utils/format'

const props = defineProps<{
  summary: TaxBackpackResponse | null
  loading: boolean
  error: string | null
}>()

const showDetails = ref(false)

/** Expiry of the first loss that can still be used. */
const nextExpiry = computed<string | null>(() => {
  const usableLots = (props.summary?.lossLots ?? []).filter((lot) => !lot.isExpired && lot.remainingAmount > 0)
  const expiries = usableLots.map((lot) => lot.expiresOn).sort()
  return expiries[0] ?? null
})

// #region _lotStatus
function _lotStatus(lot: LossLotResponse): { label: string; cssClass: string } {
  if (lot.isExpired && lot.remainingAmount > 0) {
    return { label: 'Scaduta', cssClass: 'text-bg-danger' }
  }

  if (lot.remainingAmount === 0) {
    return { label: 'Usata', cssClass: 'text-bg-secondary' }
  }

  return { label: 'Disponibile', cssClass: 'text-bg-success' }
}
// #endregion
</script>
