<template>
  <div class="min-h-screen flex">
    <aside class="w-64 bg-white border-r p-4">
      <h1 class="text-xl font-semibold mb-4">Billetera</h1>
      <nav class="flex flex-col gap-2">
        <router-link to="/new" class="px-3 py-2 rounded hover:bg-gray-100">Nueva Transacción</router-link>
        <router-link to="/history" class="px-3 py-2 rounded hover:bg-gray-100">Historial</router-link>
        <router-link to="/status" class="px-3 py-2 rounded hover:bg-gray-100">Estado</router-link>
      </nav>
    </aside>

    <main class="flex-1 p-6">
      <div v-if="isLoading" class="fixed top-0 left-64 right-0 h-1 bg-blue-500 z-50 animate-progress"></div>
      <div v-if="alert" :class="['mb-4 p-3 rounded', alertClass]">{{ alert.message || alert }}</div>
      <router-view @notify="onNotify" @created="refreshHistory" />
    </main>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import TransactionForm from './components/TransactionForm.vue'
import TransactionsList from './components/TransactionsList.vue'
import StatusView from './components/StatusView.vue'
import { isLoading } from './services/http'

const view = ref('form')
const alert = ref(null)
const historyComp = ref(null)

function onNotify(message) {
  // Accept either a string or an object { type, message }
  if (!message) return
  if (typeof message === 'string') {
    const m = message
    const lower = m.toLowerCase()
    let type = 'info'
    if (lower.includes('error') || lower.includes('err')) type = 'error'
    else if (lower.includes('correctamente') || lower.includes('actualizada') || lower.includes('eliminada') || lower.includes('creada')) type = 'success'
    alert.value = { type, message: m }
  } else if (typeof message === 'object') {
    alert.value = { type: message.type || 'info', message: message.message || '' }
  }

  setTimeout(() => (alert.value = null), 5000)
}

const alertClass = computed(() => {
  if (!alert.value) return 'bg-white'
  const t = alert.value.type
  if (t === 'success') return 'bg-green-100 text-green-800'
  if (t === 'error') return 'bg-red-100 text-red-800'
  return 'bg-blue-100 text-blue-800'
})

function refreshHistory() {
  if (historyComp.value && historyComp.value.fetchTransactions) historyComp.value.fetchTransactions()
}

function btnClass(active) {
  return [
    'px-3 py-2 rounded',
    active ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 border',
  ]
}
</script>
