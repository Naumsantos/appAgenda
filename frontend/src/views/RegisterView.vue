<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AuthForm from '../components/AuthForm.vue'
import { useAuthStore } from '../stores/authStore'

const authStore = useAuthStore()
const route = useRoute()
const router = useRouter()
const loading = ref(false)
const error = ref('')

async function register(credentials: { email: string; password: string }): Promise<void> {
  loading.value = true
  error.value = ''

  try {
    await authStore.register(credentials)
    await router.replace(getRedirectPath())
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Não foi possível criar a conta.'
  } finally {
    loading.value = false
  }
}

function getRedirectPath(): string {
  const redirect = route.query.redirect
  return typeof redirect === 'string' && redirect.startsWith('/') && !redirect.startsWith('//')
    ? redirect
    : '/contacts'
}
</script>

<template>
  <main class="auth-page">
    <AuthForm mode="register" :loading="loading" :error="error" @submit="register" />
  </main>
</template>
