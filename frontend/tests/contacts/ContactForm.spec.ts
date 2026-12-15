import { createPinia, setActivePinia } from 'pinia'
import { flushPromises, mount } from '@vue/test-utils'
import PrimeVue from 'primevue/config'
import Aura from '@primeuix/themes/aura'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createMemoryHistory, createRouter } from 'vue-router'
import ContactForm from '../../src/components/ContactForm.vue'
import ContactListView from '../../src/views/ContactListView.vue'
import NewContactView from '../../src/views/NewContactView.vue'

const contact = {
  id: '6074fca7-fb5c-491e-9f4f-02f8a82f76c3',
  name: 'Example Contact',
  emails: ['person@example.com'],
  phones: ['11987654321'],
  createdAtUtc: '2030-01-01T00:00:00Z',
  updatedAtUtc: '2030-01-01T00:00:00Z',
}

beforeEach(() => {
  setActivePinia(createPinia())
  vi.restoreAllMocks()
})

describe('ContactForm', () => {
  it('supports adding multiple emails and phones and submits them together', async () => {
    const wrapper = mount(ContactForm, {
      props: { loading: false, submitLabel: 'Salvar contato' },
      global: { plugins: [[PrimeVue, { theme: { preset: Aura } }]] },
    })

    await wrapper.find('input[aria-label="Email 1"]').setValue('first@example.com')
    await wrapper.find('input[aria-label="Telefone 1"]').setValue('(11) 98765-4321')
    await wrapper.findAll('button').find((button) => button.text() === 'Adicionar email')?.trigger('click')
    await wrapper.findAll('button').find((button) => button.text() === 'Adicionar telefone')?.trigger('click')
    await wrapper.find('input[aria-label="Email 2"]').setValue('second@example.com')
    await wrapper.find('input[aria-label="Telefone 2"]').setValue('(21) 98765-4321')
    await wrapper.find('form').trigger('submit')

    expect(wrapper.emitted('submit')?.[0]).toEqual([
      {
        name: '',
        emails: ['first@example.com', 'second@example.com'],
        phones: ['(11) 98765-4321', '(21) 98765-4321'],
      },
    ])
  })

  it('shows server validation messages', () => {
    const wrapper = mount(ContactForm, {
      props: {
        loading: false,
        submitLabel: 'Salvar contato',
        error: 'An email already belongs to an active contact.',
      },
      global: { plugins: [[PrimeVue, { theme: { preset: Aura } }]] },
    })

    expect(wrapper.text()).toContain('An email already belongs to an active contact.')
  })

  it('creates a contact and navigates to the contact list on success', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockImplementation((_input: RequestInfo | URL, init?: RequestInit) =>
        Promise.resolve(
          new Response(
            JSON.stringify(
              init?.method === 'POST'
                ? contact
                : { items: [], page: 1, pageSize: 10, totalCount: 0, totalPages: 0 },
            ),
            {
              status: init?.method === 'POST' ? 201 : 200,
              headers: { 'Content-Type': 'application/json' },
            },
          ),
        ),
      ),
    )
    const router = createContactRouter()
    const pinia = createPinia()
    await router.push('/contacts/new')
    await router.isReady()
    const wrapper = mount(NewContactView, {
      global: {
        plugins: [pinia, router, [PrimeVue, { theme: { preset: Aura } }]],
      },
    })

    await wrapper.find('#contact-name').setValue('Example Contact')
    await wrapper.find('input[aria-label="Email 1"]').setValue('person@example.com')
    await wrapper.find('input[aria-label="Telefone 1"]').setValue('(11) 98765-4321')
    await wrapper.find('form').trigger('submit')
    await flushPromises()

    expect(fetch).toHaveBeenCalledWith(
      '/api/contacts',
      expect.objectContaining({ method: 'POST' }),
    )
    expect(router.currentRoute.value.path).toBe('/contacts')
  })
})

function createContactRouter() {
  return createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/contacts/new', component: NewContactView },
      { path: '/contacts', component: ContactListView },
    ],
  })
}
