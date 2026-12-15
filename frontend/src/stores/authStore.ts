import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { request, setAccessTokenProvider } from '../services/httpClient'

interface Credentials {
  email: string
  password: string
}

interface AuthenticationResponse {
  accessToken: string
  tokenType: string
  expiresAtUtc: string
  userId: string
}

export const useAuthStore = defineStore('auth', () => {
  const accessToken = ref<string | null>(null)
  const userId = ref<string | null>(null)
  const isAuthenticated = computed(() => accessToken.value !== null)

  setAccessTokenProvider(() => accessToken.value)

  async function register(credentials: Credentials): Promise<void> {
    await authenticate('/auth/register', credentials)
  }

  async function login(credentials: Credentials): Promise<void> {
    await authenticate('/auth/login', credentials)
  }

  function logout(): void {
    accessToken.value = null
    userId.value = null
  }

  async function authenticate(path: string, credentials: Credentials): Promise<void> {
    const response = await request<AuthenticationResponse>(path, {
      method: 'POST',
      body: JSON.stringify(credentials),
    })
    accessToken.value = response.accessToken
    userId.value = response.userId
  }

  return {
    accessToken,
    userId,
    isAuthenticated,
    register,
    login,
    logout,
  }
})
