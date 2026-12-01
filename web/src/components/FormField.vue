<template>
  <div>
    <label class="form-label" :for="inputId">{{ label }}</label>
    <slot />
    <div v-if="error" class="invalid-feedback d-block">{{ error }}</div>
    <div v-else-if="help" class="form-text">{{ help }}</div>
  </div>
</template>

<script setup lang="ts">
// Label + input (slot) + validation message, with Bootstrap markup.
defineProps<{
  label: string
  inputId: string
  error?: string
  help?: string
}>()
</script>
