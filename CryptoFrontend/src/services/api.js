import http from './http'

export async function getAllTransactions() {
  const res = await http.get('/transactions')
  return res.data
}

export async function getTransactionById(id) {
  const res = await http.get(`/transactions/${id}`)
  return res.data
}

export async function createTransaction(payload) {
  const res = await http.post('/transactions', payload)
  return res.data
}

export async function patchTransaction(id, payload) {
  const res = await http.patch(`/transactions/${id}`, payload)
  return res.data
}

export async function deleteTransaction(id) {
  const res = await http.delete(`/transactions/${id}`)
  return res.data
}

export async function getStatus() {
  const res = await http.get('/transactions/status')
  return res.data
}
