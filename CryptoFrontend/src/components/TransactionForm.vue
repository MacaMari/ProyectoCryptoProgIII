<template>
  <section class="bg-white p-6 rounded shadow">
    <h2 class="text-lg font-medium mb-4">Nueva Transacción</h2>

    <form @submit.prevent="submit">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div>
          <label class="block text-sm font-medium mb-1">Acción</label>
          <select v-model="form.action" class="w-full border rounded p-2">
            <option value="purchase">Compra</option>
            <option value="sale">Venta</option>
          </select>
        </div>

        <div>
          <label class="block text-sm font-medium mb-1">Criptomoneda</label>
          <select v-model="form.cryptoCode" class="w-full border rounded p-2">
            <option value="btc">btc</option>
            <option value="eth">eth</option>
            <option value="usdc">usdc</option>
          </select>
        </div>

        <div>
          <label class="block text-sm font-medium mb-1">Cantidad</label>
          <input v-model.number="form.cryptoAmount" type="number" step="0.00000001" min="0" class="w-full border rounded p-2" />
        </div>
      </div>

      <div class="mt-4">
        <label class="block text-sm font-medium mb-1">Fecha y Hora</label>
        <input v-model="form.datetime" type="datetime-local" class="w-full border rounded p-2" />
      </div>

      <div class="mt-4 flex gap-3">
        <button class="bg-green-600 text-white px-4 py-2 rounded">Enviar</button>
        <button type="button" @click="reset" class="bg-gray-200 px-4 py-2 rounded">Limpiar</button>
      </div>
    </form>
  </section>
</template>

<script setup>
import { reactive } from 'vue'
import { useWalletStore } from '../store'

const store = useWalletStore()

const emit = defineEmits(['created','notify'])

const form = reactive({
  action: 'purchase',
  cryptoCode: 'btc',
  cryptoAmount: null,
  datetime: new Date().toISOString().slice(0,16),
})

function reset() {
  form.action = 'purchase'
  form.cryptoCode = 'btc'
  form.cryptoAmount = null
  form.datetime = new Date().toISOString().slice(0,16)
}

async function submit() {
  if (!form.cryptoAmount || form.cryptoAmount <= 0) {
    emit('notify', { type: 'error', message: 'La cantidad debe ser mayor a 0' })
    return
  }

  const payload = {
    cryptoCode: form.cryptoCode,
    action: form.action,
    cryptoAmount: Number(form.cryptoAmount),
    datetime: form.datetime,
  }

  try {
    console.log('[TransactionForm] creating', payload)
    await store.createTransaction(payload)
    console.log('[TransactionForm] created')
    emit('created')
    emit('notify', { type: 'success', message: 'Transacción creada correctamente' })
    reset()
  } catch (err) {
    console.error('[TransactionForm] create error', err)
    const msg = (err && err.message) || 'Error al crear transacción'
    emit('notify', { type: 'error', message: msg })
  }
}
</script>
