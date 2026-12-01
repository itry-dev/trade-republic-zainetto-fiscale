<template>
  <div class="modal d-block" tabindex="-1" role="alertdialog" aria-modal="true" aria-labelledby="confirm-modal-title">
    <div class="modal-dialog modal-dialog-centered">
      <div class="modal-content">
        <div class="modal-header">
          <h2 id="confirm-modal-title" class="modal-title h5">{{ title }}</h2>
          <button class="btn-close" type="button" aria-label="Chiudi" :disabled="isBusy" @click="_cancel"></button>
        </div>

        <div class="modal-body">
          <div v-if="error" class="alert alert-danger">{{ error }}</div>
          <slot />
        </div>

        <div class="modal-footer">
          <!-- Focused on open: pressing Enter by mistake does not confirm a destructive action. -->
          <button ref="_cancelButton" class="btn btn-outline-secondary" type="button" :disabled="isBusy" @click="_cancel">
            Annulla
          </button>
          <button class="btn" :class="`btn-${confirmVariant}`" type="button" :disabled="isBusy" @click="emit('confirm')">
            <span v-if="isBusy" class="spinner-border spinner-border-sm me-1" aria-hidden="true"></span>
            {{ confirmLabel }}
          </button>
        </div>
      </div>
    </div>
  </div>
  <div class="modal-backdrop show"></div>
</template>

<script setup lang="ts">
import { onMounted, useTemplateRef } from 'vue'
import { UseModalBehavior } from '../composables/modalBehavior'

const props = withDefaults(
  defineProps<{
    title: string
    confirmLabel?: string
    /** Bootstrap color of the confirm button. */
    confirmVariant?: 'primary' | 'danger'
    /** True while the confirmed action runs: buttons are disabled and the modal cannot be closed. */
    isBusy?: boolean
    error?: string | null
  }>(),
  {
    confirmLabel: 'Conferma',
    confirmVariant: 'primary',
    isBusy: false,
    error: null,
  },
)

const emit = defineEmits<{
  confirm: []
  cancel: []
}>()

const _cancelButton = useTemplateRef<HTMLButtonElement>('_cancelButton')

UseModalBehavior(_cancel)

onMounted(() => {
  _cancelButton.value?.focus()
})

// #region _cancel
function _cancel(): void {
  if (props.isBusy) {
    return
  }
  emit('cancel')
}
// #endregion
</script>
