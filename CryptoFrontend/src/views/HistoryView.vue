<template>
  <div>
    <TransactionsList @notify="$emit('notify', $event)" />
  </div>
</template>

<script setup>
import TransactionsList from '../components/TransactionsList.vue'
</script>
