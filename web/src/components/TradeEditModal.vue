<template>
  <div class="modal d-block" tabindex="-1" role="dialog" aria-modal="true" aria-labelledby="trade-modal-title">
    <div class="modal-dialog modal-lg modal-dialog-scrollable modal-fullscreen-sm-down">
      <form class="modal-content" novalidate @submit.prevent="_saveAsync">
        <div class="modal-header">
          <h2 id="trade-modal-title" class="modal-title h5">{{ title }}</h2>
          <button class="btn-close" type="button" aria-label="Chiudi" @click="emit('close')"></button>
        </div>

        <div class="modal-body">
          <div v-if="generalError" class="alert alert-danger">{{ generalError }}</div>
          <div v-if="trade !== null && trade.importBatchId !== null" class="alert alert-info small">
            Movimento importato (id esterno {{ trade.externalId }}). Dopo il salvataggio risulterà modificato a mano.
          </div>

          <div class="row g-3">
            <FormField class="col-md-4" label="Piattaforma" input-id="trade-platform" :error="_errorFor('platform')">
              <select id="trade-platform" v-model="form.platform" class="form-select" :class="{ 'is-invalid': _errorFor('platform') }">
                <option v-for="platform in platforms" :key="platform.platform" :value="platform.platform">
                  {{ platform.displayName }}
                </option>
              </select>
            </FormField>

            <FormField class="col-md-4" label="Data e ora (ora italiana)" input-id="trade-executed-at" :error="_errorFor('executedAtUtc')">
              <input
                id="trade-executed-at"
                v-model="executedAtLocal"
                class="form-control"
                :class="{ 'is-invalid': _errorFor('executedAtUtc') }"
                type="datetime-local"
              />
            </FormField>

            <FormField class="col-md-4" label="Tipo" input-id="trade-side" :error="_errorFor('side')">
              <select id="trade-side" v-model="form.side" class="form-select" :class="{ 'is-invalid': _errorFor('side') }">
                <option v-for="option in sideOptions" :key="option.value" :value="option.value">{{ option.label }}</option>
              </select>
            </FormField>

            <FormField class="col-md-4" label="ISIN" input-id="trade-isin" :error="_errorFor('isin')">
              <input
                id="trade-isin"
                v-model="form.isin"
                class="form-control text-uppercase"
                :class="{ 'is-invalid': _errorFor('isin') }"
                maxlength="12"
              />
            </FormField>

            <FormField class="col-md-8" label="Nome" input-id="trade-name" :error="_errorFor('name')">
              <input id="trade-name" v-model="form.name" class="form-control" :class="{ 'is-invalid': _errorFor('name') }" maxlength="200" />
            </FormField>

            <FormField class="col-md-6" label="Strumento" input-id="trade-asset-class" :error="_errorFor('assetClass')">
              <select
                id="trade-asset-class"
                v-model="form.assetClass"
                class="form-select"
                :class="{ 'is-invalid': _errorFor('assetClass') }"
              >
                <option v-for="option in assetClassOptions" :key="option.value" :value="option.value">{{ option.label }}</option>
              </select>
            </FormField>

            <FormField
              class="col-md-6"
              label="Classificazione fiscale della plusvalenza"
              input-id="trade-income-type"
              :error="_errorFor('gainIncomeType')"
              help="ETF: redditi di capitale (non compensano lo zainetto). Azioni, ETC, ETN: redditi diversi."
            >
              <select
                id="trade-income-type"
                v-model="form.gainIncomeType"
                class="form-select"
                :class="{ 'is-invalid': _errorFor('gainIncomeType') }"
              >
                <option v-for="option in gainIncomeTypeOptions" :key="option.value" :value="option.value">
                  {{ option.label }}
                </option>
              </select>
            </FormField>

            <FormField class="col-md-4" label="Quantità" input-id="trade-quantity" :error="_errorFor('quantity')">
              <input
                id="trade-quantity"
                v-model.number="form.quantity"
                class="form-control"
                :class="{ 'is-invalid': _errorFor('quantity') }"
                type="number"
                step="any"
                min="0"
              />
            </FormField>

            <FormField class="col-md-4" label="Prezzo unitario" input-id="trade-price" :error="_errorFor('price')">
              <input
                id="trade-price"
                v-model.number="form.price"
                class="form-control"
                :class="{ 'is-invalid': _errorFor('price') }"
                type="number"
                step="any"
                min="0"
              />
            </FormField>

            <FormField
              class="col-md-4"
              label="Controvalore"
              input-id="trade-amount"
              :error="_errorFor('amount')"
              help="Quantità × prezzo, senza commissioni e imposte."
            >
              <div class="input-group" :class="{ 'has-validation': _errorFor('amount') }">
                <input
                  id="trade-amount"
                  v-model.number="form.amount"
                  class="form-control"
                  :class="{ 'is-invalid': _errorFor('amount') }"
                  type="number"
                  step="any"
                  min="0"
                />
                <button class="btn btn-outline-secondary" type="button" @click="_calculateAmount">Calcola</button>
              </div>
            </FormField>

            <FormField class="col-md-4" label="Commissioni" input-id="trade-fee" :error="_errorFor('fee')" help="Negative se rimborsate.">
              <input id="trade-fee" v-model.number="form.fee" class="form-control" :class="{ 'is-invalid': _errorFor('fee') }" type="number" step="any" />
            </FormField>

            <FormField
              class="col-md-4"
              label="Imposte trattenute"
              input-id="trade-tax"
              :error="_errorFor('tax')"
              help="Tobin tax sugli acquisti, 26% sulle vendite. Negative se rimborsate."
            >
              <input id="trade-tax" v-model.number="form.tax" class="form-control" :class="{ 'is-invalid': _errorFor('tax') }" type="number" step="any" />
            </FormField>

            <FormField class="col-md-4" label="Valuta" input-id="trade-currency" :error="_errorFor('currency')">
              <input
                id="trade-currency"
                v-model="form.currency"
                class="form-control text-uppercase"
                :class="{ 'is-invalid': _errorFor('currency') }"
                maxlength="3"
              />
            </FormField>

            <FormField class="col-12" label="Descrizione" input-id="trade-description" :error="_errorFor('description')">
              <textarea
                id="trade-description"
                v-model="form.description"
                class="form-control"
                :class="{ 'is-invalid': _errorFor('description') }"
                rows="2"
                maxlength="500"
              ></textarea>
            </FormField>
          </div>
        </div>

        <div class="modal-footer">
          <button class="btn btn-outline-secondary" type="button" :disabled="isSaving" @click="emit('close')">Annulla</button>
          <button class="btn btn-primary" type="submit" :disabled="isSaving">
            {{ isSaving ? 'Salvataggio…' : 'Salva' }}
          </button>
        </div>
      </form>
    </div>
  </div>
  <div class="modal-backdrop show"></div>
</template>

<script setup lang="ts">
import { computed, reactive, ref } from 'vue'
import { ApiError, GetErrorMessage } from '../api/http'
import { UseModalBehavior } from '../composables/modalBehavior'
import { CreateTrade, UpdateTrade } from '../api/tradesApi'
import type { PlatformResponse, TradeRequest, TradeResponse } from '../types/api'
import { FromDateTimeLocalInput, ToDateTimeLocalInput } from '../utils/format'
import { AssetClassLabels, GainIncomeTypeLabels, SideLabels, ToOptions } from '../utils/labels'
import { CalculateAmount, CreateEmptyTradeRequest, TradeToRequest } from '../utils/tradeForm'
import FormField from './FormField.vue'

const props = defineProps<{
  /** Trade to edit; null to create a new one. */
  trade: TradeResponse | null
  platforms: PlatformResponse[]
}>()

const emit = defineEmits<{
  saved: [trade: TradeResponse]
  close: []
}>()

const defaultPlatform = props.platforms[0]?.platform ?? 'TradeRepublic'
const form = reactive<TradeRequest>(
  props.trade !== null ? TradeToRequest(props.trade) : CreateEmptyTradeRequest(defaultPlatform, new Date().toISOString()),
)
const executedAtLocal = ref(ToDateTimeLocalInput(form.executedAtUtc))
const fieldErrors = ref<Record<string, string[]>>({})
const generalError = ref<string | null>(null)
const isSaving = ref(false)

const sideOptions = ToOptions(SideLabels)
const assetClassOptions = ToOptions(AssetClassLabels)
const gainIncomeTypeOptions = ToOptions(GainIncomeTypeLabels)

const title = computed(() => (props.trade === null ? 'Nuovo movimento' : `Modifica movimento: ${props.trade.name}`))

UseModalBehavior(_onEscape)

// #region _saveAsync
async function _saveAsync(): Promise<void> {
  isSaving.value = true
  fieldErrors.value = {}
  generalError.value = null

  try {
    form.executedAtUtc = executedAtLocal.value === '' ? '' : FromDateTimeLocalInput(executedAtLocal.value)
    const saved = props.trade === null ? await CreateTrade(form) : await UpdateTrade(props.trade.id, form)
    emit('saved', saved)
  } catch (error) {
    if (error instanceof ApiError) {
      fieldErrors.value = error.FieldErrors
    }
    generalError.value = GetErrorMessage(error)
  } finally {
    isSaving.value = false
  }
}
// #endregion

// #region _errorFor
function _errorFor(field: keyof TradeRequest): string | undefined {
  return fieldErrors.value[field]?.join(' ')
}
// #endregion

// #region _calculateAmount
function _calculateAmount(): void {
  form.amount = CalculateAmount(Number(form.quantity), Number(form.price))
}
// #endregion

// #region _onEscape
function _onEscape(): void {
  if (!isSaving.value) {
    emit('close')
  }
}
// #endregion
</script>
