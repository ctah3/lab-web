import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const backend = {
  target: 'https://localhost:7021',
  changeOrigin: true,
  secure: false
}

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': backend,
      '/images': backend
    }
  }
})