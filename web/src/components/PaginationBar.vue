<template>
  <div class="d-flex flex-wrap justify-content-between align-items-center gap-2">
    <span class="small text-body-secondary">Movimenti {{ rangeText }}</span>

    <nav v-if="pageCount > 1" aria-label="Paginazione">
      <ul class="pagination pagination-sm mb-0">
        <li class="page-item" :class="{ disabled: page === 1 }">
          <button class="page-link" type="button" aria-label="Pagina precedente" @click="_goTo(page - 1)">&laquo;</button>
        </li>
        <li v-for="pageNumber in visiblePages" :key="pageNumber" class="page-item" :class="{ active: pageNumber === page }">
          <button class="page-link" type="button" @click="_goTo(pageNumber)">{{ pageNumber }}</button>
        </li>
        <li class="page-item" :class="{ disabled: page === pageCount }">
          <button class="page-link" type="button" aria-label="Pagina successiva" @click="_goTo(page + 1)">&raquo;</button>
        </li>
      </ul>
    </nav>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { GetPageCount, GetRangeText, GetVisiblePages } from '../utils/pagination'

const props = defineProps<{
  pageSize: number
  totalCount: number
}>()

const page = defineModel<number>('page', { required: true })

const pageCount = computed(() => GetPageCount(props.totalCount, props.pageSize))
const visiblePages = computed(() => GetVisiblePages(page.value, pageCount.value))
const rangeText = computed(() => GetRangeText(page.value, props.pageSize, props.totalCount))

// #region _goTo
function _goTo(pageNumber: number): void {
  if (pageNumber < 1 || pageNumber > pageCount.value || pageNumber === page.value) {
    return
  }

  page.value = pageNumber
}
// #endregion
</script>
