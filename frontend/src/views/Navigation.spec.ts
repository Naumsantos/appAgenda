import { defineComponent } from 'vue'
import { flushPromises, mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { createMemoryHistory, createRouter } from 'vue-router'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import AuthForm from '../components/AuthForm.vue'
import { getContactById, listContacts, listDeletedContacts } from '../services/contactsApi'
import ContactListView from './ContactListView.vue'
import DeletedContactsView from './DeletedContactsView.vue'
import EditContactView from './EditContactView.vue'
import NewContactView from './NewContactView.vue'

vi.mock('../services/contactsApi', () => ({
  createContact: vi.fn(),
  deleteContact: vi.fn(),
  getContactById: vi.fn(),
  listContacts: vi.fn(),
  listDeletedContacts: vi.fn(),
  restoreContact: vi.fn(),
  updateContact: vi.fn(),
}))

const EmptyView = defineComponent({ template: '<div />' })

function createTestRouter() {
  return createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/', redirect: '/contacts' },
      { path: '/login', name: 'login', component: EmptyView },
      { path: '/register', name: 'register', component: EmptyView },
      { path: '/contacts', name: 'contacts', component: EmptyView },
      { path: '/contacts/new', name: 'contact-create', component: EmptyView },
      { path: '/contacts/deleted', name: 'contacts-deleted', component: EmptyView },
      { path: '/contacts/:contactId/edit', name: 'contact-edit', component: EmptyView },
    ],
  })
}

async function mountWithRouter(component: Parameters<typeof mount>[0], props = {}) {
  const router = createTestRouter()
  const wrapper = mount(component, {
    props,
    global: {
      plugins: [createPinia(), router],
      stubs: {
        Button: true,
        Column: true,
        ContactForm: true,
        ContactDeleteAction: true,
        DataTable: true,
        InputText: true,
        Message: true,
        Paginator: true,
        Password: true,
      },
    },
  })
  await router.isReady()
  await flushPromises()
  return wrapper
}

const emptyPage = {
  items: [],
  page: 1,
  pageSize: 10,
  totalCount: 0,
  totalPages: 0,
}

describe('navigation controls', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.mocked(listContacts).mockReset()
    vi.mocked(listContacts).mockResolvedValue(emptyPage)
    vi.mocked(listDeletedContacts).mockReset()
    vi.mocked(listDeletedContacts).mockResolvedValue(emptyPage)
    vi.mocked(getContactById).mockReset()
    vi.mocked(getContactById).mockResolvedValue({
      id: 'contact-1',
      name: 'João',
      emails: ['joao@example.com'],
      phones: ['11987654321'],
      createdAtUtc: '2026-01-01T00:00:00Z',
      updatedAtUtc: '2026-01-01T00:00:00Z',
    })
  })

  it('links login and registration using Portuguese labels', async () => {
    const login = await mountWithRouter(AuthForm, {
      mode: 'login',
      loading: false,
    })
    expect(login.get('a[href="/register"]').text()).toContain('Criar conta')
    login.unmount()

    const register = await mountWithRouter(AuthForm, {
      mode: 'register',
      loading: false,
    })
    expect(register.get('a[href="/login"]').text()).toContain('Entrar')
  })

  it('links the contact list to creation and deleted contacts', async () => {
    const wrapper = await mountWithRouter(ContactListView)

    expect(wrapper.get('a[href="/contacts/new"]').text()).toContain('Adicionar contato')
    expect(wrapper.get('a[href="/contacts/deleted"]').text()).toContain('Contatos excluídos')
  })

  it('offers a non-submitting return link from contact forms and deleted contacts', async () => {
    const newContact = await mountWithRouter(NewContactView)
    expect(newContact.get('a[href="/contacts"]').text()).toContain('Cancelar')
    newContact.unmount()

    const editContact = await mountWithRouter(EditContactView)
    expect(editContact.get('a[href="/contacts"]').text()).toContain('Cancelar')
    editContact.unmount()

    const deletedContacts = await mountWithRouter(DeletedContactsView)
    expect(deletedContacts.get('a[href="/contacts"]').text()).toContain('Voltar para agenda')
  })
})
