import { ref } from 'vue'
import { defineStore } from 'pinia'
import {
  listContacts,
  type ContactPage,
  type ContactPageQuery,
} from '../services/contactsApi'

export const useContactsStore = defineStore('contacts', () => {
  const pageData = ref<ContactPage | null>(null)
  const page = ref(1)
  const pageSize = ref(10)
  const search = ref('')
  const sortBy = ref<ContactPageQuery['sortBy']>('name')
  const sortDirection = ref<ContactPageQuery['sortDirection']>('asc')
  const loading = ref(false)
  const error = ref('')
  const feedback = ref('')

  async function load(): Promise<void> {
    loading.value = true
    error.value = ''

    try {
      pageData.value = await listContacts({
        page: page.value,
        pageSize: pageSize.value,
        search: search.value,
        sortBy: sortBy.value,
        sortDirection: sortDirection.value,
      })
    } catch (reason) {
      pageData.value = null
      error.value = reason instanceof Error ? reason.message : 'Não foi possível carregar os contatos.'
    } finally {
      loading.value = false
    }
  }

  async function searchContacts(value: string): Promise<void> {
    search.value = value
    page.value = 1
    await load()
  }

  async function changePage(nextPage: number): Promise<void> {
    page.value = nextPage
    await load()
  }

  async function changeSort(
    nextSortBy: ContactPageQuery['sortBy'],
    nextSortDirection: ContactPageQuery['sortDirection'],
  ): Promise<void> {
    sortBy.value = nextSortBy
    sortDirection.value = nextSortDirection
    page.value = 1
    await load()
  }

  function setFeedback(message: string): void {
    feedback.value = message
  }

  function consumeFeedback(): string {
    const message = feedback.value
    feedback.value = ''
    return message
  }

  return {
    pageData,
    page,
    pageSize,
    search,
    sortBy,
    sortDirection,
    loading,
    error,
    feedback,
    load,
    searchContacts,
    changePage,
    changeSort,
    setFeedback,
    consumeFeedback,
  }
})
