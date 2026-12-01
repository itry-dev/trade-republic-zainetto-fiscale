<template>
  <div class="form-check form-switch mb-0">
    <input
      id="theme-switch"
      class="form-check-input"
      type="checkbox"
      role="switch"
      :checked="_theme === 'dark'"
      @change="_onToggle"
    />
    <label class="form-check-label" for="theme-switch">Tema scuro</label>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ApplyTheme, GetBrowserStorage, LoadTheme, SaveTheme, ToggleTheme, type Theme } from '../utils/theme'

const _storage = GetBrowserStorage()

// main.ts has already applied the saved theme: here we only read it.
const _theme = ref<Theme>(LoadTheme(_storage))

// #region _onToggle
function _onToggle(): void {
  _theme.value = ToggleTheme(_theme.value)
  ApplyTheme(document.documentElement, _theme.value)
  SaveTheme(_storage, _theme.value)
}
// #endregion
</script>
