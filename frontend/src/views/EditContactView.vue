<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import Message from 'primevue/message'
import ContactForm from '../components/ContactForm.vue'
import {
  getContactById,
  updateContact,
  type Contact,
  type ContactWriteRequest,
} from '../services/contactsApi'

const route = useRoute()
const router = useRouter()
const contact = ref<Contact | null>(null)
const loading = ref(true)
const saving = ref(false)
const error = ref('')

onMounted(async () => {
  try {
    contact.value = await getContactById(String(route.params.contactId))
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Não foi possível carregar o contato.'
  } finally {
    loading.value = false
  }
})

async function submit(values: ContactWriteRequest): Promise<void> {
  if (!contact.value) {
    return
  }

  saving.value = true
  error.value = ''
  try {
    await updateContact(contact.value.id, values)
    await router.push({ name: 'contacts' })
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Não foi possível atualizar o contato.'
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <main class="page-content">
    <h1>Editar contato</h1>
    <p v-if="loading" role="status">Carregando contato...</p>
    <Message v-else-if="error && !contact" severity="error" :closable="false">
      {{ error }}
    </Message>
    <ContactForm
      v-else-if="contact"
      :loading="saving"
      :error="error"
      :initial-values="contact"
      submit-label="Salvar alterações"
      @submit="submit"
    />
  </main>
</template>
