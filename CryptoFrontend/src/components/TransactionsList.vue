<template>
  <section class="bg-white p-6 rounded shadow">
    <h2 class="text-lg font-medium mb-4">Historial de Movimientos</h2>

    <table class="w-full table-auto border-collapse">
      <thead>
        <tr class="text-left border-b">
          <th class="p-2">ID</th>
          <th class="p-2">Acción</th>
          <th class="p-2">Cripto</th>
          <th class="p-2">Cantidad</th>
          <th class="p-2">Dinero ($)</th>
          <th class="p-2">Fecha</th>
          <th class="p-2">Acciones</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="tx in transactions" :key="tx.id" class="border-b hover:bg-gray-50">
          <td class="p-2">{{ tx.id }}</td>
          <td class="p-2">{{ tx.action === 'purchase' ? 'Compra' : 'Venta' }}</td>
          <td class="p-2">{{ tx.cryptoCode }}</td>
          <td class="p-2">{{ tx.cryptoAmount }}</td>
          <td class="p-2">{{ tx.money ?? '-' }}</td>
          <td class="p-2">{{ formatDate(tx.datetime) }}</td>
          <td class="p-2 flex gap-2">
            <button @click="view(tx.id)" class="px-2 py-1 bg-blue-500 text-white rounded">Ver</button>
            <button @click="edit(tx.id)" class="px-2 py-1 bg-yellow-400 text-white rounded">Editar</button>
            <button @click="confirmDelete(tx.id)" class="px-2 py-1 bg-red-500 text-white rounded">Borrar</button>
          </td>
        </tr>
      </tbody>
    </table>

    <TransactionModal v-if="modal.show" :id="modal.id" :mode="modal.mode" @close="closeModal" @patched="onPatched" @notify="notify" />
  </section>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import TransactionModal from './TransactionModal.vue'
import { useWalletStore } from '../store'

const emit = defineEmits(['notify'])

const store = useWalletStore()
const modal = ref({ show: false, id: null, mode: 'view' })
const transactions = computed(() => store.transactions)

onMounted(async () => {
  try {
    await store.fetchTransactions()
  } catch (err) {
    emit('notify', { type: 'error', message: err.message || 'Error cargando historial' })
  }
})

function formatDate(d) {
  if (!d) return '-'
  const dt = new Date(d)
  return dt.toLocaleString()
}

function view(id) {
  modal.value = { show: true, id, mode: 'view' }
}

function edit(id) {
  modal.value = { show: true, id, mode: 'edit' }
}

function closeModal() {
  modal.value = { show: false, id: null, mode: 'view' }
}

async function confirmDelete(id) {
  if (!confirm('Confirma borrar esta transacción?')) return
  try {
    console.log('[TransactionsList] deleting', id)
    await store.deleteTransaction(id)
    console.log('[TransactionsList] deleted', id)
      emit('notify', { type: 'success', message: 'Transacción eliminada' })
  } catch (err) {
    console.error('[TransactionsList] delete error', err)
    emit('notify', { type: 'error', message: err.message || 'Error al borrar' })
  }
}

function onPatched() {
  store.fetchTransactions()
}

function notify(msg) {
  emit('notify', msg)
}

defineExpose({ fetchTransactions: store.fetchTransactions })
</script>
