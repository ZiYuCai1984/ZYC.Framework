import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue()],
  server: {
    // UI/__PROJECT_SHORT_NAME__View.cs loads this address in Debug builds while `npm run dev` is running.
    port: 5173,
    strictPort: true,
  },
})
