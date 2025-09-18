/**
 * Environment configuration for the application
 * Vite exposes environment variables with the VITE_ prefix via import.meta.env
 */

interface AppConfig {
  apiBaseUrl: string
  debugMode: boolean
  defaultTimeout: number
  googleSearchUrl: string
  isDevelopment: boolean
  isProduction: boolean
}

// Vite environment variables (must be prefixed with VITE_)
const env = import.meta.env

// Helper function to get environment variable with type safety
function getEnvVar(key: string, defaultValue: string): string {
  return (env[key] as string) || defaultValue
}

function getEnvBool(key: string, defaultValue: boolean): boolean {
  const value = env[key] as string
  if (value === undefined) return defaultValue
  return value.toLowerCase() === 'true'
}

function getEnvNumber(key: string, defaultValue: number): number {
  const value = env[key] as string
  if (value === undefined) return defaultValue
  const parsed = parseInt(value, 10)
  return isNaN(parsed) ? defaultValue : parsed
}

// Application configuration
export const config: AppConfig = {
  apiBaseUrl: getEnvVar('VITE_API_BASE_URL', '/api'),
  debugMode: getEnvBool('VITE_DEBUG_MODE', import.meta.env.DEV),
  defaultTimeout: getEnvNumber('VITE_DEFAULT_TIMEOUT', 30000),
  googleSearchUrl: getEnvVar('VITE_GOOGLE_SEARCH_URL', 'https://www.google.co.uk/search'),
  isDevelopment: import.meta.env.DEV,
  isProduction: import.meta.env.PROD,
}

// Debug logging in development
if (config.debugMode) {
  console.log('🔧 Environment Configuration:', {
    mode: import.meta.env.MODE,
    dev: import.meta.env.DEV,
    prod: import.meta.env.PROD,
    config,
    availableEnvVars: Object.keys(env).filter(key => key.startsWith('VITE_'))
  })
}

export default config
