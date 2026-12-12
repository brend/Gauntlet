<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'

import Toast from 'openvue/toast'
import ConfirmDialog from 'openvue/confirmdialog'
</script>

<template>
  <Toast />
  <ConfirmDialog />

  <div class="min-h-screen flex flex-col">
    <header class="border-b border-surface-200">
      <nav class="max-w-6xl mx-auto px-6 py-4 flex flex-wrap items-center gap-6">
        <RouterLink to="/" class="text-xl font-bold"> Gauntlet </RouterLink>

        <RouterLink to="/challenges"> Challenges </RouterLink>

        <div class="grow" />

        <RouterLink to="/login"> Sign in </RouterLink>
      </nav>
    </header>

    <main class="w-full max-w-6xl mx-auto p-6 grow">
      <RouterView />
    </main>

    <footer class="text-center text-sm opacity-50 p-6">Gauntlet</footer>
  </div>
</template>
