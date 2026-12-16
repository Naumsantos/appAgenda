<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import ContactForm from '../components/ContactForm.vue'
import { createContact, type ContactWriteRequest } from '../services/contactsApi'
import { useContactsStore } from '../stores/contactsStore'

const router = useRouter()
const contactsStore = useContactsStore()
const loading = ref(false)
const error = ref('')

async function save(contact: ContactWriteRequest): Promise<void> {
  loading.value = true
  error.value = ''

  try {
    await createContact(contact)
    contactsStore.setFeedback('Contato cadastrado com sucesso.')
    await router.replace('/contacts')
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Não foi possível salvar o contato.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main class="page-content">
    <header class="page-header">
      <h1>Novo contato</h1>
      <RouterLink to="/contacts">Cancelar</RouterLink>
    </header>
    <ContactForm
      class="contact-form"
      submit-label="Salvar contato"
      :loading="loading"
      :error="error"
      @submit="save"
    />
  </main>
</template>
