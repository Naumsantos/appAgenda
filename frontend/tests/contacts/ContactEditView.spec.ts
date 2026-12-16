import { createPinia } from 'pinia'
import { flushPromises, mount } from '@vue/test-utils'
import PrimeVue from 'primevue/config'
import Aura from '@primeuix/themes/aura'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createMemoryHistory, createRouter } from 'vue-router'
import ContactEditView from '../../src/views/EditContactView.vue'

const contact = {
  id: '6074fca7-fb5c-491e-9f4f-02f8a82f76c3',
  name: 'Ana Example',
  emails: ['ana@example.com', 'ana.work@example.com'],
  phones: ['11987654321'],
  createdAtUtc: '2030-01-01T00:00:00Z',
  updatedAtUtc: '2030-01-01T00:00:00Z',
}

beforeEach(() => {
  vi.restoreAllMocks()
})

describe('ContactEditView', () => {
  it('loads contact values, submits replacements, and navigates to the list', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(jsonResponse(contact))
      .mockResolvedValueOnce(jsonResponse({ ...contact, name: 'Updated Contact' }))
    vi.stubGlobal('fetch', fetchMock)
    const { router, wrapper } = await mountEdit()
    await flushPromises()

    expect((wrapper.get('#contact-name').element as HTMLInputElement).value).toBe('Ana Example')
    expect(wrapper.findAll('input[type="email"]')).toHaveLength(2)
    await wrapper.get('#contact-name').setValue('Updated Contact')
    await wrapper.get('#contact-email-1').setValue('new@example.com')
    await wrapper.get('#contact-phone-0').setValue('(21) 98765-4321')
    await wrapper.get('form').trigger('submit')
    await flushPromises()

    const updateCall = fetchMock.mock.calls[1]
    expect(String(updateCall[0])).toContain(`/contacts/${contact.id}`)
    expect(JSON.parse(String((updateCall[1] as RequestInit).body))).toEqual({
      name: 'Updated Contact',
      emails: ['ana@example.com', 'new@example.com'],
      phones: ['(21) 98765-4321'],
    })
    expect(router.currentRoute.value.name).toBe('contacts')
  })

  it('renders a server conflict returned while saving', async () => {
    vi.stubGlobal(
      'fetch',
      vi
        .fn()
        .mockResolvedValueOnce(jsonResponse(contact))
        .mockResolvedValueOnce(
          jsonResponse(
            { status: 409, title: 'Conflict', detail: 'An email already belongs to a contact.' },
            409,
            'application/problem+json',
          ),
        ),
    )
    const { wrapper } = await mountEdit()
    await flushPromises()
    await wrapper.get('form').trigger('submit')
    await flushPromises()

    expect(wrapper.text()).toContain('Este e-mail já pertence a outro contato.')
  })
})

async function mountEdit() {
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/contacts/:contactId/edit', name: 'contact-edit', component: ContactEditView },
      { path: '/contacts', name: 'contacts', component: { template: '<main />' } },
    ],
  })
  await router.push(`/contacts/${contact.id}/edit`)
  await router.isReady()
  const wrapper = mount(ContactEditView, {
    global: {
      plugins: [createPinia(), router, [PrimeVue, { theme: { preset: Aura } }]],
    },
  })

  return { router, wrapper }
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
