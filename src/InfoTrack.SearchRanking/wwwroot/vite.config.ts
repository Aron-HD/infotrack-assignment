import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import { resolve } from 'path'

export default defineConfig(({ command, mode }) => {
  // Load environment variables based on the current mode
  const env = loadEnv(mode, process.cwd(), '')
  
  return {
    plugins: [vue()],
    
    resolve: {
      alias: {
        '@': resolve(__dirname, './src'),
      },
    },
    
    // Define global constants (optional)
    define: {
      __APP_VERSION__: JSON.stringify(process.env.npm_package_version || '1.0.0'),
    },
    
    build: {
      outDir: 'dist',
      emptyOutDir: true,
      rollupOptions: {
        input: {
          main: resolve(__dirname, 'index.html')
        }
      }
    },
    
    server: {
      port: 3000,
      proxy: {
        [env.VITE_API_BASE_URL ?? '/api']: {
          target: env.VITE_PROXY_TARGET || 'https://localhost:5001',
          changeOrigin: true,
          secure: false
        }
      }
    },
    
    // Environment variables options
    envPrefix: 'VITE_', // Only expose variables with this prefix to the client
  }
})
