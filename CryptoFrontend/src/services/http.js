import axios from 'axios'
import { API_BASE } from './config'
import { ref } from 'vue'

// Use relative base so Vite dev server proxy can forward requests to backend
const http = axios.create({
  baseURL: '',
  timeout: 10000,
})

// simple loading counter
let loadingCount = 0
export const isLoading = ref(false)

http.interceptors.request.use((config) => {
  loadingCount++
  isLoading.value = loadingCount > 0
  return config
})

http.interceptors.response.use(
  (response) => {
    loadingCount = Math.max(0, loadingCount - 1)
    isLoading.value = loadingCount > 0
    return response
  },
  (error) => {
    loadingCount = Math.max(0, loadingCount - 1)
    isLoading.value = loadingCount > 0
    // Normalize error
    const err = error.response && error.response.data ? error.response.data : error.message
    return Promise.reject(err)
  }
)

export default http
