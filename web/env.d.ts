/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** Address of StockTrading.Api, e.g. "https://localhost:7276". Empty = same origin as the page. */
  readonly VITE_API_BASE_URL?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}

declare module '*.vue' {
  import type { DefineComponent } from 'vue'
  const component: DefineComponent<object, object, unknown>
  export default component
}
