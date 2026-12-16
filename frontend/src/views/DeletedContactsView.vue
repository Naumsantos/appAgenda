<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import Button from 'primevue/button'
import Column from 'primevue/column'
import DataTable from 'primevue/datatable'
import Message from 'primevue/message'
import Paginator from 'primevue/paginator'
import { useContactsStore } from '../stores/contactsStore'
import {
  listDeletedContacts,
  restoreContact,
  type Contact,
  type ContactPage,
} from '../services/contactsApi'

const contactsStore = useContactsStore()
const pageData = ref<ContactPage | null>(null)
const page = ref(1)
const pageSize = 10
const loading = ref(false)
const error = ref('')
const feedback = ref('')

onMounted(() => {
  void load()
})

async function load(): Promise<void> {
  loading.value = true
  error.value = ''
  try {
    pageData.value = await listDeletedContacts(page.value, pageSize)
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Não foi possível carregar os excluídos.'
  } finally {
    loading.value = false
  }
}

async function changePage(event: { page: number }): Promise<void> {
  page.value = event.page + 1
  await load()
}

async function restore(contact: Contact): Promise<void> {
  error.value = ''
  feedback.value = ''
  try {
    const restored = await restoreContact(contact.id)
    feedback.value = restored.id === contact.id
      ? 'Contato restaurado.'
      : `Contato restaurado e mesclado em ${restored.name}.`
    await Promise.all([load(), contactsStore.load()])
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Não foi possível restaurar o contato.'
  }
}
</script>

<template>
  <main class="page-content">
    <header class="page-header">
      <h1>Contatos excluídos</h1>
      <RouterLink to="/contacts">Voltar para agenda</RouterLink>
    </header>
    <Message v-if="feedback" severity="success" :closable="false">{{ feedback }}</Message>
    <Message v-if="error" severity="error" :closable="false">{{ error }}</Message>
    <p v-if="loading" role="status">Carregando contatos excluídos...</p>
    <p v-else-if="pageData?.items.length === 0" class="contacts-empty">
      Nenhum contato excluído.
    </p>
    <template v-else-if="pageData">
      <DataTable :value="pageData.items" data-key="id">
        <Column field="name" header="Nome" />
        <Column header="E-mails">
          <template #body="{ data }">{{ data.emails.join(', ') }}</template>
        </Column>
        <Column header="Telefones">
          <template #body="{ data }">{{ data.phones.join(', ') }}</template>
        </Column>
        <Column header="Ações">
          <template #body="{ data }">
            <Button type="button" label="Restaurar" @click="restore(data)" />
          </template>
        </Column>
      </DataTable>
      <Paginator
        v-if="pageData.totalPages > 1"
        :first="(page - 1) * pageSize"
        :rows="pageSize"
        :total-records="pageData.totalCount"
        :rows-per-page-options="[10]"
        @page="changePage"
      />
    </template>
  </main>
</template>
