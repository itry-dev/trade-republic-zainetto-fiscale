<template>
  <!-- The navbar stays dark in both themes. On small screens the menu collapses behind the toggler. -->
  <nav class="navbar navbar-expand-md bg-dark border-bottom" data-bs-theme="dark">
    <div class="container-fluid">
      <RouterLink class="navbar-brand" to="/">Zainetto fiscale</RouterLink>

      <button
        class="navbar-toggler"
        type="button"
        aria-controls="main-menu"
        :aria-expanded="_isMenuOpen"
        aria-label="Apri o chiudi il menu"
        @click="_isMenuOpen = !_isMenuOpen"
      >
        <span class="navbar-toggler-icon"></span>
      </button>

      <!-- Bootstrap's collapse JavaScript is not loaded: the "show" class is toggled by Vue. -->
      <div id="main-menu" class="collapse navbar-collapse" :class="{ show: _isMenuOpen }">
        <ul class="navbar-nav me-auto">
          <li class="nav-item">
            <RouterLink class="nav-link" to="/" active-class="" exact-active-class="active">Movimenti</RouterLink>
          </li>
          <li class="nav-item">
            <RouterLink class="nav-link" to="/import" active-class="active">Importa CSV</RouterLink>
          </li>
        </ul>
        <ThemeSwitch class="py-2 py-md-0" />
      </div>
    </div>
  </nav>

  <main class="container-fluid py-3 py-md-4 px-3 px-lg-4">
    <RouterView />
  </main>
</template>

<script setup lang="ts">
// Layout only: pages are rendered by the router.
import { ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import ThemeSwitch from './components/ThemeSwitch.vue'

const _route = useRoute()
const _isMenuOpen = ref(false)

// Close the mobile menu after navigating.
watch(
  () => _route.fullPath,
  () => {
    _isMenuOpen.value = false
  },
)
</script>
