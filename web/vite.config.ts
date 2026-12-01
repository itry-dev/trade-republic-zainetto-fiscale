import { defineConfig } from 'vitest/config'
import vue from '@vitejs/plugin-vue'

// The API address is not configured here: see VITE_API_BASE_URL in .env / .env.production.
export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
  },
  build: {
    // The production build is served by the ASP.NET Core app itself: one process to deploy.
    outDir: '../src/StockTrading.Api/wwwroot',
    emptyOutDir: true,
  },
  test: {
    environment: 'node',
    include: ['src/**/*.test.ts'],
    // Tests use relative urls, whatever is written in .env.
    env: { VITE_API_BASE_URL: '' },
  },
})
