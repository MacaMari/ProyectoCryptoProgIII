import { defineStore } from 'pinia'
import { ref } from 'vue'
import { getAllTransactions, getStatus, getTransactionById, patchTransaction as apiPatch, deleteTransaction as apiDelete, createTransaction as apiCreate } from '../services/api'

export const useWalletStore = defineStore('wallet', () => {
  const transactions = ref([])
  const status = ref({ items: [], total: 0 })
  const loading = ref(false)

  async function fetchTransactions() {
    loading.value = true
    try {
      transactions.value = await getAllTransactions()
    } finally {
      loading.value = false
    }
  }

  async function getTransaction(id) {
    loading.value = true
    try {
      console.log('[store] getTransaction', id)
      const data = await getTransactionById(id)
      console.log('[store] getTransaction result', data)
      return data
    } finally {
      loading.value = false
    }
  }

  async function patchTransaction(id, payload) {
    loading.value = true
    try {
      console.log('[store] patchTransaction', id, payload)
      const res = await apiPatch(id, payload)
      console.log('[store] patch result', res)
      await fetchTransactions()
      return res
    } finally {
      loading.value = false
    }
  }

  async function deleteTransaction(id) {
    loading.value = true
    try {
      console.log('[store] deleteTransaction', id)
      const res = await apiDelete(id)
      console.log('[store] delete result', res)
      await fetchTransactions()
      return res
    } finally {
      loading.value = false
    }
  }

  async function createTransaction(payload) {
    loading.value = true
    try {
      console.log('[store] createTransaction', payload)
      const res = await apiCreate(payload)
      console.log('[store] create result', res)
      await fetchTransactions()
      return res
    } finally {
      loading.value = false
    }
  }

  async function fetchStatus() {
    loading.value = true
    try {
      const data = await getStatus()
      status.value = data
    } finally {
      loading.value = false
    }
  }

  return { transactions, status, loading, fetchTransactions, fetchStatus, getTransaction, patchTransaction, deleteTransaction, createTransaction }
})
