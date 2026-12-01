import { createRouter, createWebHistory } from 'vue-router'

export const Router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'trades', component: () => import('../views/TradesView.vue') },
    { path: '/import', name: 'import', component: () => import('../views/ImportView.vue') },
    { path: '/:pathMatch(.*)*', redirect: '/' },
  ],
})
