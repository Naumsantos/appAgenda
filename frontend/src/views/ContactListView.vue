<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import Button from 'primevue/button'
import Column from 'primevue/column'
import DataTable from 'primevue/datatable'
import InputText from 'primevue/inputtext'
import Message from 'primevue/message'
import Paginator from 'primevue/paginator'
import { useContactsStore } from '../stores/contactsStore'
import ContactDeleteAction from '../components/ContactDeleteAction.vue'

const contactsStore = useContactsStore()
const feedback = ref(contactsStore.consumeFeedback())
const searchInput = ref('')
const sortByInput = ref<'name' | 'createdAt'>('name')
const sortDirectionInput = ref<'asc' | 'desc'>('asc')

onMounted(() => {
  void contactsStore.load()
})

async function submitSearch(): Promise<void> {
  await contactsStore.searchContacts(searchInput.value)
}

async function clearSearch(): Promise<void> {
  searchInput.value = ''
  await contactsStore.searchContacts('')
}

async function applySort(): Promise<void> {
  await contactsStore.changeSort(sortByInput.value, sortDirectionInput.value)
}

async function changePage(event: { page: number }): Promise<void> {
  await contactsStore.changePage(event.page + 1)
}
</script>

<template>
  <main class="page-content">
    <Message v-if="feedback" severity="success" :closable="false">
      {{ feedback }}
    </Message>
    <header class="contacts-header">
      <div>
        <h1>Minha agenda</h1>
        <p>Consulte e pesquise seus contatos.</p>
      </div>
      <RouterLink to="/contacts/new">Adicionar contato</RouterLink>
      <RouterLink to="/contacts/deleted">Contatos excluídos</RouterLink>
    </header>

    <form class="contacts-search" @submit.prevent="submitSearch">
      <label for="contact-search">Buscar por nome ou e-mail</label>
      <InputText id="contact-search" v-model="searchInput" type="search" />
      <Button type="submit" label="Buscar" />
      <Button type="button" label="Limpar busca" @click="clearSearch" />
    </form>

    <div class="contacts-sort">
      <label for="sort-by">Ordenar por</label>
      <select id="sort-by" v-model="sortByInput">
        <option value="name">Nome</option>
        <option value="createdAt">Data de criação</option>
      </select>
      <label for="sort-direction">Direção</label>
      <select id="sort-direction" v-model="sortDirectionInput">
        <option value="asc">Crescente</option>
        <option value="desc">Decrescente</option>
      </select>
      <Button type="button" label="Aplicar ordenação" @click="applySort" />
    </div>

    <p v-if="contactsStore.loading" role="status">Carregando contatos...</p>
    <div v-else-if="contactsStore.error" class="contacts-error">
      <Message severity="error" :closable="false">{{ contactsStore.error }}</Message>
      <Button type="button" label="Tentar novamente" @click="contactsStore.load" />
    </div>
    <p v-else-if="contactsStore.pageData?.items.length === 0" class="contacts-empty">
      Nenhum contato encontrado.
    </p>
    <template v-else-if="contactsStore.pageData">
      <DataTable :value="contactsStore.pageData.items" data-key="id">
        <Column field="name" header="Nome" />
        <Column header="E-mails">
          <template #body="{ data }">{{ data.emails.join(', ') }}</template>
        </Column>
        <Column header="Telefones">
          <template #body="{ data }">{{ data.phones.join(', ') }}</template>
        </Column>
        <Column header="Ações">
          <template #body="{ data }">
            <div class="contact-actions">
              <RouterLink :to="{ name: 'contact-edit', params: { contactId: data.id } }">
                Editar
              </RouterLink>
              <ContactDeleteAction
                :contact-id="data.id"
                @deleted="contactsStore.load"
              />
            </div>
          </template>
        </Column>
      </DataTable>
      <Paginator
        v-if="contactsStore.pageData.totalPages > 1"
        :first="(contactsStore.page - 1) * contactsStore.pageSize"
        :rows="contactsStore.pageSize"
        :total-records="contactsStore.pageData.totalCount"
        :rows-per-page-options="[10]"
        @page="changePage"
      />
    </template>
  </main>
</template>
