import { createPinia, setActivePinia } from 'pinia'
import { flushPromises, mount } from '@vue/test-utils'
import PrimeVue from 'primevue/config'
import Aura from '@primeuix/themes/aura'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createMemoryHistory, createRouter } from 'vue-router'
import ContactListView from '../../src/views/ContactListView.vue'
import { useContactsStore } from '../../src/stores/contactsStore'
import { primeVueLocale } from '../../src/primevueLocale'

const page = {
  items: [
    {
      id: '6074fca7-fb5c-491e-9f4f-02f8a82f76c3',
      name: 'Ana Example',
      emails: ['ana@example.com'],
      phones: ['11987654321'],
      createdAtUtc: '2030-01-01T00:00:00Z',
      updatedAtUtc: '2030-01-01T00:00:00Z',
    },
  ],
  page: 1,
  pageSize: 10,
  totalCount: 11,
  totalPages: 2,
}

beforeEach(() => {
  setActivePinia(createPinia())
  vi.restoreAllMocks()
})

describe('ContactListView', () => {
  it('shows a loading state while the list request is pending', async () => {
    let resolveRequest!: (response: Response) => void
    vi.stubGlobal(
      'fetch',
      vi.fn(
        () =>
          new Promise<Response>((resolve) => {
            resolveRequest = resolve
          }),
      ),
    )
    const { wrapper } = await mountList()

    expect(wrapper.text()).toContain('Carregando contatos...')
    resolveRequest(jsonResponse(page))
    await flushPromises()
    expect(wrapper.text()).toContain('Ana Example')
  })

  it('shows an empty state when the server returns no contacts', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(
        jsonResponse({ items: [], page: 1, pageSize: 10, totalCount: 0, totalPages: 0 }),
      ),
    )
    const { wrapper } = await mountList()
    await flushPromises()

    expect(wrapper.text()).toContain('Nenhum contato encontrado.')
  })

  it('shows the server error when loading fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(
        jsonResponse(
          { status: 500, title: 'Unavailable', detail: 'The service is temporarily unavailable.' },
          500,
          'application/problem+json',
        ),
      ),
    )
    const { wrapper } = await mountList()
    await flushPromises()

    expect(wrapper.text()).toContain('Não foi possível concluir a solicitação. Tente novamente.')
  })

  it('searches and sorts on the server, resets search pagination, and navigates pages', async () => {
    const requestedUrls: string[] = []
    vi.stubGlobal(
      'fetch',
      vi.fn().mockImplementation((input: RequestInfo | URL) => {
        requestedUrls.push(String(input))
        return Promise.resolve(jsonResponse(page))
      }),
    )
    const { pinia, wrapper } = await mountList()
    await flushPromises()

    useContactsStore(pinia).page = 3
    await wrapper.find('#contact-search').setValue(' Ana ')
    await wrapper.find('.contacts-search').trigger('submit')
    await flushPromises()
    const searchUrl = new URL(requestedUrls[1], 'http://localhost')
    expect(searchUrl.searchParams.get('search')).toBe('Ana')
    expect(searchUrl.searchParams.get('page')).toBe('1')

    await wrapper.find('#sort-by').setValue('createdAt')
    await wrapper.find('#sort-direction').setValue('desc')
    await wrapper
      .findAll('button')
      .find((button) => button.text() === 'Aplicar ordenação')
      ?.trigger('click')
    await flushPromises()
    const sortUrl = new URL(requestedUrls[2], 'http://localhost')
    expect(sortUrl.searchParams.get('sortBy')).toBe('createdAt')
    expect(sortUrl.searchParams.get('sortDirection')).toBe('desc')

    await wrapper.get('button[aria-label="Próxima página"]').trigger('click')
    await flushPromises()
    expect(new URL(requestedUrls[3], 'http://localhost').searchParams.get('page')).toBe('2')
  })
})

async function mountList() {
  const pinia = createPinia()
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/contacts', component: ContactListView },
      {
        path: '/contacts/:contactId/edit',
        name: 'contact-edit',
        component: { template: '<main />' },
      },
    ],
  })
  await router.push('/contacts')
  await router.isReady()
  const wrapper = mount(ContactListView, {
    global: {
      plugins: [pinia, router, [PrimeVue, { locale: primeVueLocale, theme: { preset: Aura } }]],
    },
  })

  return { pinia, wrapper }
}

function jsonResponse(
  body: unknown,
  status = 200,
  contentType = 'application/json',
): Response {
  return new Response(JSON.stringify(body), {
    status,
    headers: { 'Content-Type': contentType },
  })
}
