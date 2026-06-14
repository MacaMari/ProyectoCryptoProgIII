<template>
  <div class="fixed inset-0 bg-black bg-opacity-40 flex items-center justify-center z-50">
    <div class="bg-white rounded p-6 w-full max-w-2xl">
      <div class="flex justify-between items-center mb-4">
        <h3 class="text-lg font-medium">{{ mode === 'view' ? 'Detalle' : 'Editar' }} Transacción</h3>
        <button @click="$emit('close')" class="text-gray-600">Cerrar</button>
      </div>

      <div v-if="loading || !tx">Cargando...</div>

      <div v-else>
        <div class="grid grid-cols-2 gap-4">
          <div><strong>ID:</strong> {{ tx.id }}</div>
          <div><strong>Acción:</strong> {{ tx.action }}</div>
          <div><strong>Cripto:</strong> {{ tx.cryptoCode }}</div>
          <div><strong>Cantidad:</strong> {{ tx.cryptoAmount }}</div>
          <div><strong>Dinero ($):</strong>
            <span v-if="mode==='view'">{{ tx.money ?? '-' }}</span>
            <input v-else v-model.number="editable.money" class="border rounded p-1 w-full" />
          </div>
          <div><strong>Fecha:</strong> {{ formatDate(tx.datetime) }}</div>
        </div>

        <div class="mt-4 flex gap-2 justify-end">
          <button v-if="mode==='edit'" @click="patch" class="bg-blue-600 text-white px-3 py-1 rounded">Guardar</button>
          <button @click="$emit('close')" class="bg-gray-200 px-3 py-1 rounded">Cerrar</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, onMounted } from 'vue'
import { useWalletStore } from '../store'

const props = defineProps({ id: [String, Number], mode: { type: String, default: 'view' } })
const emit = defineEmits(['close','patched','notify'])

const tx = ref(null)
const editable = ref({})
const loading = ref(false)

async function load() {
  loading.value = true
  try {
    const store = useWalletStore()
    console.log('[TransactionModal] loading transaction', props.id)
    tx.value = await store.getTransaction(props.id)
    console.log('[TransactionModal] loaded', tx.value)
    editable.value = { ...tx.value }
  } catch (err) {
    console.error('[TransactionModal] load error', err)
    emit('notify', { type: 'error', message: err.message || 'Error cargando transacción' })
  } finally {
    loading.value = false
  }
}

onMounted(load)

watch(() => props.id, () => { if (props.id) load() })

function formatDate(d) {
  if (!d) return '-'
  return new Date(d).toLocaleString()
}

async function patch() {
  try {
    const payload = { money: editable.value.money }
    const store = useWalletStore()
    console.log('[TransactionModal] patching', props.id, payload)
    await store.patchTransaction(props.id, payload)
    console.log('[TransactionModal] patched')
    emit('notify', { type: 'success', message: 'Transacción actualizada' })
    emit('patched')
    emit('close')
  } catch (err) {
    console.error('[TransactionModal] patch error', err)
    emit('notify', { type: 'error', message: err.message || 'Error actualizando' })
  }
}
</script>
