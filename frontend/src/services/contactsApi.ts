import { request } from './httpClient'

export interface Contact {
  id: string
  name: string
  emails: string[]
  phones: string[]
  createdAtUtc: string
  updatedAtUtc: string
}

export interface ContactWriteRequest {
  name: string
  emails: string[]
  phones: string[]
}

export interface ContactPage {
  items: Contact[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface ContactPageQuery {
  page: number
  pageSize: number
  search: string
  sortBy: 'name' | 'createdAt'
  sortDirection: 'asc' | 'desc'
}

export function createContact(contact: ContactWriteRequest): Promise<Contact> {
  return request<Contact>('/contacts', {
    method: 'POST',
    body: JSON.stringify(contact),
  })
}

export function updateContact(
  contactId: string,
  contact: ContactWriteRequest,
): Promise<Contact> {
  return request<Contact>(`/contacts/${encodeURIComponent(contactId)}`, {
    method: 'PUT',
    body: JSON.stringify(contact),
  })
}

export function listContacts(query: ContactPageQuery): Promise<ContactPage> {
  const searchParams = new URLSearchParams({
    page: String(query.page),
    pageSize: String(query.pageSize),
    sortBy: query.sortBy,
    sortDirection: query.sortDirection,
  })
  if (query.search.trim()) {
    searchParams.set('search', query.search.trim())
  }

  return request<ContactPage>(`/contacts?${searchParams.toString()}`)
}

export function getContactById(contactId: string): Promise<Contact> {
  return request<Contact>(`/contacts/${encodeURIComponent(contactId)}`)
}

export function listDeletedContacts(page = 1, pageSize = 10): Promise<ContactPage> {
  const searchParams = new URLSearchParams({
    page: String(page),
    pageSize: String(pageSize),
  })

  return request<ContactPage>(`/contacts/deleted?${searchParams.toString()}`)
}

export function deleteContact(contactId: string): Promise<void> {
  return request<void>(`/contacts/${encodeURIComponent(contactId)}`, {
    method: 'DELETE',
  })
}

export function restoreContact(contactId: string): Promise<Contact> {
  return request<Contact>(`/contacts/${encodeURIComponent(contactId)}/restore`, {
    method: 'POST',
  })
}
