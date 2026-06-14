import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    proxy: {
      '/transactions': {
        target: 'https://localhost:7104',
        changeOrigin: true,
        secure: false,
        rewrite: (path) => path.replace(/^\/transactions/, '/transactions')
      }
    }
  }
})
