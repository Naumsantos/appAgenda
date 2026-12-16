import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { listContacts } from '../services/contactsApi'
import { useContactsStore } from './contactsStore'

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

describe('contactsStore search', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.mocked(listContacts).mockReset()
    vi.mocked(listContacts).mockResolvedValue(emptyPage)
  })

  it('sends a new term from the first page', async () => {
    const store = useContactsStore()
    store.page = 3

    await store.searchContacts('joao')

    expect(store.page).toBe(1)
    expect(store.search).toBe('joao')
    expect(listContacts).toHaveBeenLastCalledWith(expect.objectContaining({
      page: 1,
      search: 'joao',
    }))
  })

  it('clears the term and keeps an empty result distinct from an error', async () => {
    const store = useContactsStore()
    await store.searchContacts('ana')
    await store.searchContacts('')

    expect(store.search).toBe('')
    expect(store.pageData?.items).toEqual([])
    expect(store.error).toBe('')
  })

  it('stores a failed search as an error instead of an empty page', async () => {
    const store = useContactsStore()
    vi.mocked(listContacts).mockRejectedValueOnce(new Error('Falha ao carregar.'))

    await store.searchContacts('ana')

    expect(store.pageData).toBeNull()
    expect(store.error).toBe('Falha ao carregar.')
  })
})
