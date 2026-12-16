import { createPinia } from 'pinia'
import { flushPromises, mount } from '@vue/test-utils'
import PrimeVue from 'primevue/config'
import Aura from '@primeuix/themes/aura'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { createMemoryHistory, createRouter } from 'vue-router'
import ContactDeleteAction from '../../src/components/ContactDeleteAction.vue'
import DeletedContactsView from '../../src/views/DeletedContactsView.vue'

const contact = {
  id: '6074fca7-fb5c-491e-9f4f-02f8a82f76c3',
  name: 'Deleted Example',
  emails: ['deleted@example.com'],
  phones: ['11987654321'],
  createdAtUtc: '2030-01-01T00:00:00Z',
  updatedAtUtc: '2030-01-01T00:00:00Z',
}

beforeEach(() => {
  vi.restoreAllMocks()
})

afterEach(() => {
  document.body.innerHTML = ''
})

describe('Contact lifecycle components', () => {
  it('requires confirmation before deleting and emits a successful deletion', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 204 })))
    const wrapper = mount(ContactDeleteAction, {
      props: { contactId: contact.id },
      global: { plugins: [[PrimeVue, { theme: { preset: Aura } }]] },
      attachTo: document.body,
    })

    await wrapper.get('button').trigger('click')
    expect(document.body.textContent).toContain('Deseja excluir este contato?')
    await Array.from(document.body.querySelectorAll('button'))
      .find((button) => button.textContent?.trim() === 'Confirmar exclusão')
      ?.click()
    await flushPromises()

    expect(fetch).toHaveBeenCalledWith(
      `/api/contacts/${contact.id}`,
      expect.objectContaining({ method: 'DELETE' }),
    )
    expect(wrapper.emitted('deleted')).toHaveLength(1)
    wrapper.unmount()
  })

  it('lists deleted contacts and reports a successful same-name merge', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(jsonResponse({
        items: [contact],
        page: 1,
        pageSize: 10,
        totalCount: 1,
        totalPages: 1,
      }))
      .mockResolvedValueOnce(jsonResponse({ ...contact, id: 'another-contact-id' }))
      .mockResolvedValueOnce(jsonResponse({
        items: [],
        page: 1,
        pageSize: 10,
        totalCount: 0,
        totalPages: 0,
      }))
      .mockResolvedValueOnce(jsonResponse({
        items: [],
        page: 1,
        pageSize: 10,
        totalCount: 0,
        totalPages: 0,
      }))
    vi.stubGlobal('fetch', fetchMock)
    const wrapper = await mountDeletedView()
    await flushPromises()

    expect(wrapper.text()).toContain('Deleted Example')
    await wrapper.findAll('button')
      .find((button) => button.text() === 'Restaurar')
      ?.trigger('click')
    await flushPromises()

    expect(fetchMock.mock.calls[1][1]).toEqual(expect.objectContaining({ method: 'POST' }))
    expect(wrapper.text()).toContain('Contato restaurado e mesclado')
  })

  it('shows a restore conflict without removing the deleted contact', async () => {
    vi.stubGlobal(
      'fetch',
      vi
        .fn()
        .mockResolvedValueOnce(jsonResponse({
          items: [contact],
          page: 1,
          pageSize: 10,
          totalCount: 1,
          totalPages: 1,
        }))
        .mockResolvedValueOnce(jsonResponse(
          { status: 409, title: 'Conflict', detail: 'No values are available to restore.' },
          409,
          'application/problem+json',
        )),
    )
    const wrapper = await mountDeletedView()
    await flushPromises()
    await wrapper.findAll('button')
      .find((button) => button.text() === 'Restaurar')
      ?.trigger('click')
    await flushPromises()

    expect(wrapper.text()).toContain('Não há e-mails ou telefones disponíveis para restaurar.')
    expect(wrapper.text()).toContain('Deleted Example')
  })
})

async function mountDeletedView() {
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [{ path: '/contacts/deleted', component: DeletedContactsView }],
  })
  await router.push('/contacts/deleted')
  await router.isReady()
  return mount(DeletedContactsView, {
    global: {
      plugins: [createPinia(), router, [PrimeVue, { theme: { preset: Aura } }]],
    },
  })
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
