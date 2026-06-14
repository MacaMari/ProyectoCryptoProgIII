<template>
  <div class="max-w-3xl">
    <TransactionForm @created="onCreated" @notify="$emit('notify', $event)" />
  </div>
</template>

<script setup>
import TransactionForm from '../components/TransactionForm.vue'
import { useRouter } from 'vue-router'

const router = useRouter()
function onCreated() {
  // After creating, navigate to history
  router.push('/history')
}
</script>
