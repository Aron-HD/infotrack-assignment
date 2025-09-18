/// <reference types="vite/client" />

/**
 * TypeScript declarations for Vite environment variables
 * This provides type safety and IntelliSense for import.meta.env
 */

interface ImportMetaEnv {
  readonly VITE_API_BASE_URL: string
  readonly VITE_DEBUG_MODE: string
  readonly VITE_DEFAULT_TIMEOUT: string
  readonly VITE_GOOGLE_SEARCH_URL: string
  readonly VITE_PROXY_TARGET?: string
  
  // Built-in Vite environment variables
  readonly MODE: string
  readonly BASE_URL: string
  readonly PROD: boolean
  readonly DEV: boolean
  readonly SSR: boolean
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}

// Global type definitions (if needed)
declare const __APP_VERSION__: string
