<template>
  <section class="bg-white p-6 rounded shadow">
    <h2 class="text-lg font-medium mb-4">Estado Actual de la Cartera</h2>

    <table class="w-full table-auto border-collapse">
      <thead>
        <tr class="text-left border-b">
          <th class="p-2">Criptomoneda</th>
          <th class="p-2">Unidades</th>
          <th class="p-2">Valor ARS ($)</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="row in rows" :key="row.crypto" class="border-b">
          <td class="p-2">{{ row.crypto }}</td>
          <td class="p-2">{{ row.units }}</td>
          <td class="p-2">{{ row.value }}</td>
        </tr>
      </tbody>
      <tfoot>
        <tr class="font-semibold">
          <td class="p-2">Monto Total</td>
          <td></td>
          <td class="p-2">{{ total }}</td>
        </tr>
      </tfoot>
    </table>
  </section>
</template>

<script setup>
import { onMounted, computed } from 'vue'
import { useWalletStore } from '../store'

const emit = defineEmits(['notify'])
const store = useWalletStore()

onMounted(async () => {
  try {
    await store.fetchStatus()
  } catch (err) {
    emit('notify', { type: 'error', message: err.message || 'Error cargando estado' })
  }
})

const rows = computed(() => store.status.items || [])
const total = computed(() => store.status.total || 0)
</script>
