import { createPinia, setActivePinia } from 'pinia'
import { flushPromises, mount } from '@vue/test-utils'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createRouter, createMemoryHistory } from 'vue-router'
import PrimeVue from 'primevue/config'
import Aura from '@primeuix/themes/aura'
import AuthForm from '../../src/components/AuthForm.vue'
import ContactListView from '../../src/views/ContactListView.vue'
import LoginView from '../../src/views/LoginView.vue'
import RegisterView from '../../src/views/RegisterView.vue'
import appRouter from '../../src/router'
import { useAuthStore } from '../../src/stores/authStore'
import { request } from '../../src/services/httpClient'

const successfulResponse = {
  accessToken: 'signed-test-token',
  tokenType: 'Bearer',
  expiresAtUtc: '2030-01-01T00:00:00Z',
  userId: '4a45f544-f52e-48fc-9e90-3c330a741823',
}

beforeEach(() => {
  setActivePinia(createPinia())
  vi.restoreAllMocks()
})

describe('authentication views', () => {
  it('submits the login form and displays server validation errors', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(
        new Response(
          JSON.stringify({
            status: 401,
            title: 'Unauthorized',
            detail: 'Email ou senha inválidos.',
          }),
          { status: 401, headers: { 'Content-Type': 'application/problem+json' } },
        ),
      ),
    )
    const router = createAuthRouter()
    await router.push('/login')
    await router.isReady()
    const wrapper = mount(LoginView, {
      global: {
        plugins: [createPinia(), router, [PrimeVue, { theme: { preset: Aura } }]],
      },
    })

    await wrapper.find('input[type="email"]').setValue('person@example.com')
    await wrapper.find('input[type="password"]').setValue('Wrong!Password123')
    await wrapper.find('form').trigger('submit')
    await flushPromises()

    expect(wrapper.text()).toContain('Email ou senha inválidos.')
    expect(fetch).toHaveBeenCalledWith(
      '/api/auth/login',
      expect.objectContaining({ method: 'POST' }),
    )
  })

  it('registers a user and navigates to the protected contacts route', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(
        new Response(JSON.stringify(successfulResponse), {
          status: 201,
          headers: { 'Content-Type': 'application/json' },
        }),
      ),
    )
    const router = createAuthRouter()
    await router.push('/register')
    await router.isReady()
    const pinia = createPinia()
    const wrapper = mount(RegisterView, {
      global: {
        plugins: [pinia, router, [PrimeVue, { theme: { preset: Aura } }]],
      },
    })

    await wrapper.find('input[type="email"]').setValue('person@example.com')
    await wrapper.find('input[type="password"]').setValue('Strong!Password123')
    await wrapper.find('form').trigger('submit')
    await flushPromises()

    expect(router.currentRoute.value.path).toBe('/contacts')
    expect(useAuthStore(pinia).isAuthenticated).toBe(true)
    expect(fetch).toHaveBeenCalledWith(
      '/api/auth/register',
      expect.objectContaining({ method: 'POST' }),
    )
  })

  it('emits credentials from the reusable auth form', async () => {
    const router = createAuthRouter()
    const wrapper = mount(AuthForm, {
      props: { mode: 'login', loading: false },
      global: {
        plugins: [createPinia(), router, [PrimeVue, { theme: { preset: Aura } }]],
      },
    })

    await wrapper.find('input[type="email"]').setValue('person@example.com')
    await wrapper.find('input[type="password"]').setValue('Strong!Password123')
    await wrapper.find('form').trigger('submit')

    expect(wrapper.emitted('submit')?.[0]).toEqual([
      { email: 'person@example.com', password: 'Strong!Password123' },
    ])
  })
})

describe('in-memory authentication state', () => {
  it('provides the bearer token to requests without persisting it', async () => {
    const fetchMock = vi.fn().mockImplementation(
      () =>
        Promise.resolve(
          new Response(JSON.stringify(successfulResponse), {
            status: 200,
            headers: { 'Content-Type': 'application/json' },
          }),
        ),
    )
    vi.stubGlobal('fetch', fetchMock)
    const pinia = createPinia()
    const authStore = useAuthStore(pinia)

    await authStore.login({ email: 'person@example.com', password: 'Strong!Password123' })
    await request('/contacts')

    expect(authStore.accessToken).toBe(successfulResponse.accessToken)
    expect(authStore.userId).toBe(successfulResponse.userId)
    expect(localStorage.length).toBe(0)
    expect(new Headers(fetchMock.mock.calls[1][1]?.headers).get('Authorization')).toBe(
      'Bearer signed-test-token',
    )
  })

  it('redirects unauthenticated users away from protected routes', async () => {
    await appRouter.push('/contacts')

    expect(appRouter.currentRoute.value.name).toBe('login')
    expect(appRouter.currentRoute.value.query.redirect).toBe('/contacts')
  })
})

function createAuthRouter() {
  return createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/login', component: LoginView },
      { path: '/register', component: RegisterView },
      { path: '/contacts', component: ContactListView },
    ],
  })
}
