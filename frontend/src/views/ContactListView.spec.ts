import { defineComponent } from 'vue'
import { flushPromises, mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { listContacts } from '../services/contactsApi'
import { useContactsStore } from '../stores/contactsStore'
import ContactListView from './ContactListView.vue'

vi.mock('../services/contactsApi', () => ({
  listContacts: vi.fn(),
}))

const emptyPage = {
  items: [],
  page: 1,
  pageSize: 10,
  totalCount: 0,
  totalPages: 0,
}

const InputTextStub = defineComponent({
  props: ['id', 'modelValue', 'type'],
  emits: ['update:modelValue'],
  template: '<input :id="id" :type="type" :value="modelValue" @input="$emit(\'update:modelValue\', $event.target.value)" />',
})

const ButtonStub = defineComponent({
  props: ['label', 'type'],
  emits: ['click'],
  template: '<button :type="type || \'button\'" @click="$emit(\'click\')">{{ label }}</button>',
})

const stubs = {
  Button: ButtonStub,
  Column: true,
  ContactDeleteAction: true,
  DataTable: true,
  InputText: InputTextStub,
  Message: defineComponent({ template: '<div role="alert"><slot /></div>' }),
  Paginator: true,
  RouterLink: defineComponent({ template: '<a><slot /></a>' }),
}

describe('ContactListView search states', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.mocked(listContacts).mockReset()
    vi.mocked(listContacts).mockResolvedValue(emptyPage)
  })

  it('shows an empty state when the search succeeds with no results', async () => {
    const wrapper = mount(ContactListView, { global: { stubs } })
    await flushPromises()

    expect(wrapper.text()).toContain('Nenhum contato encontrado.')
    expect(wrapper.find('[role="alert"]').exists()).toBe(false)
  })

  it('shows one-time success feedback after a contact change', async () => {
    const store = useContactsStore()
    store.setFeedback('Contato cadastrado com sucesso.')

    const wrapper = mount(ContactListView, { global: { stubs } })
    await flushPromises()

    expect(wrapper.text()).toContain('Contato cadastrado com sucesso.')
    expect(store.feedback).toBe('')
  })

  it('shows a retryable error instead of the empty state when the request fails', async () => {
    vi.mocked(listContacts).mockRejectedValueOnce(new Error('Não foi possível carregar os contatos.'))
    const wrapper = mount(ContactListView, { global: { stubs } })
    await flushPromises()

    expect(wrapper.text()).toContain('Não foi possível carregar os contatos.')
    expect(wrapper.text()).toContain('Tentar novamente')
    expect(wrapper.text()).not.toContain('Nenhum contato encontrado.')

    const retryButton = wrapper.findAll('button')
      .find((button) => button.text() === 'Tentar novamente')
    if (!retryButton) {
      throw new Error('O botão de nova tentativa não foi renderizado.')
    }

    await retryButton.trigger('click')
    await flushPromises()
    expect(listContacts).toHaveBeenCalledTimes(2)
  })

  it('submits the entered search term through the store', async () => {
    const store = useContactsStore()
    store.page = 3
    const wrapper = mount(ContactListView, { global: { stubs } })
    await flushPromises()
    await wrapper.get('#contact-search').setValue('ana')
    await wrapper.get('form').trigger('submit')
    await flushPromises()

    expect(store.page).toBe(1)
    expect(store.search).toBe('ana')
    expect(listContacts).toHaveBeenLastCalledWith(expect.objectContaining({
      page: 1,
      search: 'ana',
    }))

    const clearButton = wrapper.findAll('button')
      .find((button) => button.text() === 'Limpar busca')
    if (!clearButton) {
      throw new Error('O botão para limpar a busca não foi renderizado.')
    }

    await clearButton.trigger('click')
    await flushPromises()

    expect(store.search).toBe('')
    expect(listContacts).toHaveBeenLastCalledWith(expect.objectContaining({
      page: 1,
      search: '',
    }))
  })
})
