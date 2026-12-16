<script setup lang="ts">
import { reactive } from 'vue'
import { RouterLink } from 'vue-router'
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import Message from 'primevue/message'
import Password from 'primevue/password'

type AuthMode = 'login' | 'register'

interface Credentials {
  email: string
  password: string
}

const props = defineProps<{
  mode: AuthMode
  loading: boolean
  error?: string
  notice?: string
}>()
const emit = defineEmits<{
  submit: [credentials: Credentials]
}>()
const credentials = reactive<Credentials>({ email: '', password: '' })
const isRegister = props.mode === 'register'

function submit(): void {
  emit('submit', { ...credentials })
}
</script>

<template>
  <section class="auth-card" aria-labelledby="auth-title">
    <h1 id="auth-title">{{ isRegister ? 'Criar conta' : 'Entrar' }}</h1>
    <p class="auth-description">
      {{ isRegister ? 'Crie sua conta para organizar seus contatos.' : 'Acesse sua agenda de contatos.' }}
    </p>
    <Message v-if="notice" severity="info" :closable="false">{{ notice }}</Message>

    <form class="auth-form" @submit.prevent="submit">
      <Message v-if="error" severity="error" :closable="false">{{ error }}</Message>

      <label for="email">E-mail</label>
      <InputText
        id="email"
        v-model="credentials.email"
        type="email"
        autocomplete="email"
        required
      />

      <label for="password">Senha</label>
      <Password
        input-id="password"
        aria-label="Senha"
        v-model="credentials.password"
        :feedback="false"
        :toggle-mask="true"
        :input-props="{
          autocomplete: isRegister ? 'new-password' : 'current-password',
          required: true,
        }"
      >
        <template #unmaskicon="{ toggleCallback }">
          <button
            type="button"
            class="password-visibility-toggle"
            aria-label="Mostrar senha"
            @click="toggleCallback"
          >
            Mostrar
          </button>
        </template>
        <template #maskicon="{ toggleCallback }">
          <button
            type="button"
            class="password-visibility-toggle"
            aria-label="Ocultar senha"
            @click="toggleCallback"
          >
            Ocultar
          </button>
        </template>
      </Password>

      <Button
        type="submit"
        :label="isRegister ? 'Criar conta' : 'Entrar'"
        :loading="loading"
      />
    </form>

    <p class="auth-switch">
      <template v-if="isRegister">
        Já tem uma conta? <RouterLink to="/login">Entrar</RouterLink>
      </template>
      <template v-else>
        Ainda não tem uma conta? <RouterLink to="/register">Criar conta</RouterLink>
      </template>
    </p>
  </section>
</template>
