<script setup lang="ts">
import { useQuery } from '@tanstack/vue-query'
import Card from 'openvue/card'
import Tag from 'openvue/tag'

const { data, isPending, isError } = useQuery({
  queryKey: ['health'],
  queryFn: async () => {
    const response = await fetch('/api/health')

    if (!response.ok) throw new Error('Backend unavailable')

    return response.json()
  },
})
</script>

<template>
  <Card>
    <template #title> Welcome to Gauntlet </template>

    <template #content>
      <p class="mb-4">Solve puzzles. Write code. Take on challenges.</p>

      <Tag v-if="isPending" value="Connecting..." />
      <Tag v-else-if="isError" severity="danger" value="Backend unavailable" />
      <Tag v-else severity="success" :value="data.status" />
    </template>
  </Card>
</template>
