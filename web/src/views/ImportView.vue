<template>
  <h1 class="h3 mb-3">Importa movimenti da CSV</h1>

  <div class="row g-4">
    <div class="col-12 col-lg-5">
      <div class="card shadow-sm">
        <div class="card-body">
          <form @submit.prevent="_importAsync">
            <div class="mb-3">
              <label class="form-label" for="import-platform">Piattaforma</label>
              <select id="import-platform" v-model="selectedPlatform" class="form-select" required>
                <option value="" disabled>Seleziona la piattaforma…</option>
                <option v-for="platform in platforms" :key="platform.platform" :value="platform.platform">
                  {{ platform.displayName }}
                </option>
              </select>
            </div>

            <div class="mb-3">
              <label class="form-label" for="import-file">File CSV</label>
              <input
                id="import-file"
                ref="fileInput"
                class="form-control"
                type="file"
                accept=".csv,text/csv"
                required
                @change="_onFileChange"
              />
              <div class="form-text">
                Per Trade Republic usa l'export completo delle transazioni. Vengono importate solo le compravendite;
                i movimenti già presenti vengono riconosciuti e saltati.
              </div>
            </div>

            <div v-if="error" class="alert alert-danger">{{ error }}</div>

            <button class="btn btn-primary" type="submit" :disabled="!canSubmit">
              {{ isImporting ? 'Importazione in corso…' : 'Importa' }}
            </button>
          </form>
        </div>
      </div>
    </div>

    <div v-if="result" class="col-12 col-lg-7">
      <div class="card shadow-sm">
        <div class="card-header bg-body">
          <span class="fw-semibold">Esito importazione</span>
          <span class="text-body-secondary"> · {{ result.fileName }}</span>
        </div>
        <div class="card-body">
          <div class="row g-3 text-center mb-3">
            <div class="col-6 col-md-3">
              <div class="stat-value text-success">{{ result.importedCount }}</div>
              <div class="small text-body-secondary">Importati</div>
            </div>
            <div class="col-6 col-md-3">
              <div class="stat-value">{{ result.duplicateCount }}</div>
              <div class="small text-body-secondary">Già presenti</div>
            </div>
            <div class="col-6 col-md-3">
              <div class="stat-value text-body-secondary">{{ result.skippedCount }}</div>
              <div class="small text-body-secondary">Righe non di compravendita</div>
            </div>
            <div class="col-6 col-md-3">
              <div class="stat-value" :class="{ 'text-danger': result.errors.length > 0 }">{{ result.errors.length }}</div>
              <div class="small text-body-secondary">Righe con errori</div>
            </div>
          </div>

          <div v-if="result.errors.length > 0" class="table-responsive mb-3">
            <table class="table table-sm">
              <thead>
                <tr>
                  <th>Riga</th>
                  <th>Problema</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="rowError in result.errors" :key="rowError.rowNumber">
                  <td>{{ rowError.rowNumber }}</td>
                  <td>{{ TranslateMessage(rowError.message) }}</td>
                </tr>
              </tbody>
            </table>
          </div>

          <RouterLink class="btn btn-outline-primary" to="/">Vai ai movimenti</RouterLink>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { GetErrorMessage } from '../api/http'
import { GetPlatforms, ImportFile } from '../api/importsApi'
import type { ImportResultResponse, Platform, PlatformResponse } from '../types/api'
import { TranslateMessage } from '../utils/errorMessages'

const platforms = ref<PlatformResponse[]>([])
const selectedPlatform = ref<Platform | ''>('')
const selectedFile = ref<File | null>(null)
const fileInput = ref<HTMLInputElement | null>(null)
const isImporting = ref(false)
const error = ref<string | null>(null)
const result = ref<ImportResultResponse | null>(null)

const canSubmit = computed(() => selectedPlatform.value !== '' && selectedFile.value !== null && !isImporting.value)

onMounted(() => {
  void _loadPlatformsAsync()
})

// #region _loadPlatformsAsync
async function _loadPlatformsAsync(): Promise<void> {
  try {
    platforms.value = await GetPlatforms()
    // With a single platform there is nothing to choose.
    const onlyPlatform = platforms.value.length === 1 ? platforms.value[0] : undefined
    if (onlyPlatform !== undefined) {
      selectedPlatform.value = onlyPlatform.platform
    }
  } catch (caught) {
    error.value = GetErrorMessage(caught)
  }
}
// #endregion

// #region _onFileChange
function _onFileChange(event: Event): void {
  const input = event.target as HTMLInputElement
  selectedFile.value = input.files?.[0] ?? null
}
// #endregion

// #region _importAsync
async function _importAsync(): Promise<void> {
  if (selectedPlatform.value === '' || selectedFile.value === null) {
    return
  }

  isImporting.value = true
  error.value = null
  result.value = null

  try {
    result.value = await ImportFile(selectedPlatform.value, selectedFile.value)
    _clearFile()
  } catch (caught) {
    error.value = GetErrorMessage(caught)
  } finally {
    isImporting.value = false
  }
}
// #endregion

// #region _clearFile
function _clearFile(): void {
  selectedFile.value = null
  if (fileInput.value !== null) {
    fileInput.value.value = ''
  }
}
// #endregion
</script>
