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
const notice = typeof route.query.redirect === 'string'
  ? 'Entre na sua conta para acessar a página solicitada.'
  : ''

async function login(credentials: { email: string; password: string }): Promise<void> {
  loading.value = true
  error.value = ''

  try {
    await authStore.login(credentials)
    await router.replace(getRedirectPath())
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Não foi possível entrar.'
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
    <AuthForm
      mode="login"
      :loading="loading"
      :error="error"
      :notice="notice"
      @submit="login"
    />
  </main>
</template>
