<script setup lang="ts">
import { ref } from 'vue'
import type { HostGreeting } from './host-services'
import { hostService, isHosted } from './webview.ts'

// Keep host service proxies as plain constants, not in ref() or reactive(): the proxy answers every
// property name with a host call, including the marker properties Vue's reactivity looks up.
const greetingService = hostService('GreetingService')

const count = ref(0)
const greeting = ref<HostGreeting>()
const error = ref<string>()

async function greet() {
  try {
    greeting.value = await greetingService.greetAsync('Vue')
    error.value = undefined
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : String(reason)
  }
}
</script>

<template>
  <main class="app">
    <h1>__PROJECT_NAME__</h1>
    <p class="muted">Vue running in a ZYC.Framework WebView2 tab.</p>

    <section class="card">
      <button type="button" @click="count++">Count is {{ count }}</button>
      <p class="muted">
        Edit <code>ClientApp/src/App.vue</code>. With <code>npm run dev</code> running, changes
        show up without restarting the app.
      </p>
    </section>

    <section class="card">
      <button type="button" :disabled="!isHosted" @click="greet">Call host</button>
      <p class="muted">
        {{
          isHosted
            ? (error ?? greeting?.message ?? 'Calls IGreetingService in C# through the typed web bridge.')
            : 'Open this page inside the app to call the C# host.'
        }}
      </p>
    </section>
  </main>
</template>
