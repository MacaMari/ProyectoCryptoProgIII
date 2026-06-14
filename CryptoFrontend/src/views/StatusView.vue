<template>
  <div>
    <StatusViewComp @notify="$emit('notify', $event)" />
  </div>
</template>

<script setup>
import StatusViewComp from '../components/StatusView.vue'
</script>
